namespace GYH
{
    // The spirit's materials use a separate UV channel convention from River.
    public sealed partial class TuhoArt
    {
        const Fabric Fur=(Fabric)0, Face=(Fabric)1, Plume=(Fabric)2, Jewel=(Fabric)3,
            Silk=(Fabric)4, Brass=(Fabric)5, Shell=(Fabric)6, Onyx=(Fabric)7;
        const int Snow=0xfff5e1,Ice=0xacc5dd,Ink=0x30172a;

        // Swept, tapered locks. The profile curving away from the base avoids
        // sharp cones at the cheeks, bib and tips of the three tails.
        void Lock(V basePoint,V bend,V tip,V width,V depth,int tint)
        {
            V last=basePoint;
            float prev=.68f;
            for(int i=1;i<=5;i++)
            {
                float u=i*.2f,v=1-u;
                V next=basePoint*(v*v)+bend*(2*v*u)+tip*(u*u);
                float r=.012f+v*(.67f+1.04f*Sin(u*Pi));
                for(int j=0;j<8;j++)
                {
                    float a=j*Pi/4,b=(j+1)*Pi/4;
                    V l=width*Cos(a)+depth*Sin(a),h=width*Cos(b)+depth*Sin(b);
                    Quad(last+l*prev,last+h*prev,next+h*r,next+l*r,tint);
                }
                last=next;prev=r;
            }
        }

        void FoxBody()
        {
            material=Fur;
            Oval(Up*.252f,.144f,.164f,.284f,Ice,22,12);
            for(int side=-1;side<=1;side+=2)
            {
                Oval(new V(.074f*side,.217f,-.136f),.078f,.119f,.099f,Ice,14,9);
                for(int j=0;j<3;j++)
                    Lock(new V(.093f*side,.292f-.036f*j,.108f),new V(.153f*side,.275f-.045f*j,.038f),
                        new V(.146f*side,.216f-.035f*j,-.097f+.022f*j),Up*.035f,Right*.029f,Snow);
            }
            Oval(Up*.329f+North*.131f,.154f,.167f,.163f,Snow,22,12);
            for(int j=-3;j<=3;j++)
            {
                float x=j*.036f;
                Lock(new V(x,.327f,.232f),new V(x*1.41f,.209f,.279f),
                    new V(x*1.44f,.109f+6*x*x,.255f),Right*.042f,North*.048f,Snow);
            }
            V neck=Up*.359f+North*.119f;
            material=Silk;
            Tube(neck-Up*.053f,neck,.163f,.164f,0x941325,32);
            material=Brass;
            for(int k=0;k<=1;k++)
            {
                V row=neck-Up*(.053f*k);
                Tube(row-Up*.004f,row+Up*.004f,.166f,.166f,Gold,32);
            }
            V p=neck+North*.182f-Up*.047f;
            for(int s=-1;s<=1;s+=2)
            {
                // A doubled silk knot and two gold-tipped streamers.
                material=Silk;
                V last=p;
                for(int i=1;i<=12;i++)
                {
                    float a=i*Pi/6;
                    V next=p+Right*(s*.045f*(1-Cos(a)))+Up*(.024f*Sin(a)+.009f*(1-Cos(a)))-North*(.019f*(1-Cos(a)));
                    Tube(last,next,.011f,.011f,Red,6);
                    last=next;
                }
                for(int j=0;j<6;j++)
                {
                    float f=j/6f,u=(j+1)/6f;
                    V a=p+new V(s*(.019f+.105f*f),-.137f*f,.022f*Sin(f*4));
                    V b=p+new V(s*(.019f+.105f*u),-.137f*u,.022f*Sin(u*4));
                    V w=new V(.017f*s,.008f,.002f);
                    Quad(a-w,a+w,b+w,b-w,Red);
                    material=Brass;
                    Tube(a+w,b+w,.0017f,.0017f,Gold,4);
                    material=Silk;
                }
            }
            material=Brass;
            Oval(p,.032f,.033f,.021f,Gold,14,8);
            material=Jewel;
            Oval(p+North*.014f,.020f,.022f,.016f,0x35ded2,14,8);
            V bell=p+new V(0,-.067f,.021f);
            material=Brass;
            Tube(p-Up*.02f,bell,.009f,.011f,Gold);
            Oval(bell,.037f,.039f,.037f,0xffc45c,20,12);
            Tube(bell-Up*.002f,bell+Up*.004f,.039f,.039f,Gold,20);
            material=Onyx;
            Oval(bell+North*.033f-Up*.012f,.006f,.006f,.005f,Ink);
            Tube(bell+North*.033f-Up*.012f,bell+North*.015f-Up*.037f,.003f,.002f,Ink,5);
        }
        // Negative UV.y selects a joint in the companion shader. All four legs
        // share one mesh, with separate upper legs, shins and level paws.
        void LegJoint(int start,int index)
        {
            for(int k=start;k<Count;k++) Surface[k].y=-1-index;
        }

