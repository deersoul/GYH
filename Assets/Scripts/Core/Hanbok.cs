using System;

namespace GYH
{
    public sealed partial class Guide
    {
        // Pleat frequencies are part of the cut, independent of animation.
        static readonly V[] folds=MakeFolds();
        static V[] MakeFolds()
        {
            var data=new V[Pitch*(Rows+1)];
            for(int j=0;j<=Sectors;j++)
            for(int k=0;k<=Rows;k++)
            {
                float angle=2*Pi*j/Sectors,h=1-k/(float)Rows;
                float flutter=.4f*Sin(3*angle-3*h)+.29f*Cos(7*angle-2*h);
                float flutes=Cos(18*angle+.7f*h+.52f*flutter)+.38f*Cos(29*angle-1.77f*h);
                data[k*Pitch+j]=new V(flutter,flutes,Sin(h*1.33f));
            }
            return data;
        }
        V Panel(Motion a,int col,int row)
        {
            float h=1-row/(float)Rows;
            float k=h*h,front=directions[col].z,side=directions[col].x;
            float drift=(.033f*a.step+.064f*a.reach)*k;
            V wave=folds[row*Pitch+col];
            float flutter=wave.x,flutes=wave.y;
            float height=.181f+.079f*a.run+.132f*a.stance+.038f*flutter+.013f*flutes
                +.078f*a.step*front+.084f*side*a.reach+.077f*a.trail*(1-front);
            height+=.098f*a.reach*Sat(-front+.4f);
            V hem=new V(drift,height,-.028f-.056f*a.trail+.063f*a.reach);
            hem=Lerp(hem,new V(0,.596f,.398f),a.tuck);
            V center=Lerp(a.waist,hem,h);
            float radius=.141f+(.369f+.096f*a.stance-.297f*a.tuck)*wave.z;
            radius+=(.009f+.022f*h)*flutes+k*(.037f*flutter+.036f*a.run);
            float puff=.055f*a.run*h*(1-h)*4+.036f*a.stance;
            return center+new V(side*(radius+puff*h),0,front*(radius*.855f+.044f*h+.068f*a.run*h));
        }
        void Chima(Motion a)
        {
            const int cols=Sectors,rows=Rows;
            for(int j=0;j<=cols;j++)
            for(int k=0;k<=rows;k++)
                grid[k*Pitch+j]=Panel(a,j,k);
            skirt.Step(this,cols,rows,true,a,legs);
            for(int j=0;j<=cols;j++)
            for(int k=0;k<rows;k++)
            {
                int i=k*Pitch+j;
                grid[i]+=skirt.Offset(j/(float)cols,1-k/(float)rows);
                for(int b=0;b<legs.Length;b++) legs[b].Exclude(ref grid[i]);
                grid[i].y=Math.Max(.061f,grid[i].y);
            }
            SetInnerSurface(a);
            SurfaceGrid(cols,rows,Blue,Fabric.Skirt,3);
            // Two offset hems and a shadowed lining, leaving room for the feet to pass.
            material=Fabric.Silk;
            for(int j=0;j<cols;j++)
            {
                V l=grid[j],r=grid[j+1];
                V x=l-Ring(j*2*Pi/cols)*.043f-Up*.046f;
                V y=r-Ring((j+1)*2*Pi/cols)*.043f-Up*.046f;
                Quad(l,r,y,x,Tint(0x3c354c,.86f+.13f*Cos(j*.94f)));
                Quad(x,y,y+Up*.01f,x+Up*.01f,0xd19b63);
                V middle=(grid[0]+grid[cols/2])*.5f+Up*.12f;
                Tri(x,y,middle,0x17142a);
            }
            OuterPanel(a,-1);
            OuterPanel(a,1);
        }
        void Streamer(V root,V delta,float width,float t,Fabric cloth,int tone,float wind,Motion a)
        {
            for(int j=0;j<=22;j++)
            {
                float f=j/22f;
                V p=root+delta*f+new V(.041f*Sin(f*7-t),.05f*Sin(f*6+t),.036f*Cos(f*7-t))*f*wind;
                float angle=f*4.25f+Sin(t*3-f*9)*.7f;
                if(tieIndex<4)angle=.64f*Sin(angle);
                V edge=(Right*Cos(angle)+Up*Sin(angle)+North*(.35f*Cos(f*8-t*2))).Unit*width;
                grid[j*Pitch]=p-edge;
                grid[j*Pitch+1]=p+edge;
            }
            int id=tieIndex++;
            Drape tie=ties[id];
            tie.Step(this,1,22,false,a,null,2);
            for(int j=1;j<=22;j++)
            for(int k=0;k<2;k++) grid[j*Pitch+k]+=tie.Offset(k,j/22f);
            SeparateTail(id,root,width,delta);
            SurfaceGrid(1,22,tone,cloth,1,false);
        }
        V Bodice(Motion a,float theta,float u)
        {
            float r=.153f+.033f*Sin(Pi*u)+.004f*Sin(theta*13+u*3)-.094f*Ease((u-.79f)/.21f);
            float z=.132f+.026f*Sin(u*Pi)-.078f*Ease((u-.71f)/.29f);
            V center=Lerp(a.waist-Up*.023f,a.neck,u);
            return center+(Right*(r*Sin(theta))+North*(z*Cos(theta))).Turn(a.twist*(.46f+.54f*u));
        }
        // A continuous folded collar. Both front strips end on the very
        // same five points as the raised section around the nape.
        V Collar(Motion a,float t,int k)
        {
            float angle=1.55f+(2*Pi-3.10f)*t;
            V outward=Ring(angle+a.twist);
            float r=.063f+.003f*Sin(k*Pi/4)+.012f*Square(k*.25f);
            return a.neck+outward*r+Up*(.023f-.008f*k+.003f*Sin(t*Pi));
        }
        void Jacket(Motion a)
        {
            const int n=48;
            for(int j=0;j<=n;j++)
            for(int k=0;k<=15;k++)
            {
                float theta=j*2*Pi/n,u=k/15f;
                grid[k*Pitch+j]=Bodice(a,theta,u);
            }
            SurfaceGrid(n,15,0xfff0db,Fabric.Ivory,2);
            for(int k=0;k<=8;k++)
            for(int j=0;j<=32;j++)
            {
                float u=k/8f;
                float theta=j*Pi/16;
                float tendon=Bell((Math.Abs(theta>Pi?theta-2*Pi:theta)-.48f-1.66f*u)/.27f,(u-.37f)/.32f);
                float radius=.041f+.018f*Square(1-2*u)+.003f*Ease((u-.38f)*4)+.0027f*tendon;
                // The Blender head includes its own neck. Preserve the body index layout.
                grid[k*Pitch+j]=Sculpted?a.neck:Lerp(a.neck-Up*.031f,a.head-North*.012f,u)+Ring(theta)*radius;
            }
            SurfaceGrid(32,8,0xe8ad8f,Fabric.Neck);
            material=Fabric.Silk;
            Tube(a.waist-Up*.043f,a.waist+Up*.015f,.182f,.163f,0x1d2130,32);
            Tube(a.waist-Up*.017f,a.waist+Up*.01f,.181f,.17f,0x9c1729,32);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<=24;j++)
                for(int k=0;k<=4;k++)
                {
                    float f=j/24f,u=.115f+.885f*f;
                    float theta=s*(f*1.08f-.51f+.98f*Ease((f-.74f)/.26f)+(k-2)*(.056f+.06f*f*f));
                    grid[j*Pitch+k]=Bodice(a,theta,u)+Ring(theta+a.twist*(.46f+.54f*u))*(s>0?.012f:.006f)+Up*(.009f*f*f);
                    grid[j*Pitch+k]=Lerp(grid[j*Pitch+k],Collar(a,s>0?0:1,k),Ease((f-.80f)/.20f));
                }
                SurfaceGrid(4,24,s>0?0xfff9eb:0xd1b38a,Fabric.Silk,1,false);
                material=Fabric.Silk;
                for(int j=0;j<24;j++) Tube(grid[j*Pitch],grid[(j+1)*Pitch],.0021f,.0021f,0x584650,6);
            }
            for(int j=0;j<=32;j++)
            for(int k=0;k<=4;k++)grid[j*Pitch+k]=Collar(a,j/32f,k);
            SurfaceGrid(4,32,0xfff8e7,Fabric.Silk,1,false);
            for(int j=0;j<32;j++) Tube(grid[j*Pitch],grid[(j+1)*Pitch],.0021f,.0021f,0x584650,6);
        }
        public float Embrace;
        void Arm(Motion a,int s)
        {
            V shoulder=a.neck+(Right*(s*.168f)).Turn(a.twist)-Up*.063f;
            V wrist=shoulder+new V(s*(.166f+.058f*a.run),-.494f+.099f*a.run,.1f-s*a.step*.32f);
            if(s>0)
            {
                wrist=Lerp(wrist,a.neck+new V(.316f,.081f,.085f),a.draw);
                wrist=Lerp(wrist,a.neck+new V(.223f,.095f,.66f),a.reach);
                wrist+=new V(.057f,-.049f,-.076f)*a.snap;
                wrist=Lerp(wrist,a.neck+new V(.37f,.411f,.143f),a.lift);
                wrist=Lerp(wrist,a.neck+new V(.04f,-.18f,.625f),a.cut);
            }
            else
            {
                wrist+=new V(-.081f,.056f,-.113f)*a.stance;
                wrist=Lerp(wrist,a.neck+new V(-.531f,-.219f,-.392f),a.reach);
            }
            wrist=Lerp(wrist,a.neck+new V(.70f*s,s>0?.095f:-.045f,.16f),a.bloom);
            if(Embrace>0)wrist=Lerp(wrist,shoulder+new V(.093f*s,s>0?.017f:-.121f,.51f),Embrace);
            wrist=Lerp(wrist,a.hip+new V(.454f*s,.175f,.363f),a.tuck);
            ProjectCloth(ref wrist,.14f,true);
            V elbow=FitCuff(shoulder,ref wrist,s);
            LongestArmError=Math.Max(LongestArmError,Math.Max(Math.Abs((shoulder-elbow).Length-.302f),Math.Abs((wrist-elbow).Length-.263f)));
            Sleeve(shoulder,elbow,wrist,a,s);
            Hand(wrist,(wrist-elbow).Unit,s,a);
        }
        static V Seam(V root,V joint,V end,float u)
        {
            if(u<.33f) return Lerp(root,joint,2*u);
            if(u>.67f) return Lerp(joint,end,2*u-1);
            return Bezier(Lerp(root,joint,.66f),joint,Lerp(joint,end,.34f),(u-.33f)/.34f);
        }
        readonly V[] sleeveRays=new V[25];
        void Sleeve(V shoulder,V elbow,V wrist,Motion a,int s)
        {
            V start=shoulder-Right.Turn(a.twist)*(.079f*s)+Up*.003f;
            V spine=(wrist-start).Unit;
            V axis=V.Cross(spine,Math.Abs(spine.z)>.97f?Right:North).Unit;
            V other=V.Cross(spine,axis);
            for(int j=0;j<=24;j++) sleeveRays[j]=axis*Cos(j*Pi/12)+other*Sin(j*Pi/12);
            for(int k=0;k<=24;k++)
            {
                float u=1-k/24f;
                V center=Seam(start,elbow,wrist,u);
                center+=spine*V.Dot(Lerp(start,wrist,u)-center,spine);
                float swell=Sin(u*Pi);
                float width=(.083f+.014f*swell-.021f*u)*(.62f+.38f*Ease(u/.13f));
                V gravity=spine*spine.y-Up;
                for(int j=0;j<=24;j++)
                {
                    float angle=2*Pi*j/24;
                    V radial=sleeveRays[j];
                    float folds=.005f*Sin(7*angle+4*u)+.009f*swell*Sin(u*37+3*angle+.3f*a.time);
                    float hanging=.115f*swell*(1-a.tuck)*Sat(-radial.y+.19f);
                    grid[k*Pitch+j]=center+radial*(width+folds)*(1-.16f*Ease((u-.86f)/.14f))+gravity*hanging;
                }
            }
            Drape silk=sleeves[(s+1)/2];
            armBones[0]=new Capsule(shoulder,elbow,.055f);
            armBones[1]=new Capsule(elbow,wrist,.047f);
            silk.Step(this,24,24,false,a,armBones,2);
            SleeveContact(silk,start,wrist);
            // Share the full stitch line, including the wrap vertex. Ease the
            // gathered silk into this line without flipping a ring at the wrist.
            V seam=wrist-spine*.036f;
            for(int j=0;j<=24;j++)
            {
                V dir=sleeveRays[j%24];
                for(int k=0;k<7;k++)
                {
                    int index=k*Pitch+j;
                    V p=grid[index];
                    V q=seam+dir*(.067f+.002f*k)-spine*(k*(wrist-start).Length/27);
                    grid[index]=Lerp(q,p,Ease(k/7f));
                }
            }
            SurfaceGrid(24,24,0xffedd6,Fabric.Ivory);
            V cuff=spine;
            // Hollow turned-back cuff around the wrist rather than a solid end cap.
            for(int j=0;j<=24;j++)
            {
                V dir=sleeveRays[j%24];
                grid[Pitch+j]=wrist+cuff*.006f+dir*.059f;
                grid[2*Pitch+j]=wrist+cuff*.009f+dir*.056f;
                grid[3*Pitch+j]=wrist+cuff*.007f+dir*.052f;
            }
            SurfaceGrid(24,3,0x9c202b,Fabric.Crimson);
            material=Fabric.Silk;
            for(int j=0;j<24;j++)
            {
                V l=grid[3*Pitch+j],r=grid[3*Pitch+j+1];
                Quad(l,r,Lerp(wrist,r,.31f)-cuff*.014f,Lerp(wrist,l,.31f)-cuff*.014f,0x341d29);
                Tube(grid[j],grid[j+1],.0021f,.0021f,Gold,4);
            }
        }
    }
}


