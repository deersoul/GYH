namespace GYH
{
    // The chamber faces +Z. Keeping each moving part separate lets the
    // untouched bowl, sliding door and the child's sleeves move independently.
    public sealed class SupperArt:Shapes
    {
        public enum Piece { Room, Door, Upper, Cuff, Hand, Cloth }
        const int Pine=0x6d3826,Lacquer=0x85282a,Brass=0xeab967,Dark=0x361b1a;
        public SupperArt(Piece piece)
        {
            material=Fabric.Wood;
            if(piece==Piece.Room)Room();
            if(piece==Piece.Door)Panel(0,0,0xabc6d4);
            if(piece==Piece.Upper || piece==Piece.Cuff)
            {
                bool cuff=piece==Piece.Cuff;
                material=Fabric.ChildSilk;
                Oval(new V(),.078f,.076f,.077f,0xf4a437,16,9);
                Tube(new V(),North*.19f,.075f,cuff?.063f:.085f,0xffb943,24);
                for(int i=0;i<5;i++)
                {
                    float z=(cuff?.089f:.025f)+i*.02f,r=cuff?.076f-z*.052f:.078f+z*.05f;
                    Tube(North*z,North*(z+.021f),r,r,cuff?(i==3?0xffebd5:0xb41b35):
                        i==0?0x7d1737:i==1?0xfdb746:i==2?0x237774:i==3?0xffda85:0xa82642,22);
                }
            }
            if(piece==Piece.Cuff)
            {
                // A recessed lining closes the sleeve when seen end-on.
                Tube(North*.19f,North*.192f,.066f,.065f,0xffe1bd,28);
                Tube(North*.192f,North*.195f,.065f,.039f,0x791933,28);
                Tube(North*.195f,North*.196f,.04f,0,0x39142a,28);
            }
            if(piece==Piece.Hand)
            {
                material=Fabric.Skin;
                const int skin=0xffbd99;
                Tube(North*(-.028f),North*.024f,.024f,.022f,skin,16);
                Oval(new V(0,0,.027f),.028f,.018f,.043f,skin,16,8);
                for(int k=0;k<4;k++)
                {
                    float x=(k-1.5f)*.012f;
                    V p=new V(x,0,.042f),q=new V(x*1.12f,-.004f,k==3?.067f:k==1?.084f:.078f);
                    Tube(p,q,.0074f,.006f,skin);
                    Oval(q,.006f,.006f,.006f,skin);
                }
                Tube(new V(.018f,.001f,.014f),new V(.035f,-.005f,.052f),.013f,.008f,skin);
            }
            if(piece==Piece.Cloth)
            {
                material=Fabric.Silk;
                Oval(new V(),.142f,.025f,.133f,0xf5c877,28,7);
                Oval(Up*.022f,.038f,.021f,.037f,0x932338);
            }
        }
        void Panel(float x,float z,int hue)
        {
            material=Fabric.Paper;
            Box(new V(x,1.11f,z),.91f,2.01f,.025f,hue);
            material=Fabric.Wood;
            for(int i=-5;i<=5;i++)
            {
                Box(new V(x+.088f*i,1.08f,z+.032f),i%5==0?.043f:.013f,2.045f,.025f,Dark);
                for(int s=-1;s<=1;s+=2)
                    Box(new V(x+i*.088f,.976f+s*.487f,z+.053f),.041f,.041f,.018f,Pine);
            }
            for(int i=0;i<22;i++)
                Box(new V(x,.13f+i*.093f,z+.03f),.904f,i%6==0?.036f:.012f,.028f,Dark);
            Box(new V(x,.191f,z+.054f),.903f,.344f,.048f,Pine);
            for(int s=-1;s<=1;s+=2)
                Box(new V(x,.196f+s*.108f,z+.082f),.792f,.013f,.016f,Dark);
            Oval(new V(x+.353f,.737f,z+.055f),.045f,.045f,.015f,Brass);
        }
        void Room()
        {
            for(int j=0;j<21;j++)
                Box(new V(0,-.053f,-1.56f+.25f*j),6,.099f,.248f,j%2==0?0xae6636:0xc37a44);
            Box(new V(0,1.32f,-1.51f),6,2.81f,.13f,Dark);
            for(int j=-3;j<=3;j++)
            {
                if(j!=-1)Panel(j*.923f,-1.23f,j%2==0?0xffbe69:0xef9652);
                if(j%2==0)Tube(new V(j*.925f,0,-1.1f),new V(j*.925f,2.7f,-1.1f),.083f,.085f,Dark,16);
            }
            material=Fabric.Water;
            Box(new V(-.923f,1.105f,-1.39f),.95f,2.21f,.03f,0x52829a);
            material=Fabric.Wood;
            for(int s=-1;s<=1;s+=2)
            {
                Box(new V(s*2.55f,1.47f,.3f),.13f,3.1f,4.3f,Pine);
                Box(new V(0,s>0?2.14f:.058f,-1.128f),6,.099f,.166f,Dark);
                Chest(s*1.55f);
                Lamp(new V(s*1.13f,.39f,-.35f));
            }
            // Low lacquered table with a mother of pearl border.
            material=Fabric.Wood;
            V c=new V(0,.237f,.422f);
            Box(c,1.29f,.054f,.542f,0x8f3620);
            Box(c-Up*.009f,1.294f,.005f,.545f,Brass);
            for(int side=-1;side<=1;side+=2)
            {
                V rail=c+North*(side*.209f);
                Box(rail-Up*.05f,1.109f,.051f,.038f,Dark);
                Box(rail+Up*.028f,1.183f,.002f,.005f,Brass);
                Box(c+Right*(side*.59f)+Up*.028f,.005f,.002f,.418f,Brass);
                for(int h=-1;h<=1;h+=2)
                {
                    V foot=rail+Right*(h*.523f);
                    Tube(foot-Up*.226f,foot,.018f,.036f,Pine);
                    Oval(foot-Up*.205f,.029f,.019f,.029f,Brass);
                }
                material=Fabric.Metal;
                float x=side*.485f;
                Tube(new V(x,.274f,.277f),new V(x,.277f,.544f),.01f,.005f,Brass);
                Oval(new V(x,.28f,.253f),.024f,.007f,.039f,Brass);
                material=Fabric.Wood;
            }
            material=Fabric.Silk;
            for(int s=-1;s<=1;s+=2)
                Oval(new V(s*.315f,.02f,-.158f),.377f,.058f,.31f,s<0?0x973139:0x214146,24,8);
        }
        void Lamp(V p)
        {
            material=Fabric.Light;
            Tube(p-Up*.198f,p+Up*.19f,.128f,.126f,0xffd688,14);
            material=Fabric.Wood;
            for(int i=0;i<8;i++)
            {
                V v=p+Ring(i*Pi/4)*.128f;
                Tube(v-Up*.198f,v+Up*.19f,.005f,.005f,Dark);
            }
            for(int j=-1;j<=1;j+=2)
            {
                V v=p+Up*(j*.18f);
                Tube(v-Up*.013f,v+Up*.017f,.145f,.146f,Dark,16);
                Tube(v,v+Up*.005f,.149f,.149f,Brass,16);
            }
            Tube(p-Up*.388f,p-Up*.173f,.14f,.076f,Pine,14);
            Tube(p+Up*.2f,p+Up*.257f,.15f,.036f,Dark,12);
        }
        void Chest(float x)
        {
            V c=new V(x,.225f,-.85f);
            Box(c,.79f,.441f,.383f,Pine);
            Box(c+Up*.205f,.823f,.043f,.412f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                Box(c+new V(.34f*s,0,.197f),.026f,.405f,.012f,Dark);
                Oval(c+new V(.136f*s,.063f,.201f),.031f,.031f,.012f,Brass);
            }
            V pot=c+Up*.322f;
            Oval(pot,.118f,.132f,.118f,0x402227,23,11);
            Tube(pot+Up*.071f,pot+Up*.128f,.065f,.086f,Dark,22);
        }
    }
}