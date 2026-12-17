using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V3=UnityEngine.Vector3;

sealed partial class InnkeeperBody
{
    // The ferrule is driven by the weighted cord. Each silk lock has a separate
    // pinned root, seven extensible links and independent momentum below it.
    const int Locks=16, Nodes=8, Total=Locks*Nodes;
    const float SilkRadius=.00146f, Contact=.00348f;
    readonly V3[] fibre=new V3[Total],priorFibre=new V3[Total],inertia=new V3[Total];
    readonly V3[] guidePoint=new V3[Total],radial=new V3[Locks];
    readonly float[] linkSize=new float[Locks],drag=new float[Locks],response=new float[Locks];
    readonly Vector4[] centres=new Vector4[Capacity];
    readonly V3[] extentMin=new V3[Total],extentMax=new V3[Total];
    Mesh fringeMesh;
    MeshRenderer fringeRenderer;
    MaterialPropertyBlock fringeBlock;
    bool fibreReady,measureFibres;
    float worstGap,worstLength,restSpeed,relativeSwing,skirtGap,pinError;
    int touches;
    V3 previousSpan;

    // Use a renderer property block so the vertex-uniform budget
    // stays identical to the garment's. Tubes are oriented along the bent strand.
    void BuildFringe()
    {
        const int sides=8;
        var vertices=new V3[Total*sides];
        var coordinates=new V3[vertices.Length];
        var maps=new Vector4[vertices.Length];
        var triangles=new int[Locks*(Nodes-1)*sides*6];
        int q=0;
        for(int s=0;s<Locks;s++)
        {
            radial[s]=Ring((s+.25f)*Tau/Locks);
            linkSize[s]=(.165f+.009f*Sin(s*2.31f)+.004f*Cos(s*1.48f))/(Nodes-1);
            drag[s]=5.1f+.78f*Sin(s*4.31f);
            response[s]=.77f+.27f*Cos(s*1.92f);
            for(int j=0;j<Nodes;j++)
            {
                int k=s*Nodes+j;
                float u=j/(Nodes-1f);
                for(int a=0;a<sides;a++)
                {
                    int i=k*sides+a,b=k*sides+(a+1)%sides;
                    vertices[i]=Ring(a*Tau/sides)*(SilkRadius*(1-.08f*u-.72f*Ease(.75f,1,u)));
                    coordinates[i]=new V3(s,u,9);
                    maps[i]=new Vector4(k,j==0?k:k-1,j==Nodes-1?k:k+1,0);
                    if(j==0)continue;
                    triangles[q++]=i-sides;triangles[q++]=b-sides;triangles[q++]=b;
                    triangles[q++]=i-sides;triangles[q++]=b;triangles[q++]=i;
                }
            }
        }
        var holder=new GameObject("Norigae silk");
        holder.transform.SetParent(bones[hips],false);
        fringeMesh=new Mesh{name="Norigae • 16 silk locks"};
        fringeMesh.vertices=vertices;
        fringeMesh.SetUVs(0,coordinates);fringeMesh.SetUVs(1,maps);
        fringeMesh.triangles=triangles;
        fringeMesh.bounds=new Bounds(new V3(-.07f,-.25f,.29f),V3.one*.68f);
        fringeMesh.UploadMeshData(true);
        holder.AddComponent<MeshFilter>().sharedMesh=fringeMesh;
        fringeRenderer=holder.AddComponent<MeshRenderer>();
        fringeRenderer.sharedMaterial=material;
        fringeBlock=new MaterialPropertyBlock();
        RestFringe();
    }
    void RestFringe()
    {
        // Out of simulation range the tubes remain attached to the hip.
        V3 origin=V3.Lerp(samples[cord.start+4].origin,samples[cord.start+5].origin,.72f)-pivots[hips];
        for(int i=0;i<Total;i++)
        {
            int s=i/Nodes,j=i%Nodes;
            centres[i]=origin-Y*.005f+radial[s]*(.0097f+.0013f*j)
                +new V3(-.105f,-.94f,.31f)*(linkSize[s]*j);
        }
        UploadFringe();
        fibreReady=false;
    }
    void UploadFringe()
    {
        fringeBlock.SetVectorArray(FabricMotion,centres);
        fringeRenderer.SetPropertyBlock(fringeBlock);
    }
    void PlaceFringe()
    {
        // Express solver points in the hip renderer's object space.
        Matrix4x4 local=bones[hips].worldToLocalMatrix*transform.localToWorldMatrix;
        for(int i=0;i<Total;i++)centres[i]=local.MultiplyPoint3x4(fibre[i]);
        UploadFringe();
    }
    void AdvanceFringe(float time,float dt)
    {
        int first=cord.start+4;
        V3 cap=V3.Lerp(position[first],position[first+1],.72f);
        V3 root=cap-Y*.005f;
        float breeze=Sin(time*2.08f)+.36f*Sin(time*4.53f);
        for(int s=0;s<Locks;s++)
        {
            int start=s*Nodes;
            float damp=Exp(-drag[s]*dt);
            float wind=(1.28f*breeze+.61f*Sin(3.15f*time+s*1.7f))*response[s];
            V3 gravity=new V3(wind,-9.81f,.26f*Cos(2.1f*time+.76f*s));
            for(int j=0;j<Nodes;j++)
            {
                int k=start+j;
                float u=j/(Nodes-1f);
                // Sample the freely swinging cord spine for a soft bending target.
                float h=.72f+3.28f*u;
                int a=Min((int)h,3);
                V3 axis=V3.Lerp(position[first+a],position[first+a+1],h-a)-cap;
                V3 guide=root+radial[s]*(.0097f+.0105f*u)+axis.normalized*(linkSize[s]*j);
                guidePoint[k]=guide;
                if(!fibreReady || j==0)
                {
                    fibre[k]=guide;
                    inertia[k]=V3.zero;
                }
                priorFibre[k]=fibre[k];
                if(j==0)continue;
                V3 spring=(guide-fibre[k])*(54+88*(1-u));
                fibre[k]+=inertia[k]*(damp*dt)+(spring+gravity)*(dt*dt);
            }
        }
        fibreReady=true;
        for(int pass=0;pass<4;pass++)
        {
            for(int s=0;s<Locks;s++)
            {
                int start=s*Nodes;
                // Silk resists tight kinks. Spread curvature over neighbouring
                // links before constraining the length and projecting contacts.
                if(pass==0 || pass==2)
                    for(int j=1;j<Nodes-1;j++)
                    {
                        int k=start+j;
                        V3 bend=(fibre[k-1]+fibre[k+1])*.5f-fibre[k];
                        V3 amount=bend*(pass==0?.27f:.12f);
                        fibre[k]+=amount;
                        if(j>1)fibre[k-1]-=amount*.5f;
                        fibre[k+1]-=amount*.5f;
                    }
                // Start with bidirectional constraints. Finish from the fixed cap
                // downwards so that strain cannot collect at the top after a bow.
                for(int j=1;j<Nodes;j++)
                {
                    int k=start+(pass==1?Nodes-j:j);
                    V3 delta=fibre[k]-fibre[k-1];
                    V3 fix=delta*(1-linkSize[s]/Max(.000001f,delta.magnitude));
                    if(k==start+1 || pass>=2)fibre[k]-=fix;
                    else{fibre[k-1]+=fix*.5f;fibre[k]-=fix*.5f;}
                }
            }
            SeparateSilk(false);
            for(int i=0;i<Total;i++)
            {
                if(i%Nodes==0)continue;
                V3 p=fibre[i];
                p.z=Max(p.z,Front(p)+.005f);
                fibre[i]=p;
            }
        }
        // A final lift off a pleat can squeeze neighbouring links together.
        // Only revisit crowded contacts, with a smaller safety margin, to
        // avoid pulling a strand back through its neighbour on the next step.
        for(int sweep=0;sweep<4;sweep++)
        {
            if(!SeparateSilk(false,.00326f))break;
            for(int i=0;i<Total;i++)
            {
                if(i%Nodes==0)continue;
                fibre[i].z=Max(fibre[i].z,Front(fibre[i])+.004f);
            }
        }
        for(int i=0;i<Total;i++)
            inertia[i]=V3.ClampMagnitude((fibre[i]-priorFibre[i])/dt,1.6f);
        if(measureFibres)InspectFringe();
    }

