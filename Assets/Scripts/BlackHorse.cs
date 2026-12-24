using UnityEngine;
using GYH;
using Part=GYH.StationArt.Piece;

public sealed partial class FerryGame
{
    sealed class Cavalier
    {
        public readonly Transform root,helmet,blade,bow,neck;
        readonly Transform[] leg=new Transform[4],shin=new Transform[4];
        public Cavalier(Transform mount)
        {
            root=mount;
            helmet=root.GetChild(0);blade=helmet.GetChild(0);bow=helmet.GetChild(1);
            neck=root.GetChild(1);
            for(int i=0;i<4;i++){leg[i]=root.GetChild(2+i);shin[i]=leg[i].GetChild(0);}
        }
        public void Place(Vector3 pos,Vector3 heading,float phase,float speed,bool armed=true)
        {
            float cycle=Mathf.Sin(phase);
            pos.y+=.012f+.079f*speed*(.5f+.5f*cycle);
            root.SetPositionAndRotation(pos,Quaternion.LookRotation(heading.sqrMagnitude>.001f?heading:Vector3.forward));
            neck.localRotation=Quaternion.Euler(3+speed*7*cycle,2*Mathf.Sin(phase*.5f),0);
            helmet.localPosition=Vector3.up*(.048f*cycle*speed);
            helmet.gameObject.SetActive(armed);
            for(int j=0;j<4;j++)
            {
                bool front=j<2;
                float a=phase+(j%2)*1.02f+(front?0:3.67f);
                float reach=Mathf.Sin(a)*(front?31:26)*speed;
                float flex=Mathf.Max(0,Mathf.Cos(a))*speed;
                leg[j].localRotation=Quaternion.Euler(reach+(front?-18:11)*flex,0,0);
                shin[j].localRotation=Quaternion.Euler(-.45f*reach+flex*(front?61:-48),0,0);
            }
        }
    }
    Cavalier BuildCavalier(Transform parent)
    {
        var mount=RoadObject("검은 군마",new StationArt(Part.Mount),parent);
        var rider=RoadObject("철갑 기수",new StationArt(Part.Rider),mount);
        var pole=RoadObject("기마 대월도",new StationArt(Part.Blade),rider);
        pole.localPosition=new Vector3(.545f,2.30f,.441f);
        pole.localRotation=Quaternion.Euler(16,26,-14);
        var bow=RoadObject("각궁",new StationArt(Part.Bow),rider);
        bow.localPosition=new Vector3(-.545f,2.30f,.441f);
        bow.gameObject.SetActive(false);
        RoadObject("흑마의 머리와 고삐",new StationArt(Part.Mane),mount).localPosition=new Vector3(0,2.31f,1.14f);
        for(int i=0;i<4;i++)
        {
            Transform thigh=RoadObject("군마의 다리 "+i,new StationArt(Part.Thigh),mount);
            thigh.localPosition=new Vector3(i%2==0?-.293f:.293f,1.145f,i<2?.74f:-.74f);
            RoadObject("편자 "+i,new StationArt(Part.Shin),thigh).localPosition=new Vector3(0,-.58f,-.09f);
        }
        return new Cavalier(mount);
    }
    static float Ease(float start,float end,float time)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,time));
    void PoseGeneral(Vector3 hero)
    {
        bool cut=fight.General && fight.BossFilm>0;
        bool down=fight.Dismounted;
        float t=fight.General?fight.RideTime:Time.time;
        float age=fight.FilmAge;
        bool live=quests.Station==StationStep.Duel && !fight.Veiled && !fight.Finished;
        bool jumping=cut && down;
        horse.root.gameObject.SetActive(live && (!down || jumping && age<2.42f));
        commander.gameObject.SetActive(live && down && (!jumping || age>=.39f));
        for(int i=0;i<3;i++)
        {
            bool on=live && fight.Columns && fight.Gallop>0;
            if(on && column[i]==null)
            {
                column[i]=new Cavalier(Instantiate(horse.root,roadRoot.transform));
                column[i].root.localScale=Vector3.one*.86f;
                column[i].bow.gameObject.SetActive(false);
                column[i].blade.gameObject.SetActive(true);
                column[i].blade.localRotation=Quaternion.Euler(52,19,-13);
            }
            if(column[i]==null)continue;
            column[i].root.gameObject.SetActive(on);
            if(on)column[i].Place(World(fight.Lane(i-1))+Vector3.forward*(20*fight.ColumnTime),
                Vector3.forward,t*16+i*1.42f,1);
        }
        if(!live)return;
        var m=fight.Mobs[0];
        var pos=World(fight.General?m.Position:Yucheon.Ring-new V(0,0,10.8f));
        var dir=hero-pos;
        dir.y=0;
        if(dir.sqrMagnitude<.001f)dir=Vector3.forward;
        float draw=m.Warning>0?1-m.Warning/fight.RoadDelay:0;
        float swing=m.Splash>0 && !fight.Charging && !fight.Volley?Mathf.Sin(m.Splash/.35f*Mathf.PI):0;
        bool dash=fight.Charging && fight.Gallop>0;
        float phase=t*(dash?16:9.5f);
        if(!down)
        {
            bool rushing=fight.Charging && (dash || m.Warning>0);
            if(rushing)dir=World(fight.DashTo-fight.DashFrom);
            if(cut)
            {
                pos-=Vector3.forward*6.8f*(1-Ease(0,1.87f,age));
                dir=Vector3.forward;
            }
            float gait=cut?1-Ease(1.17f,1.97f,age):dash?1:!fight.General?.035f:rushing?.22f:m.Warning<=0 && m.Ready<=0?.63f:.05f;
            horse.Place(pos,dir,phase,gait);
            bool archery=fight.Volley && (m.Warning>0 || m.Splash>0);
            horse.bow.gameObject.SetActive(archery);horse.blade.gameObject.SetActive(!archery);
            horse.blade.localRotation=Quaternion.Euler(rushing?60:15+draw*64+72*swing,28+draw*52-122*swing,-13);
            return;
        }
        float arc=0;
        if(jumping)
        {
            var takeoff=World(fight.LandingStart);
            var along=Vector3.Cross(World(fight.JumpAxis),Vector3.up);
            float leap=Ease(.39f,1.33f,age);
            arc=Mathf.Sin(leap*Mathf.PI);
            float flee=Ease(.63f,2.62f,age);
            horse.Place(takeoff+along*10*flee,along,phase,.13f+.87f*Ease(.4f,.9f,age),age<.39f);
            pos=Vector3.Lerp(takeoff,pos,leap)+Vector3.up*((1-leap)*.84f+arc*.62f-.14f*Mathf.Sin(Ease(1.31f,1.72f,age)*Mathf.PI));
            dir=Vector3.Slerp(along,dir.normalized,leap);
            dir.y=0;
        }
        bool walk=!cut && !fight.Charging && m.Warning<=0 && m.Ready<=0 && fight.Darkness<=0;
        float step=walk?Mathf.Sin(phase):0;
        commander.SetPositionAndRotation(pos+Vector3.up*(.996f+.034f*Mathf.Abs(step)),
            Quaternion.LookRotation(dir.sqrMagnitude<.001f?Vector3.forward:dir)*Quaternion.Euler(9*arc+9*swing-6*draw,26*draw-40*swing,0));
        for(int i=0;i<2;i++)
        {
            float side=i==0?-1:1;
            boots[i].localRotation=Quaternion.Euler(side*step*26-arc*31,0,-side*(7+arc*14));
        }
        groundBlade.localRotation=Quaternion.Euler(fight.Columns?-18:23+58*draw+71*swing,34+draw*49-136*swing,-17-arc*31);
    }
    void GeneralShot()
    {
        float age=fight.FilmAge;
        float u=Ease(0,fight.BossCutLength,age);
        Vector3 at=World(fight.Mobs[0].Position);
        cam.nearClipPlane=.08f;
        cam.fieldOfView=40;
        if(!fight.Dismounted)
        {
            at+=Vector3.up*2.21f-Vector3.forward*6.8f*(1-Ease(0,1.87f,age));
            cam.transform.position=at+new Vector3(4.7f-1.52f*u,-.76f+.32f*u,7.72f-.82f*u);
            cam.transform.LookAt(at+Vector3.right*1.62f);
        }
        else
        {
            Vector3 axis=World(fight.JumpAxis),side=Vector3.Cross(axis,Vector3.up);
            at=Vector3.Lerp(World(fight.LandingStart),at,Ease(.16f,1.54f,age))+Vector3.up*(2.27f-.81f*u+.28f*Mathf.Sin(Ease(.36f,1.4f,age)*Mathf.PI));
            var front=World(motor.Position-fight.Mobs[0].Position);
            if(front.sqrMagnitude<.001f)front=Vector3.forward;
            // Cut on impact to the hero's side of the landing.
            Vector3 dolly=age<1.32f?axis*(7.38f-u)+side*(3.89f-u*2):
                Quaternion.AngleAxis(-28+15*u,Vector3.up)*front.normalized*(6.4f-1.42f*u);
            cam.transform.position=at+dolly+Vector3.up*(.33f-.95f*u);
            cam.transform.LookAt(at);
        }
    }
}