        void FoxPaw()
        {
            for(int i=0;i<4;i++)
            {
                bool rear=i>=2;
                int start=Count;
                material=Fur;
                Oval(Up*(-.063f),rear?.063f:.051f,.116f,rear?.067f:.053f,Ice,14,9);
                LegJoint(start,3*i);

                start=Count;
                Tube(Up*(-.15f),new V(),.028f,.041f,Ice,12);
                Oval(new V(),.042f,.042f,.044f,Ice,12,7);
                material=Silk;
                Tube(Up*(-.126f),Up*(-.107f),.035f,.038f,0xb7212e,14);
                material=Brass;
                Tube(Up*(-.108f),Up*(-.102f),.039f,.040f,Gold,14);
                LegJoint(start,3*i+1);

                start=Count;
                material=Fur;
                Oval(new V(0,.003f,.015f),.047f,.044f,.062f,Snow,16,8);
                for(int j=-1;j<=1;j++)
                    Oval(new V(j*.024f,-.016f,.054f-.007f*j*j),.020f,.028f,.031f,Snow,10,6);
                LegJoint(start,3*i+2);
            }
        }
        internal static V Brush(float t,float a)
        {
            float r=.002f+Sin(t*Pi)*(.088f+.112f*t+.004f*Sin(7*a+8*t));
            float bend=.18f+1.65f*t;
            return new V(.057f*Sin(t*Pi*2)+r*Cos(a),
                .108f*t+.57f*t*t+Sin(a)*r*Cos(bend),
                -.916f*t+.36f*t*t*t+Sin(a)*r*Sin(bend));
        }
        // Swept wisps share the plume coordinates, so wind and highlights
        // continue along the silhouette without additional renderers.
        static V Wisp(float t,float a,float u)
        {
            float bend=.18f+1.65f*t;
            V normal=new V(Cos(a),Sin(a)*Cos(bend),Sin(a)*Sin(bend));
            return Brush(t,a)+normal*(-.013f+.032f*Sin(u*Pi*.76f));
        }
        void FoxTail()
        {
            for(int i=0;i<30;i++)
            for(int j=0;j<24;j++)
            {
                float t=i/30f,u=(i+1)/30f,a=j*Pi/12,b=(j+1)*Pi/12;
                Patch(Brush(t,a),Brush(t,b),Brush(u,b),Brush(u,a),Snow,Plume,a,t,b,u);
            }
            for(int j=0;j<9;j++)
            {
                float start=.39f+.174f*Sin(j*2.4f),angle=j*(2*Pi/9);
                for(int i=0;i<8;i++)
                {
                    float x=i/8f,y=(i+1)/8f,t=start+.373f*x,u=start+.373f*y;
                    float a=angle+.21f*x,b=angle+.21f*y;
                    float w=.265f*(1-x*x),v=.265f*(1-y*y);
                    Patch(Wisp(t,a-w,x),Wisp(t,a+w,x),Wisp(u,b+v,y),Wisp(u,b-v,y),
                        Snow,Plume,a-w,t,b+v,u);
                    // A lock narrows and twists. Use the angle of each corner
                    // rather than the rectangular UVs of the main tail rings.
                    Surface[Count-5].x=a+w;
                    Surface[Count-1].x=b-v;
                }
            }
        }