    bool SeparateSilk(bool audit,float thickness=Contact)
    {
        bool moved=false;
        // Capsule broad phase. Project the closest pair of points, even when
        // the closest point lies halfway down a link rather than at its end.
        V3 pad=V3.one*(audit?.005f:Contact+.0004f);
        for(int i=0;i<Total;i++)
        {
            if(i%Nodes==0)continue;
            extentMin[i]=V3.Min(fibre[i],fibre[i-1])-pad;
            extentMax[i]=V3.Max(fibre[i],fibre[i-1]);
        }
        for(int a=1;a<Total-Nodes;a++)
        {
            if(a%Nodes==0)continue;
            V3 lo=extentMin[a],hi=extentMax[a];
            for(int b=(a/Nodes+1)*Nodes+1;b<Total;b++)
            {
                if(b%Nodes==0 || hi.y<extentMin[b].y || lo.y>extentMax[b].y ||
                   hi.x<extentMin[b].x || lo.x>extentMax[b].x ||
                   hi.z<extentMin[b].z || lo.z>extentMax[b].z)continue;
                V3 d=fibre[a]-fibre[a-1],e=fibre[b]-fibre[b-1],r=fibre[a-1]-fibre[b-1];
                float dd=V3.Dot(d,d),ee=V3.Dot(e,e),de=V3.Dot(d,e);
                float dr=V3.Dot(d,r),er=V3.Dot(e,r);
                float det=dd*ee-de*de;
                float u=det>1e-13f?Clamp01((de*er-ee*dr)/det):0;
                float v=(de*u+er)/Max(ee,1e-10f);
                if(v<0){v=0;u=Clamp01(-dr/Max(dd,1e-10f));}
                if(v>1){v=1;u=Clamp01((de-dr)/Max(dd,1e-10f));}
                V3 gap=r+d*u-e*v;
                float sq=gap.sqrMagnitude;
                if(audit){worstGap=Min(worstGap,Sqrt(sq));continue;}
                if(sq>=thickness*thickness)continue;
                float x=a%Nodes==1?0:1-u,y=b%Nodes==1?0:1-v;
                float weight=x*x+u*u+y*y+v*v;
                if(weight<1e-6f)continue;
                float distance=Sqrt(sq);
                V3 n=distance>.000001f?gap/distance:(radial[a/Nodes]-radial[b/Nodes]).normalized;
                V3 push=n*((thickness-distance)/weight);
                moved=true;
                fibre[a-1]+=push*x;fibre[a]+=push*u;
                fibre[b-1]-=push*y;fibre[b]-=push*v;
                if(measureFibres)touches++;
            }
        }
        return moved;
    }

