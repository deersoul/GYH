using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V3=UnityEngine.Vector3;

// Sparse position-based cloth in the stationary innkeeper's local metre frame.
// Every sample uses the same bone blend as its visual vertex. No mesh readback.
sealed partial class InnkeeperBody
{
    const int Capacity=192; // Matches InnkeeperSilk. Slots 0 and 1 are the rigid surface.
    enum Part { Skirt, Sleeve, Ribbon, Cord }
    struct Sheet
    {
        public int start,cols,rows;
        public bool closed;
        public int Index(int x,int y){return start+x*rows+y;}
        // Each column is contiguous. The shader interpolates between adjacent rows.
        public Vector4 Map(float u,float v)
        {
            float x=u*(closed?cols:cols-1),y=Clamp01(v)*(rows-1);
            int i=Min((int)x,cols-1),j=Min((int)y,rows-2);
            int next=i+1==cols?(closed?0:i):i+1;
            return new Vector4(Index(i,j),Index(next,j),x-i,y-j);
        }
    }
    struct Sample
    {
        public Part part;
        public BoneWeight weight;
        public V3 origin;
        public float free,stiffness,damping,limit;
    }
    struct Link
    {
        public int a,b;
        public float strength;
    }
    readonly List<Vector4> lookup=new List<Vector4>();
    readonly List<Link> constraints=new List<Link>(640);
    readonly Sample[] samples=new Sample[Capacity];
    readonly V3[] position=new V3[Capacity],speed=new V3[Capacity],before=new V3[Capacity];
    readonly V3[] last=new V3[Capacity],target=new V3[Capacity],rest=new V3[Capacity];
    readonly Vector4[] offsets=new Vector4[Capacity];
    Matrix4x4[] pose;
    float[] lengths;
    int used=2;
    Sheet skirt,cord;
    readonly Sheet[] ribbons=new Sheet[2],sleeves=new Sheet[2];
    Vector4 rigidMap;
    bool warm;
    static readonly int FabricMotion=Shader.PropertyToID("_FabricMotion");

    void LinkPair(int a,int b,float strength)
    {
        if(samples[a].free+samples[b].free>0)
            constraints.Add(new Link{a=a,b=b,strength=strength});
    }
    Sheet Weave(Part part,int cols,int rows,Func<float,float,V3> shape)
    {
        Sheet sheet=new Sheet{start=used,cols=cols,rows=rows,closed=part==Part.Skirt || part==Part.Sleeve};
        if(used+cols*rows>Capacity)throw new InvalidOperationException("Innkeeper cloth buffer");
        BoneWeight saved=binding;
        for(int i=0;i<cols;i++)
        for(int j=0;j<rows;j++)
        {
            float u=cols==1?0:i/(float)(sheet.closed?cols:cols-1),v=j/(float)(rows-1);
            V3 p=shape(u,v);
            Sample s=new Sample{origin=p,weight=binding,part=part,free=v};
            switch(part)
            {
                case Part.Skirt:
                    s.stiffness=62+100*(1-v);s.damping=7.4f;s.limit=.056f*v;break;
                case Part.Sleeve:
                    s.free=4*v*(1-v);
                    s.stiffness=208;s.damping=13;s.limit=.049f*s.free;break;
                case Part.Ribbon:
                    s.stiffness=49+69*(1-v);s.damping=7;s.limit=.085f*v;break;
                case Part.Cord:
                    // A relatively heavy jade pendant midway down the cord.
                    s.free=j==0?0:j==4?.38f:j>4?1.3f:1;
                    s.stiffness=j<=4?13:21;s.damping=j<=4?3.4f:5.2f;s.limit=.105f*v;break;
            }
            samples[used++]=s;
        }
        binding=saved;
        for(int i=0;i<cols;i++)
        for(int j=0;j<rows;j++)
        {
            int a=sheet.Index(i,j),b=sheet.Index((i+1)%cols,j);
            if(j>0)LinkPair(a,a-1,part==Part.Cord?1:.87f);
            if(j>1)LinkPair(a,a-2,part==Part.Cord?.32f:.17f);
            if(!sheet.closed && i+1==cols)continue;
            LinkPair(a,b,.79f);
            if(j>0){LinkPair(a,b-1,.23f);LinkPair(a-1,b,.23f);}
        }
        return sheet;
    }

