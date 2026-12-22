using UnityEngine;
using static UnityEngine.Mathf;
using V3=UnityEngine.Vector3;

sealed partial class InnkeeperBody
{
    bool trousers;
    public void MotherSilk(){material.SetFloat("_Resident",7);}
    public static InnkeeperBody Villager(Transform parent,int id)
    {
        var node=new GameObject(GYH.Hollow.Names[id]);
        node.transform.SetParent(parent,false);
        var rig=node.AddComponent<InnkeeperBody>();
        rig.trousers=id==0 || id==3;
        rig.Build();
        rig.material.SetFloat("_Resident",id+1);
        return rig;
    }
    // The jacket, wrists and finger bones are shared. Gather the baji just above
    // the ankle ties, and bind the waist of each leg into the pelvis.
    void Baji()
    {
        foreach(int side in new[]{-1,1})
        {
            V3 foot=X*(.119f*side);
            Bind(0);
            Bead(Cloth.Brocade,foot+Y*.071f+Z*.04f,.075f,.07f,.149f,22);
            Bead(Cloth.Cord,foot+Y*.033f+Z*.042f,.077f,.023f,.151f,22);
            Grid(Cloth.Ivory,24,4,(u,v)=>foot+Y*(.086f+.141f*v)+Ring(Tau*u)*(.057f+.018f*v));
            Grid(Cloth.Wine,40,26,(u,v)=>{
                Bind(0,hips,Ease(.28f,.88f,v));
                float a=u*Tau;
                float folds=.007f*Sin(a*8+v*5)+.005f*Sin(a*13-5*v);
                float radius=.067f+.05f*Ease(.08f,.22f,v)+.012f*Sin(v*3.4f)
                    +folds+.006f*Sin(56*v+3*Sin(a))*Exp(-Pow((v-.22f)*6,2));
                return new V3(side*(.119f-.023f*v)+Sin(a)*radius,.157f+.741f*v,
                    Cos(a)*radius*(1+.23f*v)+.014f*Sin(v*PI));
            },true,2);
            Bind(0);
            Grid(Cloth.Brocade,32,5,(u,v)=>foot+Y*(.18f+.047f*v)+Ring(u*Tau)*(.082f+.003f*Sin(14*v)));
            Bead(Cloth.Cord,foot+Y*.203f+Z*.08f,.026f,.013f,.009f);
        }
        Bind(hips);
        Grid(Cloth.Jade,64,18,(u,v)=>{
            float a=u*Tau;
            float fold=(1-v)*(.009f*Cos(12*a+v*1.2f)+.006f*Sin(a*19-5*v));
            float w=.256f-.077f*v+fold;
            return new V3(w*Sin(a),.675f+.441f*v+.017f*Sin(a*4)*(1-v),w*.889f*Cos(a));
        },true,4);
        Grid(Cloth.Brocade,64,8,(u,v)=>new V3(.207f*Sin(Tau*u),.995f+.11f*v+.011f*Cos(2*Tau*u+v),.189f*Cos(Tau*u)),true,3);
        for(int i=0;i<2;i++)
        {
            float h=.999f+i*.086f;
            Grid(Cloth.Gold,64,1,(u,v)=>new V3(.21f*Sin(Tau*u),h+.004f*v+.009f*Cos(2*Tau*u),.192f*Cos(Tau*u)));
        }
        Bead(Cloth.Gold,new V3(.124f,1.046f,.158f),.039f,.034f,.013f,20);
        Bead(Cloth.Stone,new V3(.124f,1.046f,.168f),.029f,.026f,.009f,20);
        Grid(Cloth.Cord,7,22,(u,v)=>new V3(.137f+.04f*u+.039f*v,1.04f-.346f*v,
            .16f+.056f*v+.009f*Sin(9*v+3*u)),false);
    }
}
