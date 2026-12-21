using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    Transform wetTrail,littleSoha,littleLight,firstTray,secondTray;
    GuideHead witnessFace;
    Transform WitnessProp(string title,Shapes shape,Transform parent)
    {
        valeMeshes.Add(MakeMesh(title,shape,false));
        Transform prop=transform.Find(title);
        prop.SetParent(parent,false);
        return prop;
    }
    void SyncWitness()
    {
        bool wharf=RememberWharf,supper=RememberSupper;
        bool trail=(page==Page.Play || wharf) && village && !motor.Willow && !motor.Vale &&
            quests.WitnessOpen && quests.Witness==QuestStage.Accepted && fight.Reveals(FerryQuests.WetBoards);
        if(trail && !wetTrail)
        {
            wetTrail=WitnessProp("그날의 발자국",new WitnessRelic(true),transform);
            wetTrail.position=World(FerryQuests.WetBoards);
        }
        if(wetTrail)wetTrail.gameObject.SetActive(trail);
        if(littleSoha)littleSoha.gameObject.SetActive(wharf || supper);
        if(littleLight)littleLight.gameObject.SetActive(wharf || supper);
        if(firstTray)firstTray.gameObject.SetActive(supper);
        if(secondTray)secondTray.gameObject.SetActive(supper);
        if(!wharf && !supper)return;
        if(!littleSoha)
        {
            littleSoha=WitnessProp("열두 해 전의 소하",new ShrineProps(ShrineProps.Piece.Older),transform);
            witnessFace=hostHead.Child(littleSoha,false);
            for(int i=0;i<2;i++)
                WitnessProp("어린 소하의 꽃신 "+i,new ShrineProps(ShrineProps.Piece.Foot),littleSoha).localPosition=
                    new Vector3(i==0?-.078f:.078f,0,0);
            littleLight=WitnessProp("기억 속 등불",new WitnessRelic(false),transform);
        }
        float t=Time.time;
        if(wharf)
        {
            littleSoha.SetPositionAndRotation(World(FerryQuests.WetBoards)+new Vector3(.178f,0,.25f),Quaternion.Euler(0,155,0));
            littleLight.position=littleSoha.position+new Vector3(-.43f,0,-.11f);
        }
        else
        {
            if(!firstTray)
            {
                // Reuse the bowl and steam meshes, including when loading a mainland save.
                SetMeal(2);
                firstTray=Instantiate(floodProps[2].transform,transform);
                secondTray=Instantiate(firstTray,transform);
                foreach(var tray in new[]{firstTray,secondTray})
                {
                    tray.gameObject.SetActive(true);
                    tray.localScale=Vector3.one*.76f;
                    tray.GetChild(0).gameObject.SetActive(true);
                    tray.rotation=Quaternion.Euler(0,90,0);
                }
            }
            littleSoha.SetPositionAndRotation(World(FerryQuests.Inn)+new Vector3(1.16f,0,-.89f),Quaternion.Euler(0,72,0));
            firstTray.position=littleSoha.position+new Vector3(.52f,0,-.092f);
            float push=verse==SupperStart?0:verse==SupperStart+1?Mathf.SmoothStep(0,1,pageTime/1.25f):1;
            secondTray.position=firstTray.position+new Vector3(.09f,0,.79f+.32f*push);
            littleLight.position=firstTray.position+new Vector3(-.21f,0,-.71f);
        }
        float glance=supper?(verse==2?-27:verse==4?-46:5):0;
        bool talking=WitnessLines[verse].who=="어린 소하";
        witnessFace.PoseChild(t,talking,.74f,Quaternion.Euler((wharf?-8:5)+2*Mathf.Sin(2*t),glance+3*Mathf.Sin(1.6f*t),4));
    }
    void WitnessCamera()
    {
        Vector3 focus,offset;
        if(RememberWharf)
        {
            focus=littleSoha.position+new Vector3(-.11f,.854f,0);
            offset=new Vector3(.81f,.312f,-2.98f);
            if(verse==0){focus.y=.17f;offset=new Vector3(-.59f,2.45f,-1.416f);}
        }
        else if(RememberSupper)
        {
            focus=littleSoha.position+new Vector3(.24f,.603f,.338f);
            offset=new Vector3(3.84f,.94f,.31f);
        }
        else
        {
            focus=World(FerryQuests.Inn)+Vector3.up*1.254f;
            offset=new Vector3(2.51f,.261f,-1.73f);
        }
        cam.transform.position=focus+offset*(1-.064f*Mathf.SmoothStep(0,1,pageTime/3));
        cam.transform.LookAt(focus);cam.fieldOfView=RememberSupper?45:32;
    }
}
