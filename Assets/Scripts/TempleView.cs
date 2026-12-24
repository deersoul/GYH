using GYH;
using UnityEngine;
using TemplePart=GYH.TempleArt.Piece;

public sealed partial class FerryGame
{
    GameObject templeRoot;
    Transform mujin,openingSeal,stonePast;
    Material doorInk,twinInk,pilgrimInk;
    readonly Transform[] twins=new Transform[2];
    Material mujinInk,wandererInk;
    readonly Transform[] wanderers=new Transform[SpiritShore.Haunts.Length];
    Transform templeTrail,templeAltar,templeKeeper,templeHalo,templeStaff,farBoat;
    readonly Transform[] steles=new Transform[3],stoneLights=new Transform[3],doorLights=new Transform[3],leaves=new Transform[2];

    Transform TempleObject(string title,Shapes shape,Transform parent=null)
    {
        valeMeshes.Add(MakeMesh(title,shape,false));
        var node=transform.Find(title);
        node.SetParent(parent?parent:templeRoot.transform,false);
        return node;
    }
    void BuildTemple()
    {
        templeRoot=new GameObject("폐사찰");
        templeRoot.transform.SetParent(transform,false);
        templeGround=TempleObject("무너진 회랑과 석탑",new Ferry(temple:true));
        var door=TempleObject("저승문",new TempleArt(TemplePart.Arch));
        door.position=World(Ruins.Door);
        openingSeal=TempleObject("세 등화의 봉인",new TempleArt(TemplePart.Veil),door);
        doorInk=new Material(Resources.Load<Shader>("GateSeal"));
        openingSeal.GetComponent<MeshRenderer>().sharedMaterial=doorInk;
        openingSeal.gameObject.SetActive(false);
        for(int i=0;i<2;i++)
        {
            int sign=i==0?-1:1;
            leaves[i]=TempleObject("저승문 문짝 "+i,new TempleArt(TemplePart.Leaf,sign),door);
            leaves[i].localPosition=Vector3.right*(sign*2.4f);
        }
        for(int i=0;i<3;i++)
        {
            var stone=steles[i]=TempleObject(Ruins.Names[i],new TempleArt(TemplePart.Stone,i));
            stone.position=World(Ruins.Stones[i]);
            stone.localRotation=Quaternion.Euler(0,i==1?26:-26,0);
            if(i==1)
            {
                for(int j=0;j<2;j++)
                {
                    var shoe=TempleObject("파란 실로 기운 짚신 "+j,new HollowArt(HollowArt.Piece.Shoe,j==0?1:0),stone);
                    shoe.localScale=Vector3.one*.79f;
                    shoe.localPosition=new Vector3(.14f+j*.21f,.458f,.446f);
                    shoe.localRotation=Quaternion.Euler(0,8-13*j,0);
                }
            }
            stoneLights[i]=TempleObject("비석의 등화 "+i,new TempleArt(TemplePart.Light,i),stone);
            doorLights[i]=TempleObject("문 위의 등화 "+i,new StationArt(StationArt.Piece.Torch),door);
            doorLights[i].localPosition=new Vector3(i-1,4.49f,.89f);
            doorLights[i].localScale=Vector3.one*.74f;
        }
        templeAltar=TempleObject("문지기 제단",new TempleArt(TemplePart.Altar));
        templeAltar.position=World(Ruins.Altar);
        templeKeeper=new GameObject("문지기 망령").transform;
        templeKeeper.SetParent(templeRoot.transform,false);
        SpiritFigure(templeKeeper,Apparition.Monk,out monkInk).localScale=Vector3.one*1.58f;
        templeHalo=TempleObject("망령의 광배",new TempleArt(TemplePart.Halo),templeKeeper);
        templeHalo.localPosition=new Vector3(0,2.48f,-.44f);
        templeStaff=TempleObject("석장",new TempleArt(TemplePart.Staff),templeKeeper);
        templeStaff.localPosition=new Vector3(.83f,1.81f,.52f);
        farBoat=TempleObject("황천의 나룻배",new Ferry(skiff:true));
        farBoat.localRotation=Quaternion.Euler(0,14,0);
        mujin=new GameObject("뱃사공 무진").transform;
        mujin.SetParent(farBoat,false);
        mujin.localPosition=new Vector3(2.46f,.21f,.24f);
        var body=new RiverFigure().BuildMujin();
        valeMeshes.Add(body);
        mujin.gameObject.AddComponent<MeshFilter>().sharedMesh=body;
        mujinInk=new Material(Resources.Load<Shader>("Mujin"));
        mujin.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mujinInk;
        var lamp=TempleObject("무진의 등불",new TempleArt(TemplePart.BoatLamp),farBoat);
        lamp.localPosition=mujin.localPosition;
        lamp.localRotation=Quaternion.Euler(0,10,0);
        if(smokeTest)Debug.Log("GYH Mujin mesh vertices "+body.vertexCount);
    }
    float DoorProgress=>quests.Temple!=TempleStep.Complete?0:
        GateCinema?.062f*Ease(1.98f,2.42f,pageTime)+.938f*Ease(2.31f,5.18f,pageTime):1;
    void GateMemory()
    {
        bool show=TempleTalk && templeScene==TempleStep.Stones && verse==1;
        if(show && !stonePast)
        {
            stonePast=TempleObject("비석 앞에 남은 아버지의 기억",new StationArt(StationArt.Piece.Robe));
            var face=hostHead.Father(stonePast,true);
            face.Spirit(.845f);
            TempleObject("그날의 갓",new StationArt(StationArt.Piece.Hat),face.transform);
            face.PoseChild(0,false,.61f,Quaternion.Euler(9,0,-5));
            pilgrimInk=new Material(Resources.Load<Shader>("TrailShade"));
            pilgrimInk.color=new Color(.052f,.194f,.246f,.78f);
            foreach(var r in stonePast.GetComponentsInChildren<MeshRenderer>())r.sharedMaterial=pilgrimInk;
        }
        if(stonePast)stonePast.gameObject.SetActive(show);
        if(!show)return;
        var stone=steles[stoneIndex];
        stonePast.position=stone.position+stone.right*1.07f+stone.forward*.71f;
        stonePast.rotation=Quaternion.LookRotation(-stone.right+stone.forward*.22f);
        pilgrimInk.SetFloat("_Visibility",.16f+.75f*Ease(0,.93f,pageTime));
    }
    void SyncTemple()
    {
        if(!motor.Temple)
        {
            if(templeRoot && templeRoot.activeSelf)templeRoot.SetActive(false);
            if(!motor.Vale || motor.Garden || motor.WolhaVillage || motor.Road)return;
            if(!templeTrail && quests.TempleOpen)
            {
                templeTrail=ValeObject("폐사찰 길잡이",new StationArt(StationArt.Piece.Torch));
                templeTrail.position=World(Ruins.Trail)+Vector3.up*1.32f;
            }
            if(templeTrail)templeTrail.gameObject.SetActive(quests.TempleOpen && quests.Temple!=TempleStep.Offer && fight.LanternLit);
            return;
        }
        if(!templeRoot)BuildTemple();
        if(!templeRoot.activeSelf)templeRoot.SetActive(true);
        bool river=OnRiver || motor.Beyond;
        if(templeGround.gameObject.activeSelf==river)templeGround.gameObject.SetActive(!river);
        if(namesRoot)namesRoot.SetActive(motor.Beyond && !OnRiver && !motor.TribunalHall);
        if(tribunalRoot)tribunalRoot.SetActive(motor.TribunalHall);
        if(motor.TribunalHall)
        {
            if(nightBank)nightBank.gameObject.SetActive(false);
            SyncTribunal();return;
        }
        if(river)
        {
            SyncNightView();
            SyncWanderers(Time.time);
            if(motor.Beyond && !OnRiver)SyncNames();
            return;
        }
        if(nightBank && nightBank.gameObject.activeSelf)nightBank.gameObject.SetActive(false);
        float t=Time.time;
        ShowFareFlowers(t);
        GateMemory();
        bool seal=GateCinema && pageTime<5.56f;
        openingSeal.gameObject.SetActive(seal);
        if(seal)doorInk.SetVector("_Rite",new Vector4(pageTime,DoorProgress,0,0));
        for(int i=0;i<3;i++)
        {
            bool lit=(quests.LitStones&(1<<i))!=0;
            steles[i].gameObject.SetActive(fight.LanternLit);
            stoneLights[i].gameObject.SetActive(lit);
            doorLights[i].gameObject.SetActive(lit);
        }
        for(int i=0;i<2;i++)leaves[i].localRotation=Quaternion.Euler(0,(i==0?98:-98)*DoorProgress,0);
        float dock=quests.FareOpen?1:0;
        if(TempleTalk && templeScene==TempleStep.Complete)dock=verse==0?0:Mathf.SmoothStep(0,1,pageTime/3);
        farBoat.position=new Vector3(-2.39f*dock+.08f*Mathf.Sin(t*.3f),.21f+.055f*Mathf.Sin(t*1.14f),-290+3.84f*dock);
        farBoat.localRotation=Quaternion.Euler(0,14-24*dock,0);
        mujin.localRotation=Quaternion.Euler(0,-19+29*dock,1.4f*Mathf.Sin(t));
        mujinInk.SetFloat("_Speaking",(FareTalk && FareLines[verse].who!=HeroName ||
            NightOffer && (PaidTrip || nightIntro[verse].who!=HeroName))?Mathf.Clamp01((3.1f-pageTime)*3):0);
        SyncWanderers(t);
        bool challenge=quests.Temple==TempleStep.Challenge;
        templeAltar.gameObject.SetActive(challenge && !fight.Gatekeeper);
        templeKeeper.gameObject.SetActive(challenge);
        for(int i=0;i<2;i++)
        {
            bool shade=challenge && fight.BrokenVow && !fight.Finished;
            if(shade && !twins[i])
            {
                if(i==0)
                {
                    twins[i]=SpiritFigure(templeRoot.transform,Apparition.Monk,out twinInk);
                    twinInk.SetFloat("_Vow",1);twinInk.SetFloat("_Twin",1);
                }
                else twins[i]=Instantiate(twins[0],templeRoot.transform);
            }
            if(twins[i])twins[i].gameObject.SetActive(shade);
        }
        if(!challenge)return;
        var boss=fight.Gatekeeper?fight.Mobs[0]:null;
        Vector3 ground=World(boss==null?Ruins.Court:boss.Position);
        float chant=fight.SoulBell>0?1:0,wind=boss!=null && boss.Warning>0?1-boss.Warning/fight.StaffTime:0;
        float swing=boss!=null && boss.Splash>0?boss.Splash/.34f:0;
        FaceVale(templeKeeper,ground+Vector3.up*(.13f+.08f*Mathf.Sin(t*2.7f)+.39f*chant),World(motor.Position),1);
        float age=fight.FilmAge;
        bool cut=fight.BossFilm>0;
        float release=fight.BrokenVow?(cut?Ease(.83f,1.46f,age):1):0;
        if(cut && !fight.BrokenVow)templeKeeper.position+=Vector3.up*(.96f*(1-Ease(.08f,1.7f,age)));
        if(cut && fight.BrokenVow)chant=1-release;
        monkInk.SetFloat("_Vow",release);
        templeHalo.localScale=Vector3.one*(1+.39f*release+.17f*chant);
        templeHalo.localRotation=Quaternion.Euler(0,0,t*(chant>0?97:14)+release*201);
        if(fight.BrokenVow)
        {
            Vector3 axis=templeKeeper.right;
            float strength=cut?release:fight.SpiritStrike && (wind>0 || swing>0)?1:.66f;
            for(int i=0;i<2;i++)
            {
                var ghost=twins[i];
                float side=i==0?-1:1;
                Vector3 at=ground+axis*(side*2.46f*release)-templeKeeper.forward*.94f;
                if(!cut && fight.SpiritStrike && (wind>0 || swing>0))
                    at=Vector3.Lerp(at,World(fight.TwinMark((int)side)),swing>0?Ease(0,.7f,swing):Ease(0,.84f,wind));
                FaceVale(ghost,at+Vector3.up*(.47f+.16f*Mathf.Sin(3*t+i)),World(motor.Position),1.23f*strength);
            }
            RitualPose(twinInk,wind,swing,0,chant);
        }
        templeStaff.localRotation=Quaternion.Euler(-wind*47+98*swing,-17+126*swing,-13-29*chant);
        RitualPose(monkInk,wind,swing,boss==null?0:boss.Flash,chant);
        templeKeeper.Rotate(9*swing-7*wind,0,0);
    }
    readonly Renderer[] spiritRenderers=new Renderer[SpiritShore.Haunts.Length];
    readonly float[] pursuit=new float[SpiritShore.Haunts.Length];
    MaterialPropertyBlock hauntPose;
    static readonly int HauntId=Shader.PropertyToID("_Haunt");

