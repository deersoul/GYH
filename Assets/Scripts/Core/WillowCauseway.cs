using System;
namespace GYH
{
    public sealed partial class Ferry
    {
        void WillowCauseway()
        {
            Patch(new V(-22,-.31f,59),new V(22,-.31f,59),new V(22,-.31f,96),new V(-22,-.31f,96),0x225967,Fabric.Water);
            for(int i=0;i<74;i++)
            {
                float z=59+i*.5f;
                float w=z<90?3.74f:6.4f;
                material=Fabric.Granite;
                Box(new V(0,-.46f,z),w*2,.89f,.519f,0x524e48);
                float x=-w;
                while(x<w-.02f)
                {
                    float b=Math.Min(w,x+Rand(.63f,1.82f));
                    Box(new V((x+b)*.5f,-.053f,z),(b-x)-.014f,.13f,.488f,Tint(0x8c8178,Rand(.77f,1.12f)));
                    x=b;
                }
                for(int side=-1;side<=1;side+=2)
                {
                    V p=new V(side*(w-.09f),0,z);
                    if(i%12==4)
                    {
                        material=Fabric.Wood;
                        Tube(p,p+Up*1.64f,.09f,.066f,Timber);
                        Lamp(p+Up*1.91f,.56f);
                    }
                    if(i%2==0)Reeds(p+Right*(side*Rand(.4f,2.3f))-Up*.31f);
                    Grass(p,i);
                    material=Fabric.Granite;
                    if(i%3==0)Oval(p+Right*(side*Rand(1,4)),Rand(.63f,2),Rand(.29f,1.05f),1.43f,0x424a59);
                    if(i%9==2)PineTree(p+Right*(side*Rand(4,8)),Rand(6,11));
                }
            }
            House(new V(-5.82f,0,92),1);House(new V(5.82f,0,92),-1);
            Willow(new V(-5.14f,0,87),1);
        }
    }
}
