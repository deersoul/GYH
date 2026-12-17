using System;
using System.Collections.Generic;

namespace GYH
{
    public sealed partial class Guide
    {
        // Simulate on a sparse lattice. Interpolate offsets onto the original pleats
        // and both skirt layers, keeping their embroidery and high frequency folds.
        readonly Drape skirt=new Drape(24,7,true,false,.232f);
        readonly Drape[] sleeves={new Drape(8,7,true,true,.079f),new Drape(8,7,true,true,.079f)};
        readonly Drape[] ties={
            new Drape(2,9,false,false,.075f),new Drape(2,9,false,false,.146f),
            new Drape(2,9,false,false,.075f),new Drape(2,9,false,false,.146f),
            new Drape(2,9,false,false,.112f),new Drape(2,9,false,false,.112f)};
        readonly Capsule[] legs=new Capsule[4];
        readonly Capsule[] armBones=new Capsule[2];
        Movement lastMotor;
        float lastTime,lastYaw,dt,turn;
        int drapeSteps;
        V translation,gravity;
        int tieIndex;
        public float HemTravel {get {return skirt.MaxOffset;} }
        public V HemOffset {get {return skirt.Offset(.5f,1);} }

        void BeginDrape(Movement m,float pitch)
        {
            tieIndex=0;
            dt=m.Time-lastTime;
            turn=m.Facing-lastYaw;
            translation=lastPosition-m.Position;
            if(lastMotor!=m || dt<0 || dt>.13f || translation.Length>1.8f) dt=-1;
            // Bound cosmetic work after a slow frame. Motion, combat and input
            // use the full delta. Transport the full pose change even on a hitch.
            if(dt>1f/30)dt=1f/30;
            drapeSteps=dt>1f/120+.000025f?2:1;
            translation=translation.Turn(-m.Facing);
            lastPosition=m.Position; lastYaw=m.Facing; lastTime=m.Time; lastMotor=m;
            gravity=Bend(Up*(-9.81f),-pitch);
        }
        V lastPosition;
        struct Capsule
        {
            public V a,line;
            public float inv,r;
            public Capsule(V from,V to,float radius)
            {
                a=from;line=to-from;r=radius;
                inv=1/Math.Max(.000001f,V.Dot(line,line));
            }
            public void Exclude(ref V p)
            {
                V delta=p-a;
                delta-=line*Sat(V.Dot(delta,line)*inv);
                float d=V.Dot(delta,delta);
                if(d<r*r && d>1e-10f) p+=delta*(r/(float)Math.Sqrt(d)-1);
            }
        }
        sealed class Drape
        {
            struct Link { public int a,b; public float strength; }
            readonly Link[] links;
            readonly int w,h;
            readonly bool wrap;
            readonly float limit;
            readonly V[] pos,vel,basePose,goal,prior,rest,delta;
            readonly float[] mass,lengths;
            public float MaxOffset {get;private set;}
            public Drape(int width,int height,bool closed,bool cuff,float maxDisplacement)
            {
                w=width;h=height;wrap=closed;limit=maxDisplacement;
                int n=w*h;
                pos=new V[n];vel=new V[n];basePose=new V[n];goal=new V[n];
                rest=new V[n];prior=new V[n];delta=new V[n];mass=new float[n];
                var all=new List<Link>();
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    int k=y*w+x, next=y*w+(x+1)%w;
                    float f=y/(float)(h-1);
                    mass[k]=cuff?4*f*(1-f):f;
                    if(x+1<w || wrap)
                    {
                        all.Add(new Link{a=k,b=next,strength=.78f});
                        if(y+1<h)
                        {
                            all.Add(new Link{a=k,b=next+w,strength=.27f});
                            all.Add(new Link{a=next,b=k+w,strength=.27f});
                        }
                    }
                    if(y+1<h) all.Add(new Link{a=k,b=k+w,strength=.9f});
                    if(y+2<h) all.Add(new Link{a=k,b=k+2*w,strength=.19f});
                    if(w>3 && (wrap || x+2<w)) all.Add(new Link{a=k,b=y*w+(x+2)%w,strength=.13f});
                }
                links=all.ToArray();lengths=new float[links.Length];
            }
            public V Offset(float u,float v)
            {
                float x=wrap?(u-(float)Math.Floor(u))*w:Sat(u)*(w-1),y=Sat(v)*(h-1);
                int i=Math.Min((int)x,w-1),j=Math.Min((int)y,h-2);
                int a=j*w+i,b=(i==w-1?(wrap?0:i):i+1)+j*w;
                return Lerp(Lerp(delta[a],delta[b],x-i),Lerp(delta[a+w],delta[b+w],x-i),y-j);
            }
            // Non-adjacent particles exchange equal and opposite corrections,
            // weighted by inverse mass. Adjacent cells already have structural links.
            void SeparateFolds()
            {
                float thickness=w==2?.023f:wrap && w==24?.046f:.031f;
                for(int i=0;i<pos.Length;i++)
                for(int j=i+1;j<pos.Length;j++)
                {
                    float dy=pos[j].y-pos[i].y;
                    if(Math.Abs(dy)>=thickness)continue;
                    float dx=pos[j].x-pos[i].x,dz=pos[j].z-pos[i].z;
                    float dist2=dx*dx+dy*dy+dz*dz;
                    if(dist2>=thickness*thickness)continue;
                    int du=Math.Abs(i%w-j%w);
                    if(j/w-i/w<=1 && (du<=1 || (wrap && du==w-1)))continue;
                    float sum=mass[i]+mass[j];if(sum<=0)continue;
                    V restGap=rest[j]-rest[i];
                    float min=Math.Min(thickness,.8f*restGap.Length);
                    if(dist2>=min*min)continue;
                    float length=(float)Math.Sqrt(dist2);
                    V normal=length>.00001f?new V(dx,dy,dz)*(1/length):restGap.Unit;
                    V push=normal*((min-length)/sum);
                    pos[i]-=push*mass[i];pos[j]+=push*mass[j];
                }
            }
            public void Step(Guide actor,int cols,int rows,bool reverse,Motion a,Capsule[] bones,int layer=0)
            {
                float dt=actor.dt;
                if(dt==0) return;
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    int col=x*cols/(wrap?w:w-1);
                    int row=(int)Math.Round(y*rows/(double)(h-1));
                    goal[y*w+x]=actor.grid[(reverse?rows-row:row)*Pitch+col];
                }
                MaxOffset=0;
                if(dt<0)
                {
                    Array.Copy(goal,pos,pos.Length);
                    Array.Copy(goal,basePose,pos.Length);
                    Array.Clear(vel,0,pos.Length); Array.Clear(delta,0,pos.Length);
                    return;
                }
                // Carry momentum between successive player spaces. Attenuate the
                // free motion as the cloth is drawn against the body in a roll.
                float freedom=1-.92f*a.tuck;
                int steps=actor.drapeSteps;
                float angle=-(float)Math.Atan2(Sin(actor.turn),Cos(actor.turn))/steps;
                float c=Cos(angle),sn=Sin(angle);
                float step=dt/steps;
                float damping=(float)Math.Exp(-step*(8.8f+9*a.tuck));
                float wind=1.36f*Sin(1.83f*a.time)+.69f*Sin(3.61f*a.time);
                V force=actor.gravity+new V(wind,0,-1.2f-3.2f*a.trail);
                for(int sub=1;sub<=steps;sub++)
                {
                    float t=sub/(float)steps;
                    V drift=actor.translation.Turn(angle*(sub-steps))*(1f/steps);
                    for(int k=0;k<pos.Length;k++)
                    {
                        V p=pos[k],v=vel[k];
                        V relative=new V(p.x*c+p.z*sn,p.y,p.z*c-p.x*sn)+drift;
                        pos[k]=Lerp(p,relative,freedom);
                        vel[k]=new V(v.x*c+v.z*sn,v.y,v.z*c-v.x*sn);
                        rest[k]=Lerp(basePose[k],goal[k],t);
                        prior[k]=pos[k];
                        if(mass[k]==0) { pos[k]=rest[k]; continue; }
                        V accel=force*mass[k]+(rest[k]-pos[k])*(168+220*(1-mass[k])+620*a.tuck);
                        pos[k]+=vel[k]*(step*damping)+accel*(step*step);
                    }
                    // Rest lengths follow the folded pattern as the knees tuck.
                    for(int z=0;z<links.Length;z++)
                        lengths[z]=(rest[links[z].a]-rest[links[z].b]).Length;
                    for(int pass=0;pass<3;pass++)
                    {
                        for(int z=0;z<links.Length;z++)
                        {
                            int idx=pass==1?links.Length-z-1:z;
                            Link link=links[idx];
                            int i=link.a,j=link.b;
                            float sum=mass[i]+mass[j]; if(sum==0) continue;
                            float dx=pos[j].x-pos[i].x,dy=pos[j].y-pos[i].y,dz=pos[j].z-pos[i].z;
                            float dist=(float)Math.Sqrt(dx*dx+dy*dy+dz*dz);
                            if(dist<.00001f) continue;
                            float scale=(dist-lengths[idx])*link.strength/(dist*sum);
                            dx*=scale;dy*=scale;dz*=scale;
                            pos[i].x+=dx*mass[i];pos[i].y+=dy*mass[i];pos[i].z+=dz*mass[i];
                            pos[j].x-=dx*mass[j];pos[j].y-=dy*mass[j];pos[j].z-=dz*mass[j];
                        }
                        if(pass==1)SeparateFolds();
                        for(int k=0;k<pos.Length;k++)
                        {
                            if(mass[k]==0) continue;
                            V d=pos[k]-rest[k];
                            float max=limit*mass[k]*freedom;
                            if(V.Dot(d,d)>max*max) pos[k]=rest[k]+d*(max/d.Length);
                            if(bones!=null)
                                for(int b=0;b<bones.Length;b++) bones[b].Exclude(ref pos[k]);
                            if(pass==2 && layer>0)
                                actor.ProjectCloth(ref pos[k],layer==1?.017f:.014f,layer>1);
                            if(wrap && a.tuck<.05f) pos[k].y=Math.Max(.061f,pos[k].y);
                        }
                    }
                    for(int k=0;k<pos.Length;k++)
                    {
                        V v=(pos[k]-prior[k])*(1/step);
                        vel[k]=V.Dot(v,v)>36?v*(6/v.Length):v;
                    }
                }
                for(int k=0;k<pos.Length;k++)
                {
                    basePose[k]=goal[k];
                    delta[k]=pos[k]-goal[k];
                    MaxOffset=Math.Max(MaxOffset,delta[k].Length);
                }
            }
        }
    }
}