    void SyncWanderers(float t)
    {
        if(fight.FareHunt && !wanderers[0])
        {
            var body=new RiverFigure().BuildWanderer();
            valeMeshes.Add(body);
            hauntPose=new MaterialPropertyBlock();
            wandererInk=new Material(Resources.Load<Shader>("Wanderer"));
            wanderers[0]=new GameObject("떠도는 망자").transform;
            wanderers[0].SetParent(templeRoot.transform,false);
            wanderers[0].gameObject.AddComponent<MeshFilter>().sharedMesh=body;
            wanderers[0].gameObject.AddComponent<MeshRenderer>().sharedMaterial=wandererInk;
            for(int i=0;i<wanderers.Length;i++)
            {
                if(i>0)wanderers[i]=Instantiate(wanderers[0],templeRoot.transform);
                spiritRenderers[i]=wanderers[i].GetComponent<Renderer>();
                pursuit[i]=0;
            }
        }
        if(!wanderers[0])return;
        for(int i=0;i<wanderers.Length;i++)
        {
            var node=wanderers[i];
            bool visible=fight.FareHunt && i<fight.Mobs.Length && fight.Mobs[i].Hp>0;
            if(visible!=node.gameObject.activeSelf)node.gameObject.SetActive(visible);
            if(!visible)continue;
            var mob=fight.Mobs[i];
            float sway=Mathf.Sin(t*1.43f+i*2.7f);
            float strike=mob.Splash/.23f,wind=mob.Warning>0?1-mob.Warning/Encounter.Drowned.Windup:0;
            bool idle=mob.Temperament==Encounter.Temper.Watch;
            Vector3 p=World(mob.Position)+Vector3.up*(.19f+sway*.044f);
            if(fight.OnWake)p.y-=1.93f*(1-Ease(.04f+i*.15f,.75f+i*.24f,raidAge));
            if(idle)p+=new Vector3(.21f*Mathf.Sin(t+i),0,.27f*Mathf.Cos(t*.68f+i));
            FaceVale(node,p,mob.Temperament==Encounter.Temper.Return?World(SpiritShore.Haunts[i]):World(motor.Position),1.09f+i*.016f);
            pursuit[i]=Mathf.MoveTowards(pursuit[i],mob.Temperament==Encounter.Temper.Chase?1:0,Time.deltaTime*3.8f);
            hauntPose.SetVector(HauntId,new Vector4(i,pursuit[i],wind,strike));
            spiritRenderers[i].SetPropertyBlock(hauntPose);
            node.Rotate(-36*mob.Flash,0,sway*1.9f);
        }
    }
    void MujinCamera()
    {
        if(FareFlowers)
        {
            cam.transform.position=new Vector3(0,2.02f,-286.91f);
            cam.transform.LookAt(new Vector3(0,-.94f,-289.76f-(quests.Fare==QuestStage.Complete?Ease(0,4,pageTime)*.44f:0)));
            cam.fieldOfView=48;return;
        }
        var focus=mujin.position+new Vector3(.056f,1.33f,.12f);
        cam.transform.position=focus+new Vector3(-.71f,.096f,1.85f);
        cam.transform.LookAt(focus);cam.fieldOfView=36;
    }
    void TempleCamera()
    {
        Vector3 focus=World(MistVale.Elder)+Vector3.up*1.34f;
        Vector3 offset=new Vector3(-.42f,.17f,2.13f);
        float fov=35;
        if(templeScene==TempleStep.Stones)
        {
            var stone=steles[stoneIndex];
            focus=stone.position+Vector3.up*(verse==1?.91f:stoneIndex==1?.54f:.98f)+stone.right*(verse==1?.58f:0);
            offset=stone.forward*3.58f+stone.right*.62f+Vector3.up*.48f;
            fov=46;
            if(verse==0 && stoneIndex==1)
            {
                focus=stone.position+stone.right*.247f+stone.forward*.45f+Vector3.up*.39f;
                offset=stone.forward*.78f+Vector3.up*.96f+stone.right*.36f;
                fov=34;
            }
        }
        else if(templeScene==TempleStep.Challenge)
        {
            focus=World(Ruins.Court)+Vector3.up*1.79f;
            offset=new Vector3(-1f,.27f,4.76f);fov=40;
        }
        else if(templeScene==TempleStep.Complete)
        {
            Vector3 gate=World(Ruins.Door);
            if(GateCinema){OpeningShot(gate);return;}
            if(verse==0)
            {
                focus=gate+Vector3.up*1.76f;
                offset=new Vector3(.08f,.68f,4.41f);fov=47;
            }
            else
            {
                focus=gate+new Vector3(0,.35f,-13);
                offset=new Vector3(-.37f,2.46f,11.25f);fov=38;
            }
        }
        cam.transform.position=focus+offset;cam.transform.LookAt(focus);cam.fieldOfView=fov;
    }
}
