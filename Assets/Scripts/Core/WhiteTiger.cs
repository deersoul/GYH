using System;

namespace GYH
{
    // Local +Z is the snout. Keep topology stable so only positions need streaming.
    public sealed class WhiteTiger : Shapes
    {
        const int White=0xfff8e7, Frost=0xbdd9e1, Shade=0x637892, Ink=0x192132;
        void Tuft(V root,V end,V wide,V lift,int tone)
        {
            V mid=root*.54f+end*.46f+lift;
            V side=wide*.64f;
            Quad(root-wide,root+wide,mid+side,mid-side,tone);
            Tri(mid-side,mid+side,end,Tint(tone,.91f));
            Tri(root-wide,mid-side,end,Tint(tone,.71f));
        }
        void Limb(V joint,int s,bool front,float phase,float step,float air,float crouch)
        {
            float dir=front?1:-1;
            float reach=step*.36f*Sin(phase)+dir*air*.51f;
            float lift=.18f*step*Math.Max(0,Cos(phase))+air*.14f;
            V paw=new V(s*(.44f+crouch*.13f),.14f+lift,dir*.72f+reach+dir*crouch*.2f);
            V elbow=joint*.55f+paw*.45f+new V(s*.055f,0,dir*-.24f);
            V ankle=paw+new V(0,.21f,-.124f);
            material=Fabric.Plain;
            Oval(joint,.29f,.386f,.345f,Frost,8,5);
            Tube(joint,elbow,.281f,.195f,Frost);
            Tube(elbow,ankle,.192f,.113f,White);
            for(int j=0;j<3;j++)
            {
                V a=elbow+(ankle-elbow)*(.18f*j+.07f);
                Tube(a,a+(ankle-elbow)*.087f,.2f-j*.016f,.189f-j*.016f,Shade,7);
            }
            Oval(paw,.224f,.16f,.274f,White,9,5);
            for(int j=-1;j<=1;j++)
            {
                V toe=paw+new V(.128f*j,-.042f,.166f-.032f*Math.Abs(j));
                Oval(toe,.084f,.094f,.145f,Frost,6,4);
                Tube(toe+North*.09f,toe+North*.256f-Up*.079f,.045f,0,Ink,5);
            }
        }
        public void Pose(Encounter f)
        {
            Count=0;
            material=Fabric.Plain;
            float t=f.Time,phase=f.TigerGait;
            float stride=f.State==ActionState.Pursuit || f.State==ActionState.Mimic?1:0;
            float crouch=f.State==ActionState.Warning?Math.Min(1,(Encounter.WarningTime-f.Remaining)*3)*
                Movement.Clamp((f.Remaining-.21f)*5,0,1):f.State==ActionState.Impact?f.Remaining/.29f:0;
            float jump=f.TigerLeap;
            float breath=.045f*Sin(t*3.7f)+stride*.061f*Sin(2*phase);
            V chest=new V(0,1.12f+breath-.34f*crouch,.51f);
            V hip=new V(.042f*Sin(phase),1.03f-breath*.5f-.16f*crouch,-.62f);
            V spine=(chest+hip)*.5f;
            Oval(spine,.55f,.51f,1.09f,Frost,14,8);
            Oval(chest,.599f,.652f,.65f,White,13,8);
            Oval(hip,.535f,.54f,.59f,Frost,12,6);
            V prev=hip-North*.44f;
            for(int k=1;k<=17;k++)
            {
                float u=k/17f;
                V next=hip+new V(u*(.85f*Sin(t*2.5f-3*u)+.44f),
                    .16f-.36f*Sin(Pi*u)+u*u*(.82f+.28f*Sin(t*3)), -.44f-1.75f*u+.41f*u*u*u);
                Tube(prev,next,.129f-u*.067f,.125f-u*.068f,k%3==0?Shade:Frost,7);
                prev=next;
            }
            for(int j=0;j<8;j++)
            {
                V plume=Ring(2*Pi*j/8);
                Tuft(prev+plume*.03f,prev+new V(.18f,.4f+.06f*Cos(j*2),-.12f)+plume*.07f,
                     V.Cross(plume,Up)*.081f,plume*.094f,Frost);
            }
            float cry=f.State==ActionState.Mimic?1:jump;
            V head=chest+new V(.045f*Sin(phase)*stride,.235f+.14f*cry-.18f*crouch,.68f+.11f*jump);
            for(int s=-1;s<=1;s+=2)
            {
                Limb(chest+Right*(s*.352f),s,true,phase+(s==1?0:Pi),stride,jump,crouch);
                Limb(hip+Right*(s*.341f),s,false,phase+(s==1?Pi:0),stride,jump,crouch);
                for(int i=0;i<8;i++)
                {
                    float a=(i+.5f)/8;
                    V top=hip*(1-a)+chest*a+Up*.52f;
                    V mid=top+new V(s*.477f,-.21f,0);
                    Tri(top-North*.056f,top+North*.076f,mid,Shade);
                    Tri(mid,mid-North*.095f+Up*.029f,mid+new V(s*.1f,-.26f,.11f),Shade);
                }
            }
            // Layered winter coat, with long cheek and shoulder locks streaming behind.
            for(int row=0;row<4;row++)
                for(int i=0;i<32;i++)
                {
                    float a=2*Pi*(i+row*.43f)/32;
                    V n=new V(Sin(a),Cos(a),0),w=new V(Cos(a),-Sin(a),0);
                    float wave=.07f*Sin(t*4+i*.95f+row);
                    V root=head-North*(.2f*row+.03f)+n*(.39f+row*.03f)-Up*(row*.043f);
                    V end=root+n*(.21f+.09f*Sin(i*3.2f+row)+wave*.34f)
                        -North*(.37f+.138f*row+jump*.32f)-Up*(.29f-.22f*n.y+wave);
                    Tuft(root,end,w*.128f,n*.106f,Tint(row==0?White:Frost,.84f+.12f*Cos(i*4.1f+row)));
                }
            Oval(head,.538f,.52f,.5f,White,16,10);
            V maw=head+North*.454f-Up*.22f;
            Oval(maw,.259f,.129f+cry*.09f,.116f,0x371425,12,6);
            Oval(maw-Up*(.126f+.085f*cry),.234f,.092f,.13f,Frost,10,5);
            for(int s=-1;s<=1;s+=2)
            {
                V x=Right*s;
                V ear=head+x*.358f+Up*.336f;
                Tube(ear,ear+x*.168f+Up*.274f,.168f,.058f,Ink,8);
                Tri(ear+North*.16f-x*.082f,ear+North*.15f+x*.137f,ear+North*.073f+x*.157f+Up*.246f,0xc57770);
                V eye=head+x*.213f+Up*.064f+North*.445f;
                Oval(eye,.151f,.093f,.056f,Ink,10,5);
                Tri(eye-x*.09f+North*.027f,eye+x*.22f+Up*.175f-North*.106f,eye+x*.118f-Up*.069f,Ink);
                material=Fabric.Light;
                Tube(eye-x*.088f+North*.061f-Up*.024f,eye+x*.094f+Up*.042f+North*.036f,.039f,.027f,0x67ffff,7);
                material=Fabric.Plain;
                Oval(eye+North*.091f,.013f,.042f,.009f,Ink,6,4);
                for(int k=0;k<3;k++)
                {
                    V edge=head+x*.475f+North*.234f+Up*(.074f-.125f*k);
                    Tri(edge+Up*.086f,edge+x*.051f-Up*.025f,edge-x*(.215f-.036f*k)+North*.258f-Up*.107f,Ink);
                }
                V lip=head+x*.129f+North*.505f-Up*.107f;
                Oval(lip,.168f,.139f,.153f,White,12,6);
                Tube(lip+x*.053f-Up*.064f+North*.09f,lip+x*.088f-Up*(.32f+.067f*cry)+North*.11f,.054f,0,0xffe7b5,8);
                for(int i=0;i<4;i++)
                {
                    V a=lip+x*.08f+North*.121f-Up*(i*.024f);
                    Tube(a,a+x*(.42f+.04f*i)+Up*(.084f-.069f*i),.009f,0,White,3);
                }
                for(int i=0;i<3;i++)
                {
                    V tip=head+North*(.476f-.062f*i)+Up*(.172f+.101f*i);
                    Tri(tip,tip+Up*.074f-North*.023f,tip+x*(.284f-i*.041f)+Up*.095f-North*.116f,Ink);
                }
            }
            Oval(head+North*.631f-Up*.031f,.114f,.067f,.071f,0x392336,10,5);
            material=Fabric.Light;
            V seal=head+North*.437f+Up*.25f;
            Quad(seal-Up*.108f+North*.068f,seal+Right*.048f,seal+Up*.104f-North*.053f,seal-Right*.048f,0xff4624);
        }
    }
}
