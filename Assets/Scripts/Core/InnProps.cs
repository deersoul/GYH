namespace GYH
{
    // Static props. The innkeeper uses her own animated rig.
    public sealed class InnProps : Shapes
    {
        public InnProps(Landmark item)
        {
            if(item==Landmark.Lantern)
            {
                V p=FerryQuests.Lantern;
                Lamp(p+Up*.49f,.58f);
                material=Fabric.Ribbon;
                Tube(p+Up*.85f,p+Up*1.09f,.019f,.017f,0xd23122);
                for(int i=0;i<16;i++)
                {
                    V a=p+Ring(i*2.4f)*.52f;
                    material=Fabric.Leaf;
                    V b=a+Up*(.47f+.23f*Sin(i))+Ring(i*2.4f)*.19f;
                    Tube(a,b,.013f,.008f,0xa39a54,4);
                    Tube(b,b+(b-a)*.32f,.037f,.012f,0xf2e1b0,6);
                }
                return;
            }
            if(item==Landmark.Rope)
            {
                V post=FerryQuests.Rope;
                material=Fabric.Wood;
                Tube(post,post+Up*1.16f,.13f,.14f,0x965334,12);
                material=Fabric.Plain;
                for(int i=0;i<7;i++)
                {
                    V a=post+Up*(.5f+.084f*i);
                    Tube(a,a+Up*.068f,.168f,.168f,0xe0b36c,14);
                    Oval(a-North*.16f,.081f,.056f,.063f,0xe6bc7e);
                }
                material=Fabric.Ribbon;
                for(int i=-1;i<=1;i+=2)
                {
                    V a=post-North*.2f+Up*1.02f;
                    Tube(a,a+Right*(i*.23f)+Up*.05f,.031f,.076f,0xd91e22);
                    Tube(a,a+Right*(i*.17f)-Up*.55f-North*.16f,.031f,.052f,0xb1121d);
                }
                Lamp(post+Up*1.41f,.31f);
                return;
            }
            // Ledger, candle and low table beside her.
            V desk=FerryQuests.Inn+North*.88f;
            material=Fabric.Wood;
            Box(desk+Up*.66f,.72f,.076f,1.02f,0xb27a4d);
            for(int s=-1;s<=1;s+=2)
                Box(desk+North*(.4f*s)+Up*.33f,.56f,.66f,.09f,0x734931);
            Box(desk+Up*.733f-North*.17f,.31f,.07f,.406f,0xf3cd86,.12f);
            Lamp(desk+Up*.923f+North*.257f,.275f);
        }
    }
}
