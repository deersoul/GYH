using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    readonly Transform[] looseLeaves=new Transform[22];
    Transform sealedName;
    void BuildRegisterWind()
    {
        sealedName=MoonProp("소하의 이름 조각",WolhaArt.Piece.Leaflet);
        for(int i=0;i<looseLeaves.Length;i++)
            looseLeaves[i]=Instantiate(sealedName,wolhaRoot.transform);
    }
    void UpdateRegisterWind(float t)
    {
        bool live=fight.InkJudge && fight.Alive>0;
        sealedName.gameObject.SetActive(fight.NameVisible);
        if(fight.NameVisible)
        {
            sealedName.position=World(fight.NameSlip)+Vector3.up*(1+.096f*Mathf.Sin(3*t));
            sealedName.rotation=Quaternion.Euler(8,35*Mathf.Sin(t*2)+motor.Yaw*Mathf.Rad2Deg,12);
            sealedName.localScale=Vector3.one*1.45f;
        }
        bool cut=live && fight.BossFilm>0;
        float age=live?fight.FilmAge:0;
        float burst=cut && fight.TornRegister?Mathf.SmoothStep(0,1,(age-.66f)/1.14f):1;
        Vector3 center=live?World(fight.Mobs[0].Position):Vector3.zero;
        for(int i=0;i<looseLeaves.Length;i++)
        {
            Transform leaf=looseLeaves[i];
            bool visible=live && (cut || fight.TornRegister && i<7);
            if(leaf.gameObject.activeSelf!=visible)leaf.gameObject.SetActive(visible);
            if(!visible)continue;
            float a=i*2.39996f+(cut?age:fight.Time)*(fight.TornRegister?2.47f:.79f);
            float radius=cut?(.19f+burst*(1.78f+.28f*(i%4))):1.27f;
            float y=cut?1.95f+burst*(1.86f*Mathf.Sin(i*4.93f+age*1.31f)):.62f+.3f*Mathf.Sin(t*3+i);
            // Keep flying slips to the sides of the mask during both close shots.
            if(cut && Mathf.Cos(a)>.6f && Mathf.Abs(Mathf.Sin(a))<.41f)y+=1.67f*burst;
            leaf.position=center+new Vector3(Mathf.Sin(a)*radius,y,Mathf.Cos(a)*radius);
            leaf.localRotation=Quaternion.Euler(31*Mathf.Sin(a*2),a*Mathf.Rad2Deg,26+29*Mathf.Cos(i+a));
            leaf.localScale=Vector3.one*(cut?1.32f:.68f);
        }
    }
    void RegisterShot()
    {
        float u=Mathf.SmoothStep(0,1,fight.FilmAge/fight.BossCutLength);
        bool torn=fight.TornRegister;
        float angle=torn?.78f-1.45f*u:-.59f+.42f*u;
        float dist=torn?4.36f+2.62f*u:7.15f-2.26f*u;
        Vector3 center=brushJudge.position+Vector3.up*(torn?1.93f:1.82f);
        Vector3 side=new Vector3(Mathf.Cos(angle),0,-Mathf.Sin(angle));
        Vector3 direction=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
        cam.transform.position=center+direction*dist+Vector3.up*(torn?1.29f-2.4f*u:-.56f+.87f*u);
        cam.transform.LookAt(center+side*(torn?0:dist*.219f));
        cam.fieldOfView=torn?43:44;
    }
    static readonly float[][] registerBrush={
        new float[]{0,14,1,13,12,4,33,11,4,29,33,3,18,55,.4f},
        new float[]{44,1,1,49,7,4,48,47,3,46,73,.3f},
        new float[]{62,6,1,94,4,4,92,15,3,64,18,3,64,28,3,98,25,.6f},
        new float[]{79,26,3,80,40,3},
        new float[]{54,44,.3f,86,41,4,107,40,.2f},
        new float[]{63,54,1,77,52,4,97,51,4,94,68,2,92,76,.1f},
        new float[]{125,8,1,127,14,4,120,27,3,108,39,.3f},
        new float[]{124,20,2,132,28,4,140,34,.3f},
        new float[]{144,0,1,148,6,4,146,39,2},
        new float[]{147,19,2,158,16,.4f},
        new float[]{116,47,.5f,147,44,4,146,55,3,119,58,3,119,69,4,151,67,.2f},
        new float[]{166,12,1,184,9,4,197,8,4,195,22,3,191,31,.3f},
        new float[]{159,39,.2f,176,36,4,202,32,1},
        new float[]{179,37,4,178,57,3,175,72,.2f},
        new float[]{205,2,.5f,210,9,4,209,54,3,207,77,.2f}
    };
}