    // Thin layered pieces use the same displacement as their base fabric.
    // The weighted jade and ferrule keep their volume while the fringe can bend.
    void Thread(Cloth kind,V3 a,V3 b,float r,float end,float from,float to)
    {
        V3 dir=(b-a).normalized,across=V3.Cross(dir,Z).normalized;
        V3 depth=V3.Cross(across,dir);
        Grid(kind,8,8,(u,v)=>V3.Lerp(a,b,v)+(across*Cos(Tau*u)+depth*Sin(Tau*u))*Lerp(r,end,v),
            true,1,cord,from,to);
    }
    void SkinGoals()
    {
        Matrix4x4 inv=transform.worldToLocalMatrix;
        for(int i=0;i<bones.Count;i++)
        {
            Matrix4x4 m=inv*bones[i].localToWorldMatrix;
            V3 origin=m.MultiplyPoint3x4(-pivots[i]);
            m.SetColumn(3,new Vector4(origin.x,origin.y,origin.z,1));
            pose[i]=m;
        }
        for(int i=2;i<used;i++)
        {
            Sample s=samples[i];
            BoneWeight w=s.weight;
            target[i]=V3.LerpUnclamped(pose[w.boneIndex0].MultiplyPoint3x4(s.origin),
                pose[w.boneIndex1].MultiplyPoint3x4(s.origin),w.weight1);
        }
    }
    static void KeepOutside(ref V3 p,V3 a,V3 b,float r)
    {
        V3 d=b-a;
        V3 n=p-a-d*Clamp01(V3.Dot(p-a,d)/Max(.000001f,d.sqrMagnitude));
        float m=n.sqrMagnitude;
        if(m<r*r && m>1e-9f)p+=n*(r/Sqrt(m)-1);
    }
    V3 HemMotion(float h)
    {
        float y=Clamp01(h)*(skirt.rows-1);
        int j=skirt.Index(skirt.cols/2,Min((int)y,skirt.rows-2));
        return V3.Lerp(position[j]-samples[j].origin,position[j+1]-samples[j+1].origin,y-Min((int)y,skirt.rows-2));
    }
    // Collide with the moving skirt and the front of the sash. The folds themselves
    // are higher-frequency than the control mesh, so include their thickness.
    float Front(V3 p)
    {
        float h=Clamp01((1.12f-p.y)/1.038f);
        V3 motion=HemMotion(h);
        float r=.173f+.282f*Sin(1.43f*h)+.012f*h;
        float x=p.x-motion.x;
        float surface=Sqrt(Max(0,r*r-x*x))*.91f-.023f*h+motion.z;
        float band=.199f*Sqrt(Max(0,1-x*x/.046f))+motion.z;
        return Max(surface,band*Ease(.985f,1.044f,p.y));
    }
    void Layers()
    {
        // Long ribbon lies over short ribbon. Their sewn roots stay pinned.
        for(int j=1;j<ribbons[0].rows;j++)
        {
            int a=ribbons[0].Index(1,j),b=ribbons[1].Index(0,j);
            float gap=position[a].x-position[b].x;
            if(gap>-.005f && position[a].z<position[b].z+.009f)
            {
                float push=(position[b].z+.009f-position[a].z)*.5f;
                for(int x=0;x<2;x++)
                {
                    position[ribbons[0].Index(x,j)].z+=push;
                    position[ribbons[1].Index(x,j)].z-=push;
                }
            }
        }
        for(int i=ribbons[0].start;i<cord.start+cord.rows;i++)
        {
            if(samples[i].free==0)continue;
            bool jewel=i==cord.start+4;
            float gap=jewel?.019f:i>cord.start+4?.020f:i>=cord.start?.008f:.006f;
            position[i].z=Max(position[i].z,Front(position[i])+gap);
        }
    }

    void Relax(float step,float fraction,float time)
    {
        // A light river breeze acts on loose fabric, very little on the stone.
        float draft=1.37f*Sin(time*1.96f)+.54f*Sin(time*3.63f);
        for(int i=2;i<used;i++)
        {
            Sample s=samples[i];
            rest[i]=V3.LerpUnclamped(last[i],target[i],fraction);
            before[i]=position[i];
            if(s.free==0){position[i]=rest[i];continue;}
            float air=s.part==Part.Cord?(i>cord.start+4?.48f:.09f):1;
            V3 force=new V3(draft*air,-9.81f,.41f*air*Cos(time*2.4f));
            // Restoring force represents cloth bending and gathered pleats.
            V3 accel=(rest[i]-position[i])*s.stiffness+force*(s.part==Part.Cord?1:s.free);
            position[i]+=speed[i]*(step*Exp(-step*s.damping))+accel*(step*step);
        }
        for(int k=0;k<constraints.Count;k++)
        {
            Link link=constraints[k];
            lengths[k]=(rest[link.b]-rest[link.a]).magnitude;
        }
        V3 elbow0=pose[lower[0]].MultiplyPoint3x4(pivots[lower[0]]);
        V3 elbow1=pose[lower[1]].MultiplyPoint3x4(pivots[lower[1]]);
        V3 wrist0=pose[hand[0]].MultiplyPoint3x4(pivots[hand[0]]);
        V3 wrist1=pose[hand[1]].MultiplyPoint3x4(pivots[hand[1]]);
        V3 palm0=pose[hand[0]].MultiplyPoint3x4(pivots[hand[0]]+new V3(.115f,.012f,.022f));
        V3 palm1=pose[hand[1]].MultiplyPoint3x4(pivots[hand[1]]+new V3(-.115f,-.012f,.022f));
        for(int pass=0;pass<3;pass++)
        {
            for(int z=0;z<constraints.Count;z++)
            {
                int k=pass==1?constraints.Count-1-z:z;
                Link link=constraints[k];
                int a=link.a,b=link.b;
                V3 d=position[b]-position[a];
                float dist=d.magnitude;
                if(dist<.00001f)continue;
                float wa=samples[a].free,wb=samples[b].free;
                V3 fix=d*((dist-lengths[k])*link.strength/(dist*(wa+wb)));
                position[a]+=fix*wa;
                position[b]-=fix*wb;
            }
            for(int i=2;i<used;i++)
            {
                Sample s=samples[i];
                if(s.free==0)continue;
                V3 p=rest[i]+V3.ClampMagnitude(position[i]-rest[i],s.limit);
                if(s.part==Part.Skirt)p.y=Max(.056f,p.y);
                if(s.part==Part.Sleeve)
                {
                    int id=i<sleeves[1].start?0:1;
                    V3 elbow=id==0?elbow0:elbow1;
                    KeepOutside(ref p,pose[upper[id]].MultiplyPoint3x4(pivots[upper[id]]),elbow,.061f);
                    KeepOutside(ref p,elbow,id==0?wrist0:wrist1,.047f);
                }
                if(s.part==Part.Ribbon || s.part==Part.Cord)
                {
                    KeepOutside(ref p,elbow0,wrist0,.06f);
                    KeepOutside(ref p,elbow1,wrist1,.06f);
                    KeepOutside(ref p,wrist0,palm0,.033f);
                    KeepOutside(ref p,wrist1,palm1,.033f);
                }
                position[i]=p;
            }
            Layers();
        }
        for(int i=2;i<used;i++)speed[i]=V3.ClampMagnitude((position[i]-before[i])/step,2.6f);
    }