        internal static V EarPoint(int side,float x,float t,bool back)
        {
            float v=1-t;
            float half=.083f*v+.021f*Sin(Pi*t);
            return new V(side*(.133f+.085f*t+.006f*Sin(t*Pi)+half*x),
                .072f+t*.259f-.034f*x*v,
                .048f-.117f*t-.044f*x*v+(back?-.112f:-.041f)*v*(1-x*x)+.017f*Sin(Pi*t));
        }
        void Ear(int side)
        {
            for(int j=0;j<10;j++)
            for(int i=0;i<12;i++)
            {
                float x=j*.2f-1,z=x+.2f,t=i/12f,u=(i+1)/12f;
                Patch(EarPoint(side,x,t,false),EarPoint(side,z,t,false),
                    EarPoint(side,z,u,false),EarPoint(side,x,u,false),Snow,Shell,x,t,z,u);
                material=Fur;
                Quad(EarPoint(side,x,t,true),EarPoint(side,x,u,true),
                    EarPoint(side,z,u,true),EarPoint(side,z,t,true),Ice);
            }
            V clasp=EarPoint(side,.95f,.249f,false);
            material=Brass;
            Oval(clasp,.016f,.018f,.016f,Gold,10,6);
            V end=clasp+new V(.017f*side,-.042f,.014f);
            Tube(clasp,end,.003f,.003f,Gold,6);
            material=Jewel;
            Oval(end,.011f,.019f,.011f,0x42dbc5,10,6);
        }

        static float Soft(float x){return (float)System.Math.Exp(-x*x);}
        internal static V Skull(float a,float b)
        {
            float h=Sin(b),r=Cos(b);
            float x=.202f*Sin(a)*r*(1+.19f*h),y=.016f+.176f*h;
            float z=-.023f+.208f*Cos(a)*r;
            if(Cos(a)>0)
            {
                float cheek=Soft(((float)System.Math.Abs(x)-.099f)/.064f)*Soft((y+.041f)/.049f);
                float muzzle=Soft(x/.074f)*Soft((y+.058f)/.061f);
                z+=Cos(a)*r*(.036f*cheek+.106f*muzzle);

                // Give each eye its own shallow convex surface. Blend back to
                // the bridge and cheek outside the lids to keep a continuous skull.
                float dx=(float)System.Math.Abs(x)-.09f,dy=y-.008f;
                float d=dx*dx/(.040f*.040f)+dy*dy/(.036f*.036f);
                float w=(float)System.Math.Max(0,System.Math.Min(1,(2.6f-d)/1.76f));
                float dome=.173f-.75f*dx-.0055f*d;
                z+=(dome-z)*w*w*(3-2*w);
            }
            return new V(x,y,z);
        }

        void FoxHead()
        {
            // A single surface from forehead to snout, including the eyelids.
            material=Face;
            const int rings=48;
            for(int j=0;j<rings*2;j++)
            for(int i=0;i<rings;i++)
            {
                float a=Pi*((float)j/rings-1),b=Pi*((float)i/rings-.5f);
                Quad(Skull(a,b),Skull(a+Pi/rings,b),Skull(a+Pi/rings,b+Pi/rings),Skull(a,b+Pi/rings),Snow);
            }
            for(int s=-1;s<=1;s+=2)
            {
                material=Fur;
                for(int i=0;i<4;i++)
                {
                    V p=new V(s*.117f,.033f-.034f*i,.017f);
                    V tip=new V(s*(.219f-.011f*i+.014f*Sin(i*1.52f)),.056f-.045f*i,-.047f-.017f*i);
                    Lock(p,p+new V(.072f*s,-.016f-.008f*i,.048f),tip,Up*(.046f-.004f*i),North*.074f,i==0?Snow:Ice);
                    if(i<3)
                        Lock(p,p+new V(.076f*s,-.012f,.119f),tip+new V(-.006f*s,-.025f,.075f),
                            Up*.024f,North*.023f,Snow);
                }
            }
            material=Onyx;
            Oval(new V(0,-.05f,.262f),.022f,.014f,.014f,Ink,18,10);
            material=Brass;
            V centre=new V(0,.106f,.162f);
            // A crescent cradles the jade drop, following the brow.
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<12;j++)
                {
                    float a=2.23f*j/12,b=2.23f*(j+1)/12;
                    V l=centre+new V(s*.039f*Sin(a),-.039f*Cos(a),.024f*Cos(a));
                    V h=centre+new V(s*.039f*Sin(b),-.039f*Cos(b),.024f*Cos(b));
                    Tube(l,h,.006f*(1-j/13f),.006f*(1-(j+1)/13f),Gold,6);
                }
                for(int j=0;j<3;j++)
                {
                    float x=.047f+.019f*j,y=.089f+.013f*j;
                    float r=.006f-.001f*j;
                    Oval(new V(s*x,y,.165f-j*.013f),r,r,r,Gold,8,4);
                }
            }
            material=Jewel;
            Oval(centre+North*.006f,.014f,.026f,.013f,0x38dccc,16,10);
        }
    }
}