    public void BeginFringeReplay(){BeginFringeCheck();}
    public bool FinishFringeReplay()
    {
        measureFibres=false;
        Debug.LogFormat("GYH fringe replay: contacts={0}, minimum clearance={1:F3}mm, maximum length error={2:F3}mm",
            touches,(worstGap-2*SilkRadius)*1000,worstLength*1000);
        return touches>0 && worstGap>=2*SilkRadius && worstLength<.001f && skirtGap>SilkRadius;
    }
    void BeginFringeCheck()
    {
        measureFibres=true;touches=0;
        worstGap=.005f;skirtGap=1;
        worstLength=restSpeed=relativeSwing=pinError=0;
        previousSpan=V3.zero;
    }
    void InspectFringe()
    {
        SeparateSilk(true);
        for(int i=0;i<Total;i++)
        {
            if(i%Nodes==0)pinError=Max(pinError,(fibre[i]-guidePoint[i]).magnitude);
            else worstLength=Max(worstLength,Abs((fibre[i]-fibre[i-1]).magnitude-linkSize[i/Nodes]));
            skirtGap=Min(skirtGap,fibre[i].z-Front(fibre[i]));
        }
        V3 span=fibre[Nodes-1]-fibre[Nodes*6-1];
        if(previousSpan==V3.zero)previousSpan=span;
        relativeSwing=Max(relativeSwing,(span-previousSpan).magnitude);
    }
    bool EndFringeCheck(int rate)
    {
        measureFibres=false;
        for(int i=0;i<Total;i++)
        {
            float v=inertia[i].magnitude;
            if(float.IsNaN(v) || float.IsInfinity(v))return false;
            restSpeed=Max(restSpeed,v);
        }
        Debug.LogFormat("GYH fringe {0}Hz contacts={1} minSurfaceGap={2:F3}mm skirtGap={3:F3}mm linkError={4:F3}mm relativeSwing={5:F2}mm pinned={6:F3}mm rest={7:F2}mm/s",
            rate,touches,1000*(worstGap-2*SilkRadius),1000*(skirtGap-SilkRadius),1000*worstLength,1000*relativeSwing,1000*pinError,1000*restSpeed);
        return touches>0 && worstGap>=2*SilkRadius && skirtGap>=SilkRadius && worstLength<.001f &&
               relativeSwing>.001f && pinError<.000001f && restSpeed<.018f;
    }
}