    // Exercised only by the Windows smoke replay. Test simulated time, not render speed.
    public bool CheckDrape()
    {
        bool passed=true;
        foreach(int rate in new[]{20,24,30,60,90,120})
        {
            warm=false;
            BeginFringeCheck();
            gesture=bow=attention=Voice=0;
            float dt=1f/rate;
            float[] max=new float[4];
            float stretch=0,drift=0,clearance=10,tip=0,settled=0;
            for(int frame=0;frame<rate*6;frame++)
            {
                float t=frame*dt;
                if(t<4)Pose(t,t%2,true,t<2,t>=2,dt,true);
                else Simulate(4,dt,true);
                for(int i=2;i<used;i++)
                {
                    int part=(int)samples[i].part;
                    float distance=(position[i]-target[i]).magnitude;
                    if(float.IsNaN(distance) || float.IsInfinity(distance))return false;
                    max[part]=Max(max[part],distance);
                    if(samples[i].free==0)drift=Max(drift,distance);
                    if(t>5.85f)settled=Max(settled,speed[i].magnitude);
                }
                for(int i=cord.start+1;i<cord.start+cord.rows;i++)
                {
                    stretch=Max(stretch,Abs((position[i]-position[i-1]).magnitude-
                        (target[i]-target[i-1]).magnitude));
                    clearance=Min(clearance,position[i].z-Front(position[i]));
                }
                if(t>2 && t<3.6f)
                {
                    int end=cord.start+8;
                    tip=Max(tip,(position[end]-target[end]).magnitude);
                }
            }
            Debug.LogFormat("GYH drape {0}Hz peak mm skirt={1:F1} sleeve={2:F1} ribbon={3:F1} cord={4:F1} bowTip={5:F1} stretch={6:F1} pinned={7:F3} front={8:F1} settled={9:F2}mm/s",
                rate,1000*max[0],1000*max[1],1000*max[2],1000*max[3],1000*tip,1000*stretch,1000*drift,1000*clearance,1000*settled);
            passed&=EndFringeCheck(rate);
            passed&=drift<.00001f && tip>.003f && stretch<.006f && clearance>.006f && settled<.015f;
            foreach(float extent in max)passed&=extent>.001f && extent<.12f;
            Simulate(6,dt,false);
            if(warm || fibreReady || offsets[cord.start+8]!=Vector4.zero)return false;
            Pose(6,0,false,false,false,.26f,true);
        }
        gesture=bow=attention=Voice=0;
        warm=false;
        return passed;
    }
    void Simulate(float time,float dt,bool near)
    {
        if(!near)
        {
            if(warm){RestFringe();Array.Clear(offsets,0,used);material.SetVectorArray(FabricMotion,offsets);}
            warm=false;return;
        }
        if(dt<=0)return;
        SkinGoals();
        if(!warm || dt>.16f)
        {
            Array.Copy(target,position,used);
            Array.Copy(target,last,used);
            Array.Clear(speed,0,used);
            fibreReady=false;
            warm=true;
        }
        // Split long frames and bound catch-up work on mobile.
        dt=Min(.05f,dt);
        int steps=Clamp(RoundToInt(dt*120),1,6);
        for(int k=1;k<=steps;k++)
        {
            float t=k/(float)steps;
            float now=time-(1-t)*dt;
            Relax(dt/steps,t,now);
            AdvanceFringe(now,dt/steps);
        }
        PlaceFringe();
        Quaternion rotation=transform.rotation;
        for(int i=2;i<used;i++)
        {
            last[i]=target[i];
            offsets[i]=rotation*(position[i]-target[i]);
        }
        material.SetVectorArray(FabricMotion,offsets);
    }
}
