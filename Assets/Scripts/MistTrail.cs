using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    Cavalier passingRider;
    readonly Transform[] memories=new Transform[3],returnShoes=new Transform[2];
    Material riderShade,peopleShade;
    int lastHoof=-1;
    float crossing;
    bool fogPath;
    void TraceMissing(bool lit,bool field)
    {
        bool home=MissingTalk && conversation==MissingStep.Report && verse<5;
        for(int j=0;j<2;j++)
        {
            if(home && !returnShoes[j])
            {
                var shoe=returnShoes[j]=Instantiate(strawShoe,valeRoot.transform);
                shoe.position=World(safeSpots[3])+new Vector3(.018f+j*.218f,.02f,.48f);
                shoe.rotation=Quaternion.Euler(0,j==0?-6:8,0);
                shoe.localScale=Vector3.one*.81f;
            }
            if(returnShoes[j])returnShoes[j].gameObject.SetActive(home);
        }
        fogPath=field && quests.MissingOpen && quests.Missing==MissingStep.Trail && !fight.Finished;
        if(!fogPath || !lit || fight.Pursuers>0)
        {
            if(passingRider!=null)passingRider.root.gameObject.SetActive(false);
            foreach(var m in memories)if(m)m.gameObject.SetActive(false);
            lastHoof=-1;
            return;
        }
        if(passingRider==null)
        {
            Shader shade=Resources.Load<Shader>("TrailShade");
            riderShade=new Material(shade);
            peopleShade=new Material(shade);
            riderShade.color=new Color(.023f,.035f,.075f,.94f);
            peopleShade.color=new Color(.13f,.58f,.68f,.53f);
            passingRider=BuildCavalier(valeRoot.transform);
            passingRider.root.localScale=Vector3.one*.75f;
            foreach(var r in passingRider.root.GetComponentsInChildren<MeshRenderer>(true))r.sharedMaterial=riderShade;
            for(int j=0;j<memories.Length;j++)
            {
                var m=memories[j]=j==0?ValeObject("실종된 주민의 잔상",new HollowArt(HollowArt.Piece.Memory)):
                    Instantiate(memories[0],valeRoot.transform);
                m.localScale=Vector3.one*(1-j*.067f);
                m.GetComponent<MeshRenderer>().sharedMaterial=peopleShade;
            }
        }
        int i=quests.Hooves;
        if(i!=lastHoof || crossing>fight.Time){lastHoof=i;crossing=fight.Time;}
        float t=fight.Time-crossing;
        Vector3 a=World(Hollow.Trail[i]),b=World(Hollow.Trail[i+1]);
        Vector3 dir=(b-a).normalized,side=Vector3.Cross(Vector3.up,dir);
        bool ride=(i==0 || i==2 || i==4) && t<2.06f;
        passingRider.root.gameObject.SetActive(ride);
        if(ride)
        {
            float visibility=Ease(0,.37f,t)*(1-Ease(1.29f,2.06f,t));
            riderShade.SetFloat("_Visibility",visibility);
            var heading=(side+dir*.27f).normalized;
            passingRider.Place(b+dir*.42f+heading*(t-.58f)*5.37f,heading,t*15,1);
            if(feedback)feedback.HoofEcho(i,t);
        }
        float fade=1-Ease(2.4f,3.95f,t);
        peopleShade.SetFloat("_Visibility",fade);
        for(int j=0;j<memories.Length;j++)
        {
            Transform m=memories[j];
            m.gameObject.SetActive(fade>0);
            if(fade<=0)continue;
            Vector3 at=Vector3.Lerp(a,b,.49f+j*.218f)+dir*(t*.83f)+side*(j==1?-.88f:.69f);
            at.y=.021f+.032f*Mathf.Sin(t*6+j);
            m.SetPositionAndRotation(at,Quaternion.LookRotation(dir)*Quaternion.Euler(8,0,3*Mathf.Sin(3*t+j)));
        }
    }
}

sealed partial class CombatFeedback
{
    int hoofBeat=-1;
    public void HoofEcho(int section,float seconds)
    {
        int beat=section*20+Mathf.FloorToInt(seconds*6);
        if(hoofBeat==beat)return;
        hoofBeat=beat;
        Play(Cue.Step,(beat%2==0?.74f:.41f)*Mathf.Clamp01(1.5f-seconds*.72f));
        if(beat%20==2)Play(Cue.Resonance,.36f);
    }
}
