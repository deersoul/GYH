using System;

namespace GYH
{
    public sealed partial class Guide
    {
        // Knuckle-to-tip length, ordered from index to little finger.
        static readonly float[] digitLength={.074f,.082f,.076f,.061f};
        static readonly float[] digitWidth={.0094f,.0096f,.0089f,.0077f};
        readonly V[] joints=new V[4];
        public V Grip {get;private set;}
        public V Palm {get;private set;}
        public float FingerBend {get;private set;}

        // Loft through the knuckle, proximal joint, distal joint and fingertip.
        V Finger(V basePoint,V forward,V inward,V transverse,float length,float radius,
            float baseCurl,float midCurl,float tipCurl)
        {
            joints[0]=basePoint;
            for(int i=0;i<3;i++)
            {
                float angle=baseCurl+(i>0?midCurl:0)+(i>1?tipCurl:0);
                V dir=forward*Cos(angle)+inward*Sin(angle);
                joints[i+1]=joints[i]+dir*(length*(i==0?.47f:i==1?.304f:.226f));
            }
            V tip=joints[3], lastDir=(tip-joints[2]).Unit;
            for(int ring=0;ring<=10;ring++)
            {
                int i=Math.Min(2,ring/3);
                float f=Sat(ring/3f-i);
                V p=Lerp(joints[i],joints[i+1],f);
                V start=i==0?joints[1]-joints[0]:joints[i+1]-joints[i-1];
                V end=i==2?lastDir:(joints[i+2]-joints[i]).Unit;
                V tangent=Lerp(start.Unit,end,f).Unit;
                V axis=V.Cross(tangent,transverse).Unit;
                float width=radius*(1-.032f*ring+.047f*Cos(ring*2*Pi/3));
                if(ring==9) width*=.84f;
                if(ring==10){width=.0003f;p+=lastDir*radius*.58f;}
                for(int k=0;k<=12;k++)
                {
                    float phi=k*Pi/6;
                    grid[ring*Pitch+k]=p+(transverse*Cos(phi)+axis*(.91f*Sin(phi)))*width;
                }
            }
            SurfaceGrid(12,10,0xf5b99d,Fabric.Skin);
            V back=(forward*Sin(baseCurl+midCurl+tipCurl)-inward*Cos(baseCurl+midCurl+tipCurl));
            for(int j=0;j<=4;j++)
            for(int k=0;k<=4;k++)
            {
                float x=(k-2)*.5f,y=(j-2)*.5f;
                grid[j*Pitch+k]=tip+lastDir*(radius*(-.675f+.59f*y*(1-.32f*x*x)))+
                    (back*(.659f-.177f*x*x-.056f*y)+transverse*(.419f*x)) *radius;
            }
            SurfaceGrid(4,4,0xf3bdaf,Fabric.Nail,1,false);
            return tip+lastDir*radius*.58f;
        }

        void Hand(V wrist,V aim,int s,Motion a)
        {
            bool grip=s<0;
            // Forearm pronation rotates the palm down as the charm leaves the hand.
            V across=V.Cross(aim,Right).Unit;
            V inward=V.Cross(across,aim)*(-s);
            float twist=grip?-.25f:.28f+.79f*a.reach-.53f*a.draw;
            V wide=across*Cos(twist)-inward*Sin(twist);
            V palm=inward*Cos(twist)+across*Sin(twist);
            V hand=wrist+aim*.05f;
            if(!grip) Palm=hand;
            for(int j=0;j<=12;j++)
            {
                float f=Sat(j/9f),cap=Sat((j-9)/3f);
                float w=(.026f+.011f*Sin(2.14f*f))*Cos(cap*1.56f);
                float d=(.021f-.008f*f+.003f*Sin(Pi*f))*Cos(cap*1.56f);
                for(int k=0;k<=16;k++)
                {
                    float angle=2*Pi*k/16;
                    float x=Cos(angle),y=Sin(angle);
                    grid[j*Pitch+k]=wrist+aim*(.08f*f-.005f+.012f*Sin(cap*Pi/2)-.004f*x*x*f*(1-cap))+wide*(w*x)
                        +palm*(d*y+.004f*x*x*f*(1-cap)+.005f*Sin(Pi*f)*Math.Max(0,x));
                }
            }
            SurfaceGrid(16,12,0xf7bda1,Fabric.Skin);
            float grasp=grip?1:Sat(.258f+.39f*a.run+.62f*a.tuck+.34f*a.draw-.30f*a.reach+.21f*a.impact);
            for(int j=0;j<4;j++)
            {
                float x=1.5f-j;
                V knuckle=wrist+aim*(.076f-.0024f*x*x)+wide*(x*.0166f)+palm*(.002f*x*x);
                float opening=grip?.014f:.046f+.098f*a.reach;
                V forward=(aim+wide*(opening*x)).Unit;
                V lateral=V.Cross(palm,forward).Unit;
                float curl=Sat(grasp+.042f*j+(grip?0:.205f*a.reach*Sat(j-1)+.026f*Sin(a.time*2.1f+.57f*j)));
                float bend=.053f+.73f*curl;
                V tip=Finger(knuckle,forward,palm,lateral,digitLength[j],digitWidth[j],
                    bend,1.39f*curl,.86f*curl);
                if(!grip && j==0){Fingertip=tip; FingerBend=curl;}
            }
            // Opposing thumb rests against the handle, opening out on release.
            V root=hand+wide*.021f+palm*.009f-aim*.019f;
            V thumb=(wide*(.84f-.53f*grasp)+aim*.65f+palm*(.27f+.67f*grasp)).Unit;
            V thumbAcross=V.Cross(thumb,wide).Unit;
            V thumbBend=V.Cross(thumb,thumbAcross).Unit;
            Finger(root,thumb,thumbBend,thumbAcross,.069f,.0128f,
                .11f+.43f*grasp,.21f+.58f*grasp,.11f+.28f*grasp);
            if(grip)
            {
                Grip=wrist+aim*.091f+palm*.027f;
                Lantern=Grip-Up*(.266f-.147f*a.tuck)-Right*(.056f+.06f*a.tuck)
                    +North*(.102f*a.step-.069f*a.trail+.064f*a.reach)+Right*(a.turn*.069f);
                material=Fabric.Metal;
                Tube(Grip-wide*.055f,Grip+wide*.055f,.009f,.009f,0x603824,10);
                for(int k=-1;k<=1;k+=2)
                {
                    V hook=Grip+wide*(k*.053f);
                    Oval(hook,.009f,.009f,.009f,Gold,7,4);
                    Tube(hook,Lantern+wide*(k*.087f)+Up*.12f,.004f,.004f,0x703d26,6);
                }
                Lamp(Lantern,.221f);
            }
        }
    }
}
