namespace GYH
{
    public sealed class ShrineProps : Shapes
    {
        public enum Piece { Tracks,Boat,Fire,Older,Younger,Foot,Trousers,Cap,Yeoul,San,YeoulL,YeoulR,SanL,SanR,Soha,SeatedSoha }
        public ShrineProps(Piece kind)
        {
            if(kind==Piece.Tracks)
            {
                material=Fabric.Light;
                for(int i=0;i<33;i++)
                for(int j=-1;j<=1;j+=2)
                {
                    float z=58.7f+i*.455f+j*.082f;
                    float x=.32f*Sin(z*.74f)+.22f+j*.42f+(i%2==0?.092f:-.092f);
                    V p=Hill.Ground(x,z)+Up*(z<59.65f?.091f:z<72.5f?.13f:.022f);
                    int c=j<0?0x40d9f5:0xf8bb43;
                    Oval(p,.049f,.012f,.067f,c,8,3);
                    Oval(p+new V(0,z<72.5f?.025f:0,.09f),.063f,.014f,.056f,c,8,3);
                }
            }
            else if(kind==Piece.Fire)
            {
                material=Fabric.Flame;
                Oval(Up*1.436f,.148f,.203f,.146f,0x4dcbff);
                Tube(Up*1.46f,Up*1.765f+Right*.063f,.139f,.005f,0x54dbff);
                material=Fabric.Light;
                Oval(Up*1.418f,.153f,.133f,.152f,0xb5ffff);
            }
            else if(kind==Piece.Boat)
            {
                material=Fabric.Light;
                for(int s=-1;s<=1;s+=2)
                {
                    V edge=North*(s*.152f);
                    Quad(Right*(-.226f)+edge*.55f,Right*.226f+edge*.55f,Right*.442f+Up*.196f,Right*(-.442f)+Up*.196f,
                        s<0?0xb87234:0x9c5425);
                    Tri(Right*(-.24f)+edge*.52f+Up*.066f,Up*.37f,Right*.24f+edge*.52f+Up*.066f,0x884224);
                    Tri(Right*(-.442f)+Up*.196f,edge+Up*.14f,Right*.442f+Up*.196f,0xd69a54);
                }
            }
            else if(kind==Piece.Cap)Bokgeon();
            else if(kind==Piece.Trousers)Baji();
            else if(kind==Piece.Foot)
            {
                Tube(Up*.04f,Up*.225f,.038f,.048f,0xf8edda);
                Oval(new V(0,.042f,.026f),.055f,.049f,.102f,0x391e29,12,6);
            }
            else if(kind==Piece.SeatedSoha)Child(true,2,true);
            else if(kind==Piece.Soha)Child(true,0,true);
            else if(kind==Piece.Older || kind==Piece.Younger)Child(kind==Piece.Older,0);
            else if(kind==Piece.Yeoul || kind==Piece.San)Child(kind==Piece.Yeoul,2);
            else Child(kind==Piece.YeoulL || kind==Piece.YeoulR,kind==Piece.YeoulL || kind==Piece.SanL?-1:1);
        }
        // Each trouser leg and shoe rotates around its own hip.
        void Baji()
        {
            V p=Up*(-.546f);
            material=Fabric.ChildSilk;
            Tube(p+Up*.053f,p+Up*.195f,.052f,.055f,0xffefdd,14);
            Oval(p+new V(0,.046f,.028f),.058f,.05f,.108f,0x202639,16,7);
            Oval(p+new V(0,.029f,.03f),.059f,.025f,.111f,0x6a5540,16,5);
            Tube(p+Up*.14f,p+Up*.244f,.051f,.09f,0xafbec6,18);
            Tube(p+Up*.235f,p+Up*.55f,.092f,.084f,0xe4dfca,18);
            Oval(p+Up*.235f,.094f,.077f,.098f,0xd3d6c6,18,8);
            Tube(p+Up*.122f,p+Up*.166f,.058f,.062f,0x243964,14);
            Tube(p+Up*.155f,p+Up*.162f,.063f,.063f,0xe4b266,14);
        }
        void Bokgeon()
        {
            material=Fabric.ChildSilk;
            V crown=new V(0,.113f,-.019f);
            Oval(crown,.115f,.089f,.135f,0x1b2339,26,12);
            for(int i=0;i<32;i++)
            {
                float a=i*Pi/16,b=(i+1)*Pi/16;
                V r=Ring(a),s=Ring(b);
                V u=new V(.112f*r.x,.025f+.021f*r.z,.127f*r.z-.008f);
                V v=new V(.112f*s.x,.025f+.021f*s.z,.127f*s.z-.008f);
                Quad(u,v,v+Up*.064f,u+Up*.064f,0x151a2b);
                Tube(u,v,.0024f,.0024f,0xecbe69,6);
                Tube(u+Up*.044f,v+Up*.044f,.0017f,.0017f,0xd19544,6);
            }
            for(int j=-1;j<=1;j+=2)
            {
                V a=new V(.065f*j,.112f,-.105f);
                for(int i=0;i<10;i++)
                {
                    V b=a+new V(.002f*j,-.029f,-.004f+.006f*Sin(i*.58f));
                    V w=Right*(.055f-.001f*i);
                    Quad(a-w,a+w,b+w,b-w,0x1a2032);
                    if(i==8)Quad(a-w,a+w,a+w-Up*.004f,a-w-Up*.004f,0xbc8746);
                    a=b;
                }
            }
            V c=new V(0,.069f,.121f);
            material=Fabric.Metal;
            Oval(c,.021f,.021f,.005f,0xe1b761,16,6);
            Oval(c+North*.005f,.014f,.014f,.004f,0x23aaa5,14,5);
            Oval(c+new V(-.004f,.005f,.009f),.003f,.003f,.002f,0xfff3c1);
        }
        void Child(bool older,int part,bool soha=false)
        {
            int skirt=older?0xc32541:0x16326a, coat=older?0xffbd43:0x2393cc;
            // Other story scenes keep the combined costume. The pier uses separate sleeves.
            if(part==0 || part==2)
            {
                material=Fabric.ChildSilk;
                if(!older)
                {
                    Tube(Up*.408f,Up*.683f,.198f,.153f,coat,28);
                    Tube(Up*.391f,Up*.43f,.204f,.2f,skirt,28);
                    Tube(Up*.418f,Up*.426f,.205f,.205f,0xe9b548,28);
                    Tube(Up*.558f,Up*.612f,.18f,.172f,skirt,28);
                    Oval(new V(-.086f,.582f,.154f),.031f,.031f,.012f,0xe8b645);
                    Oval(new V(-.086f,.582f,.162f),.019f,.019f,.011f,0x2acebb);
                }
                else for(int j=0;j<48;j++)
                {
                    float a=Pi*j/24,b=Pi*(j+1)/24;
                    V r=Ring(a),s=Ring(b);
                    V p=Up*.126f+r*(j%2==0?.261f:.248f),q=Up*.126f+s*(j%2==1?.261f:.248f);
                    Quad(p,q,Up*.698f+s*.131f,Up*.698f+r*.131f,Tint(skirt,j%2==0?.8f:1.12f));
                    V rim=Up*.019f;
                    Quad(p,p+rim,q+rim,q,0xffbb48);
                    Quad(p+rim,p+rim*1.8f,q+rim*1.8f,q+rim,0x721535);
                    if(j%3==0)
                    {
                        V flower=Up*.21f+r*.249f;
                        V tangent=V.Cross(Up,r);
                        for(int i=0;i<5;i++)
                        {
                            float t=i*.4f*Pi;
                            V d=Up*Cos(t)+tangent*Sin(t),w=V.Cross(r,d)*.007f;
                            Quad(flower,flower+d*.013f+w,flower+d*.027f,flower+d*.013f-w,0xffce78);
                        }
                    }
                }
                Tube(Up*.616f,Up*.866f,.151f,.148f,coat,22);
                Tube(Up*.865f,Up*.934f,.15f,.06f,coat,22);
                Tube(Up*.617f,Up*.685f,.157f,.158f,older?skirt:coat,22);
                material=Fabric.Skin;
                if(!soha)Tube(Up*.869f,Up*1.045f,.064f,.06f,0xf7b398,15);
            }
            for(int s=-1;s<=1;s+=2)
            {
                material=Fabric.ChildSilk;
                V shoulder=new V(s*.117f,.834f,.004f), elbow=new V(s*.203f,.665f,.041f),cuff=new V(s*.096f,older?.651f:.709f,.202f);
                if(part==0 || part==s)
                {
                    Oval(shoulder,.083f,.068f,.087f,coat);
                    Tube(shoulder,elbow,.082f,.094f,coat,18);
                    Oval(elbow,.094f,.097f,.096f,coat,14,8);
                    Tube(elbow,cuff,.097f,.068f,coat,18);
                    for(int stripe=0;stripe<3;stripe++)
                    {
                        V axis=elbow-cuff;
                        float t=.26f+.087f*stripe;
                        Tube(cuff+axis*t,cuff+axis*(t+.088f),.078f+.002f*stripe,.08f+.002f*stripe,
                            stripe==1?0xffc051:stripe==0?0x329990:skirt,18);
                    }
                    Tube(cuff+(elbow-cuff)*.26f,cuff,.078f,.074f,skirt,18);
                    Tube(cuff+(elbow-cuff)*.16f,cuff,.079f,.076f,0xffecda,18);
                    Tube(cuff,cuff+(cuff-elbow)*.014f,.065f,.063f,skirt,18);
                    material=Fabric.Skin;
                    V palm=cuff+new V(-s*.044f,s*.016f,.021f);
                    Tube(cuff-North*.018f,palm,.029f,.026f,0xf1b199,12);
                    Oval(palm,.042f,.031f,.023f,0xffbea2,14,8);
                    for(int j=0;j<4;j++)
                    {
                        V baseJoint=palm+new V(-s*.022f,.021f-.013f*j,.01f);
                        V knuckle=baseJoint+new V(-s*(.028f-.002f*j),-.004f,.001f);
                        V end=knuckle+new V(-s*(.02f-.003f*j),-.007f,-.008f);
                        Tube(baseJoint,knuckle,.0081f,.0072f,0xffbea2);
                        Tube(knuckle,end,.0072f,.0059f,0xfab99c);
                        Oval(end,.006f,.006f,.006f,0xffc6a7,7,4);
                    }
                    V thumb=palm+new V(-s*.027f,.035f,-.004f);
                    Tube(palm+Right*(s*.015f),thumb,.014f,.009f,0xffbd9d);
                    Oval(thumb,.01f,.009f,.01f,0xffc6ae,8,4);
                }
                if(part!=0 && part!=2)continue;
                // Keep the crossed collar outside the curved front of the jeogori.
                V collar=new V(s*.063f,.923f,.086f);
                for(int j=1;j<=9;j++)
                {
                    float t=j/9f;
                    V b=new V(s*(.063f-.133f*t),.923f-.172f*t,.086f+.073f*System.Math.Min(1,t*3)+s*.006f);
                    Tube(collar,b,.021f,.021f,skirt);
                    Tube(collar+North*.018f,b+North*.018f,.012f,.012f,0xfff1d5);
                    collar=b;
                }
                material=Fabric.Ribbon;
                Oval(new V(.04f+s*.034f,.748f,.164f),.045f,.022f,.021f,skirt);
                Tube(new V(.04f,.738f,.162f),new V(.07f+s*.046f,.49f,.205f),.017f,.013f,skirt);
            }
            if(part!=0 && part!=2)return;
            material=Fabric.Metal;
            Oval(new V(.04f,.742f,.18f),.019f,.019f,.014f,0xffca3a);
        }
    }
}
