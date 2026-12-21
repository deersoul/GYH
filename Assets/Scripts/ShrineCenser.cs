using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    // Metres above the offering table. The solid incense and the smoke share these tips.
    static readonly P[] coals={
        new P(-.086f,.509f,.009f),new P(-.008f,.571f,-.046f),new P(.075f,.481f,.036f)
    };
    const int bronze=0x866139, burnished=0xdeaa60, verdigris=0x39534b;

    void VesselBand(float height,float radius,float thickness,int tint)
    {
        Surface(56,7,Finish.Brass,tint,(u,t)=>Y*(height+thickness*Sin(Tau*t))+
            Ring(Tau*u)*(radius+thickness*Cos(Tau*t)));
    }

    void AltarLamp(int side)
    {
        P foot=new P(.733f*side,0,.095f);
        const int umber=0x532b20;
        // Low foot and curved cap with an open finial.
        float[] radii={.199f,.203f,.187f,.158f,.152f,.163f,.166f,.166f,.178f,.18f,.153f,.088f,.068f,.027f,.026f,0};
        float[] levels={0,.02f,.026f,.049f,.067f,.078f,.084f,.097f,.531f,.554f,.568f,.588f,.611f,.614f,.624f,.625f};
        Surface(32,15,Finish.Eye,umber,(u,t)=>{
            int j=RoundToInt(t*15);
            float r=radii[j];
            if(j==7 || j==8)r=.123f;
            return foot+Y*levels[j]+Ring(Tau*u)*r;
        });
        foreach(float h in new[]{.018f,.077f,.098f,.501f,.526f,.554f,.613f})
        {
            float r=h<.03f?.2f:h<.094f?.164f:h<.516f?.157f:h<.55f?.161f:h<.6f?.18f:.065f;
            Sweep(t=>foot+Y*h+Ring(Tau*t)*r,(a,t)=>.0042f,6,36,Finish.Eye,burnished);
        }
        Surface(36,10,Finish.Skin,0xfcb96b,(u,t)=>foot+Y*(.096f+.432f*t)+Ring(Tau*u)*(.148f+.009f*Sin(PI*t)));
        for(int i=0;i<10;i++)
        {
            P ray=Ring(Tau*i/10);
            Sweep(t=>foot+Y*(.09f+.449f*t)+ray*(.153f+.009f*Sin(PI*t)),
                  (a,t)=>.0061f+.002f*Cos(t*Tau),6,9,Finish.Eye,umber);
            Line(foot+ray*.173f+Y*.558f,foot+ray*.062f+Y*.613f,.006f,.004f,bronze,Finish.Eye,6);
        }
        for(int i=0;i<=8;i++)
        {
            float h=.12f+.048f*i;
            float r=.15f+.009f*Sin(PI*(h-.096f)/.432f);
            Sweep(t=>foot+Y*h+Ring(Tau*t)*r,(a,t)=>i==1 || i==7?.0037f:.0015f,4,32,Finish.Eye,0x7a3823);
        }
        Sweep(t=>foot+Y*.659f+(X*Cos(Tau*t)+Y*Sin(Tau*t))*.04f,(a,t)=>.005f,7,22,Finish.Eye,bronze);
    }

    public Mesh BuildCenser()
    {
        // Foot, stem, swept bowl, rolled rim and the return into the ash bed.
        float[] radius={0,.137f,.151f,.155f,.149f,.125f,.105f,.093f,.088f,.091f,.105f,
                        .14f,.178f,.204f,.217f,.222f,.219f,.207f,.202f,.202f,.218f,.231f,.232f,.224f,.197f,.19f,.188f,.175f};
        float[] height={0,0,.004f,.012f,.022f,.027f,.036f,.047f,.059f,.069f,.079f,
                        .089f,.104f,.124f,.146f,.168f,.189f,.209f,.218f,.233f,.238f,.242f,.249f,.256f,.256f,.251f,.234f,.189f};
        Surface(64,radius.Length-1,Finish.Brass,bronze,(u,t)=>{
            int j=RoundToInt(t*(radius.Length-1));
            return Y*height[j]+Ring(u*Tau)*radius[j];
        });
        VesselBand(.015f,.153f,.005f,burnished);
        VesselBand(.034f,.112f,.004f,bronze);
        VesselBand(.061f,.091f,.007f,burnished);
        VesselBand(.092f,.145f,.004f,burnished);
        VesselBand(.146f,.216f,.003f,burnished);
        VesselBand(.194f,.218f,.003f,burnished);
        VesselBand(.224f,.202f,.006f,verdigris);
        VesselBand(.238f,.217f,.003f,burnished);
        VesselBand(.253f,.225f,.004f,burnished);
        // Chased lotus petals sit on the lower curve of the bowl.
        for(int k=0;k<18;k++)
        {
            float phase=k*Tau/18;
            Surface(6,8,Finish.Brass,0xbc8844,(u,t)=>{
                float s=2*u-1,blade=Sin(PI*t);
                float a=phase+.151f*s*blade;
                float r=.149f+.069f*t+.013f*blade+.005f*(1-s*s)*blade;
                return Ring(a)*r+Y*(.092f+.052f*t);
            });
        }
        // Raised lugs, openwork handles and hanging rings.
        for(int s=-1;s<=1;s+=2)
        {
            P axis=X*s;
            Ellipse(axis*.216f+Y*.166f,.022f,.037f,.043f,bronze,Finish.Brass);
            P ear=axis*.297f+Y*.247f;
            Sweep(t=>Arc(axis*.218f+Y*.155f,axis*.261f+Y*.154f,axis*.254f+Y*.293f,ear+Y*.028f,t),
                (a,t)=>.015f+.005f*Cos(PI*t),9,18,Finish.Brass,bronze);
            Sweep(t=>ear+(Y*Cos(5.1f*t)+axis*Sin(5.1f*t))*(.029f-.012f*t),
                (a,t)=>.011f-.006f*t,8,16,Finish.Brass,burnished);
            Sweep(t=>Arc(axis*.215f+Y*.193f,axis*.246f+Y*.227f,axis*.236f+Y*.265f,axis*.276f+Y*.268f,t),
                (a,t)=>.005f,7,12,Finish.Brass,burnished);
            Sweep(t=>axis*.259f+Y*.174f+(Y*Cos(t*Tau)+Z*Sin(t*Tau))*.051f,
                (a,t)=>.006f,7,26,Finish.Brass,burnished);
        }
        Surface(52,12,Finish.Straw,0x93887b,(u,t)=>{
            float a=Tau*u;
            return Ring(a)*(.189f*t)+Y*(.228f-.014f*t*t+.0016f*Sin(7*a+16*t)*t);
        });
        for(int i=0;i<52;i++)
        {
            float r=Range(.013f,.165f);
            P p=Ring(i*2.4f)*r+Y*(.228f-.014f*Pow(r/.189f,2));
            Ellipse(p,.0027f,.0023f,Range(.002f,.006f),i%5==0?0x53453a:0xb0a79b,Finish.Straw,5);
        }
        for(int j=0;j<coals.Length;j++)
        {
            P end=coals[j],root=end*.46f;root.y=.212f;
            P d=(end-root).normalized;
            Line(root,end-d*.033f,.0073f,.0066f,0xb25333,Finish.Timber,10);
            Line(end-d*.034f,end-d*.009f,.0066f,.0068f,0x70372a,Finish.Timber,10);
            Line(end-d*.01f,end,.0069f,.0075f,0x342222,Finish.Thread,10);
            nod=j;
            Ellipse(end,.0077f,.0071f,.0077f,0xff6622,Finish.Ember);
            Line(end+d*.004f,end+d*(.021f+.006f*j),.0078f,.0064f,0xbcb5a6,Finish.Straw,9);
            Ellipse(end+d*(.021f+.006f*j),.0064f,.0028f,.0063f,0x898277,Finish.Straw,8);
        }
        nod=0;
        AltarLamp(-1);AltarLamp(1);
        return FinishMesh("연화문 놋쇠 향로");
    }
    public Mesh BuildCenserMist()
    {
        for(int s=-1;s<=1;s+=2)
        {
            P foot=new P(.733f*s,0,.095f);
            Surface(1,1,Finish.Skin,0xffffff,(u,t)=>foot+new P((u-.5f)*.958f,.001f,(t-.5f)*.542f));
            Surface(1,1,Finish.Eye,0xffffff,(u,t)=>foot+new P((u-.5f)*.002f,.31f+(t-.5f)*.002f,.014f));
        }
        // The shader expands these strips toward the viewer. No per-frame CPU mesh updates.
        Surface(1,1,Finish.Cloth,0xffffff,(u,t)=>new P((u-.5f)*.74f,.001f,(t-.5f)*.69f));
        for(int j=0;j<coals.Length;j++)
        {
            nod=j;
            P tip=coals[j];
            P ashTop=tip+(tip-new P(tip.x*.46f,.212f,tip.z*.46f)).normalized*(.019f+j*.006f);
            Surface(1,60,Finish.Hair,0xffffff,(u,t)=>ashTop+Y*(.715f*t)+X*(u-.5f)*.002f);
            Surface(1,1,Finish.Ember,0xffffff,(u,t)=>tip+X*(u-.5f)*.002f+Y*(t-.5f)*.002f);
        }
        return FinishMesh("향불과 연기");
    }
}

public sealed partial class FerryGame
{
    Mesh censerBody,censerMist;
    Material censerMetal,censerAir;
    static Vector3 CenserPosition(GYH.V shrine)=>World(shrine)+new Vector3(0,.938f,.325f);

    void AddCenser(Transform parent,GYH.V shrine)
    {
        if(!censerBody)
        {
            censerBody=new RiverFigure().BuildCenser();
            censerMist=new RiverFigure().BuildCenserMist();
            censerMetal=new Material(Resources.Load<Shader>("Censer"));
            censerAir=new Material(Resources.Load<Shader>("Incense"));
        }
        var pot=AttachCenser(parent,censerBody,censerMetal);
        pot.localPosition=CenserPosition(shrine);
        AttachCenser(pot,censerMist,censerAir);
    }
    static Transform AttachCenser(Transform parent,Mesh shape,Material ink)
    {
        var obj=new GameObject(shape.name);
        obj.layer=parent.gameObject.layer;
        obj.transform.SetParent(parent,false);
        obj.AddComponent<MeshFilter>().sharedMesh=shape;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=ink;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        return obj.transform;
    }
}
