namespace GYH
{
    public sealed partial class Ferry
    {
        void FloodedVillage()
        {
            // The flooded lane is ankle deep. The short jetty sits above the river.
            Patch(new V(-22,.052f,44),new V(22,.052f,44),new V(22,.052f,59.87f),
                  new V(-22,.052f,59.87f),0x225967,Fabric.Water);
            material=Fabric.Wood;
            Box(new V(0,-.43f,53),44,.87f,18,0x34353a);
            Box(new V(1.72f,-.19f,41.6f),4.28f,.32f,5.2f,0x42362c);
            for(int i=0;i<15;i++)
            {
                V p=new V(1.72f,0,39+i*.35f);
                float w=Rand(2.03f,2.19f);
                Patch(p-Right*w,p+Right*w,p+Right*w+North*.34f,p-Right*w+North*.34f,
                      Tint(0x977d62,Rand(.81f,1.12f)),Fabric.Deck,.09f,.15f,.79f,.24f);
            }
            foreach(int s in new[]{-1,1})
            {
                V p=new V(1.72f+s*2.04f,0,39.2f);
                Post(p,false);
                Rail(p,p+North*4.65f);
                Post(p+North*4.65f,true);
                for(int j=0;j<15;j++)Reeds(new V(s*Rand(4.5f,20),-.72f,Rand(41.3f,44)));
            }
            for(int i=0;i<WillowBank.Houses.Length;i++)
            {
                V h=WillowBank.Houses[i];
                int side=h.x<0?1:-1;
                int start=Count;
                House(h+Right*(2.15f*side)-Up*(i==1?.46f:Rand(1.1f,2.05f)),side);
                // List toward the river, with dark windows in the abandoned houses.
                float angle=i%2==0?.146f:-.086f;
                for(int j=start;j<Count;j++)
                {
                    V d=Points[j]-h;
                    Points[j]=h+new V(d.x,d.y*Cos(angle)+d.z*Sin(angle),d.z*Cos(angle)-d.y*Sin(angle));
                    if(i!=1 && i!=3 && (Surface[j].z==(float)Fabric.Paper || Surface[j].z==(float)Fabric.Light))
                    {
                        Surface[j].z=(float)Fabric.Wood;
                        Colors[j]=0x473a30;
                    }
                }
            }
            foreach(V p in WillowBank.Trees)Willow(p-Up*.68f,p.x<0?1:-1);
            // Old village boundary rope and paper charms between two split posts.
            material=Fabric.Wood;
            for(int s=-1;s<=1;s+=2)
            {
                V p=new V(1+s*2.49f,0,53);
                Tube(p,p+Up*3.7f,.19f,.13f,0x623c32);
                Tube(p+Up*3.6f,p+Up*4.08f,.18f,.025f,0xaf7a49);
                Lamp(p+Up*2.07f,.61f);
                Tassel(p+Up*1.72f,1);
            }
            V last=new V(-1.49f,3.42f,53);
            for(int i=1;i<=32;i++)
            {
                float t=i/32f;
                V next=new V(-1.49f+4.98f*t,3.42f-2.3f*t*(1-t),53);
                material=Fabric.Boundary;
                Tube(last,next,.039f,.039f,Rope,6);
                if(i%3==0)
                {
                    V tail=next+new V(.08f,-Rand(.3f,.6f),-.15f);
                    Quad(last,next,tail,tail-Right*.15f,i%2==0?0x9a2921:0xffe0a2);
                }
                last=next;
            }
            for(int i=0;i<120;i++)
            {
                V p=new V(Rand(-15,15),.064f,Rand(44.5f,59.8f));
                if(i%7==0)
                {
                    material=Fabric.Wood;
                    Box(p,Rand(.6f,1.48f),.055f,.15f,Timber,Rand(0,6));
                }
                else
                {
                    V d=Ring(i*2.4f)*Rand(.08f,.18f), w=V.Cross(Up,d)*.35f;
                    material=Fabric.Plain;
                    Quad(p-d,p+w+Up*.02f,p+d,p-w,i%3==0?0xcb452a:0xc89642);
                }
            }
            for(int i=0;i<15;i++)
                if(System.Math.Abs(i*2.18f-15)>3.6f)PineTree(new V(i*2.18f-15,.04f,Rand(60.5f,61.43f)),Rand(5.15f,9.72f));
            for(int i=0;i<55;i++)
            {
                float s=i%2==0?1:-1;
                float x=1.72f+s*Rand(2.42f,19);
                material=Fabric.Granite;
                if(System.Math.Abs(x-OldPier.Launch.x)<1.89f)x-=2.47f;
                Oval(new V(x,-.37f,43.91f),Rand(.57f,1.15f),Rand(.48f,.95f),.84f,0x616672,8,5);
            }
            material=Fabric.Granite;
            for(int i=0;i<65;i++)
            {
                float x=Rand(-21,21);
                V p=i<24?new V(i%2==0?-16:16,0,Rand(44,59)):new V(x,0,60.8f);
                if(System.Math.Abs(p.x)<4.5f)continue;
                Oval(p,Rand(1.2f,2.3f),Rand(.7f,2.91f),1.3f,0x536069,7,4);
            }
            WillowCauseway();
            MountainShrine();
        }
    }
}
