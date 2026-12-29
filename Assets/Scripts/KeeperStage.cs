using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    AudioSource tideSong,tideDrums;
    Encounter musicDuel;
    AudioSource TideTrack()
    {
        var source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        source.loop=true;
        source.volume=0;
        return source;
    }
    void MixBoss(ref float field,float dt)
    {
        bool battle=!fight.Finished && (fight.DreamLord && fight.Alive>0 || fight.InkJudge && fight.Alive>0 || fight.Sentencer && fight.Alive>0 || fight.Oblivion && fight.Pursuers>0 || fight.Gatekeeper || fight.General || fight.Trial || fight.Surge || fight.EchoFight || ((fight.KeeperDuel || fight.Tiger) && fight.Spirit>0));
        if(battle && !tideSong)
        {
            tideSong=TideTrack();
            tideDrums=TideTrack();
        }
        if(!tideSong)return;
        if(battle && musicDuel!=fight)
        {
            musicDuel=fight;
            tideSong.Stop();tideDrums.Stop();
            tideSong.volume=tideDrums.volume=0;
            tideSong.clip=Resources.Load<AudioClip>(fight.DreamLord?"PlumNightmare":fight.InkJudge?"InkRequiem":fight.Sentencer?"UnbrokenSentence":fight.Oblivion?"LostFaces":fight.Gatekeeper?"GateVow":fight.General?"TigerEcho":fight.Trial?"WardenInk":fight.Surge?"RiverGrief":fight.EchoFight?"EchoDoor":fight.Tiger?"TigerEcho":"KeeperTide");
            tideDrums.clip=fight.DreamLord || fight.InkJudge || fight.Sentencer?tideSong.clip:Resources.Load<AudioClip>(fight.Oblivion?"BrokenFaces":fight.Gatekeeper?"GateWrath":fight.General?"TigerFury":fight.Trial?"WardenNight":fight.Surge?"RiverStorm":fight.EchoFight?"EchoNight":fight.Tiger?"TigerFury":"KeeperDrums");
            double downbeat=AudioSettings.dspTime+.075;
            tideSong.PlayScheduled(downbeat);
            if(!fight.DreamLord && !fight.InkJudge && !fight.Sentencer && !fight.Gatekeeper && !fight.Oblivion)tideDrums.PlayScheduled(downbeat);
        }
        tideSong.mute=tideDrums.mute=score.mute;
        if(battle)field=0;
        if(battle && fight.DreamLord)
        {
            bool swell=fight.Nightmare && (fight.BossFilm<=0 || fight.FilmAge>.73f);
            if(swell && !tideDrums.isPlaying && tideDrums.clip)
            {
                tideDrums.time=25.12f;
                tideDrums.Play();
            }
            float gain=fight.Veiled?.29f:.56f;
            // Let the held note decay before the opening drumbeat returns.
            tideSong.volume=Mathf.MoveTowards(tideSong.volume,fight.Nightmare?0:gain*Mathf.Clamp01(56-tideSong.time),dt*.82f);
            tideDrums.volume=Mathf.MoveTowards(tideDrums.volume,swell?gain*Mathf.Clamp01(56-tideDrums.time):0,dt*1.12f);
            return;
        }
        if(battle && fight.InkJudge)
        {
            bool turn=fight.TornRegister && (fight.BossFilm<=0 || fight.FilmAge>=.75f);
            if(turn && !tideDrums.isPlaying && tideDrums.clip)
            {
                // Start at the final drum phrase, which loops into the opening theme.
                tideDrums.time=43.92f;
                tideDrums.Play();
            }
            float level=fight.Veiled?.31f:.56f;
            tideSong.volume=Mathf.MoveTowards(tideSong.volume,fight.TornRegister?0:level,dt*.91f);
            tideDrums.volume=Mathf.MoveTowards(tideDrums.volume,turn?level:0,dt*1.54f);
            return;
        }
        if(battle && fight.Sentencer)
        {
            bool climax=fight.Wrath && (fight.BossFilm<=0 || fight.FilmAge>=1.02f);
            if(climax && !tideDrums.isPlaying)
            {
                tideDrums.time=36.92f;
                tideDrums.Play();
            }
            tideSong.volume=Mathf.MoveTowards(tideSong.volume,fight.Wrath?0:.54f,dt*.87f);
            tideDrums.volume=Mathf.MoveTowards(tideDrums.volume,climax?(fight.Forgery?.37f:.48f):0,dt*1.28f);
            return;
        }
        if(battle && fight.Oblivion)
        {
            bool cracked=fight.Unmasked && (fight.BossFilm<=0 || fight.FilmAge>=1.07f);
            if(cracked && !tideDrums.isPlaying)tideDrums.Play();
            float gain=fight.Shrouded && fight.BossFilm<=0?.23f:.48f;
            tideSong.volume=Mathf.MoveTowards(tideSong.volume,fight.Unmasked?0:gain,dt*.94f);
            tideDrums.volume=Mathf.MoveTowards(tideDrums.volume,cracked?gain:0,dt*.83f);
            return;
        }
        if(battle && fight.Gatekeeper)
        {
            // Leave room for the bell before bringing in the second part of the recording.
            bool enter=fight.BrokenVow && (fight.BossFilm<=0 || fight.FilmAge>1.19f);
            if(enter && !tideDrums.isPlaying)tideDrums.Play();
            float gain=fight.SoulBell>0?.19f:.55f;
            tideSong.volume=Mathf.MoveTowards(tideSong.volume,fight.BrokenVow?0:gain,dt*.87f);
            tideDrums.volume=Mathf.MoveTowards(tideDrums.volume,enter?gain:0,dt*.84f);
            return;
        }
        tideSong.volume=Mathf.MoveTowards(tideSong.volume,battle?.48f:0,dt*.68f);
        tideDrums.volume=Mathf.MoveTowards(tideDrums.volume,battle && (fight.HighTide || fight.Enraged || fight.Storm || fight.LastInk || fight.Dismounted || fight.ShrineDark)?.52f:0,dt*.56f);
        if(!battle && musicDuel!=null && tideSong.volume==0 && tideDrums.volume==0)
        {
            musicDuel=null;
            tideSong.Stop();tideDrums.Stop();
        }
    }

    void KeeperShot()
    {
        bool flood=fight.HighTide;
        float u=fight.FilmAge/fight.BossCutLength;
        var target=World(fight.Ghost)+Vector3.up*(flood?1.54f:1.66f);
        Vector3 z=keeper.transform.forward,x=keeper.transform.right;
        float sweep=flood?-.57f+.35f*u:.43f-.38f*u;
        var ray=z*Mathf.Cos(sweep)+x*Mathf.Sin(sweep);
        float distance=flood?Mathf.SmoothStep(4.35f,6.15f,u):Mathf.SmoothStep(5.55f,3.76f,u);
        cam.nearClipPlane=.06f;
        cam.fieldOfView=39;
        cam.transform.position=target+distance*ray+Vector3.up*(flood?.16f+.91f*u:.21f-.34f*u);
        cam.transform.LookAt(target+(flood?Vector3.zero:Vector3.Cross(Vector3.up,ray)*.81f));
    }

    // Hand-drawn pressure paths for 나 / 루 / 지. Coordinates are in the title's local plane.
    static readonly float[][] keeperInk={
        new float[]{2,20,.4f,10,25,5,7,49,3,9,56,5,24,53,3,48,43,.1f},
        new float[]{38,1,.4f,48,7,5,46,33,3,45,65,4,41,79,.1f},
        new float[]{44,32,2,58,28,4,68,31,.2f},
        new float[]{84,10,.2f,94,12,4,124,7,3,127,10,4,118,23,1},
        new float[]{86,24,.3f,96,25,3,119,22,3,126,24,.4f},
        new float[]{90,24,1,94,29,4,91,39,4,99,40,3,124,36,3,132,38,.4f},
        new float[]{73,53,.3f,82,56,4,104,53,2,131,50,4,143,53,.2f},
        new float[]{107,53,3,111,57,4,108,72,2,104,81,.1f},
        new float[]{155,18,.4f,163,21,4,188,14,3,194,17,4,181,37,3,165,53,2,147,63,.1f},
        new float[]{177,38,1,184,41,3,196,51,5,199,58,.3f},
        new float[]{204,0,.2f,213,5,5,211,44,3,209,69,3,205,79,.1f}
    };
    void BossTitle(StoryCanvas s)
    {
        float t=fight.FilmAge,fade=Mathf.Clamp01(fight.BossFilm/.38f);
        bool flood=fight.HighTide || fight.Enraged || fight.Storm;
        float inOut=fade*Mathf.Clamp01(t*5);
        Color dark=new Color(.007f,.025f,.052f,.88f*inOut);
        s.Box(new Rect(-2000,-1000,5300,1060),dark);
        s.Box(new Rect(-2000,660,5300,1100),dark);
        if(fight.DreamLord && fight.Nightmare)
        {
            float a=inOut*Ease(.52f,1.12f,t);
            s.Box(new Rect(-1900,60,5200,600),new Color(.53f,.13f,.44f,.36f*Mathf.Clamp01(1-Mathf.Abs(t-1)*2.5f)));
            s.Image(Texture2D.whiteTexture,new Rect(-1600,398,4480,262),new Color(.06f,.01f,.08f,0),new Color(.033f,.006f,.04f,a));
            s.Text(640,538,38,"깨어나지 못하는 꿈",new Color(1,.77f,.79f,a),true,true);
            s.Text(640,604,24,"여기 남으면, 매일 밤 엄마를 볼 수 있을 텐데.",new Color(1,.94f,.84f,a),true,true);
            return;
        }
        if(fight.InkJudge && fight.TornRegister)
        {
            float flash=Mathf.Clamp01(1-Mathf.Abs(t-1.06f)*3.3f);
            s.Box(new Rect(-1700,60,4600,600),new Color(.86f,.135f,.071f,flash*.32f));
            float a=inOut*Ease(.64f,1.21f,t);
            s.Image(Texture2D.whiteTexture,new Rect(-1600,420,4480,240),new Color(.045f,.012f,.03f,0),new Color(.043f,.009f,.021f,a));
            s.Text(640,543,37,"찢어진 호적",new Color(1,.71f,.42f,a),true,true);
            s.Text(640,607,24,"이번엔 네가 배운 술법까지 지워 주마.",new Color(1,.91f,.82f,a),true,true);
            return;
        }
        if(fight.Sentencer && fight.Wrath)
        {
            float burst=Mathf.Clamp01(1-Mathf.Abs(t-1.04f)*4);
            s.Box(new Rect(-1700,-900,4600,2520),new Color(1,.43f,.16f,.42f*burst));
            s.Image(Texture2D.whiteTexture,new Rect(-1600,437,4480,108),new Color(.032f,.009f,.021f,0),new Color(.032f,.009f,.021f,.91f*inOut));
            s.Box(new Rect(-1600,545,4480,115),new Color(.032f,.009f,.021f,.91f*inOut));
            s.Text(640,568,32,"거 짓   판 결",new Color(1,.76f,.44f,inOut),true,true);
            s.Text(640,613,23,"등불을 밝혀도 내 관인이 남는 건 한 장뿐이다.",new Color(1,.91f,.8f,inOut),true,true);
            return;
        }
        if(fight.Oblivion && fight.Unmasked)
        {
            float flare=Mathf.Clamp01(1-Mathf.Abs(t-1.04f)*5);
            s.Box(new Rect(-1500,60,4300,600),new Color(.85f,.91f,1,.42f*flare));
            float opacity=Ease(1.21f,1.53f,t)*fade;
            s.Round(new Rect(355,542,570,65),13,new Color(.053f,.018f,.035f,.87f*opacity));
            s.Text(640,575,26,"네 이름도 내가 가져갔지.",new Color(1,.75f,.54f,opacity),true,true);
            return;
        }
        if(fight.Gatekeeper && fight.BrokenVow)
        {
            float pulse=Mathf.Clamp01(1-Mathf.Abs(t-1.1f)*4.8f);
            s.Box(new Rect(-1600,60,4500,600),new Color(1,.55f,.24f,.21f*pulse));
            float a=Ease(1.08f,1.52f,t)*fade;
            s.Round(new Rect(426,539,428,64),11,new Color(.078f,.018f,.03f,.78f*a));
            s.Text(640,571,26,"봉인이 풀린다. 물러서라!",new Color(1,.82f,.61f,a),true,true);
            return;
        }
        if(fight.Dismounted)
        {
            float flash=Mathf.Clamp01(1-Mathf.Abs(t-1.32f)*5);
            s.Box(new Rect(-2000,60,5300,600),new Color(1,.67f,.24f,.16f*flash));
            float alpha=Ease(1.26f,1.56f,t)*fade;
            s.Round(new Rect(412,547,456,62),13,new Color(.014f,.026f,.05f,.78f*alpha));
            s.Text(640,578,27,"이젠 내가 직접 상대해 주마.",new Color(1,.84f,.56f,alpha),true,true);
            return;
        }
        if(fight.ShrineDark || fight.LastInk)
        {
            float a=Mathf.Clamp01((t-.56f)*3)*inOut;
            s.Box(new Rect(-2000,0,5300,720),new Color(.004f,.008f,.034f,.62f*Mathf.Clamp01(1-Mathf.Abs(t-.86f)*3.8f)));
            s.Text(640,554,32,fight.LastInk?"최후의 선고":"꺼져 가는 등불",new Color(.79f,.81f,1,a),true,true);
            s.Box(new Rect(536,590,208,1),new Color(.51f,.72f,.92f,a));
            return;
        }
        if(flood)
        {
            s.Box(new Rect(-2000,0,5300,720),(fight.Tiger?new Color(1,.19f,.07f,.42f):new Color(.26f,.81f,1,.46f))*new Color(1,1,1,Mathf.Clamp01(1-t*3.5f)));
            for(int i=0;i<25;i++)
            {
                Color tint=new Color(.012f,.043f,.079f,.72f*(1-i/25f)*inOut);
                s.Box(new Rect(640-11*(i+1),517,11,104),tint);
                s.Box(new Rect(640+11*i,517,11,104),tint);
            }
            s.Text(640,562,36,fight.Storm?"범 람":fight.Tiger?"광 폭 화":"밀려오는 격랑",fight.Tiger?new Color(1,.58f,.36f,inOut):new Color(.77f,1,1,inOut),true,true);
            s.Box(new Rect(511,604,258,1),fight.Tiger?new Color(1,.36f,.2f,inOut):new Color(.55f,.91f,1,inOut));
            return;
        }
        for(int i=0;i<36;i++)
            s.Box(new Rect(19*i-310,60,19,600),new Color(.008f,.027f,.052f,.74f*inOut));
        for(int i=0;i<52;i++)
            s.Box(new Rect(374+i*6,60,6,600),new Color(.008f,.027f,.052f,.74f*inOut*(1-i/52f)));
        Color gold=new Color(1,.77f,.44f,inOut);
        s.Text(213,229,22,fight.DreamLord?"어 머 니 의   자 장 가":fight.InkJudge?"일 흔  번 째  이 름":fight.Sentencer?"끝 나 지  않 은  형 벌":fight.Oblivion?"이 름  없 는  마 을":fight.Gatekeeper?"금 지 된   문":fight.General?"사 라 진   역 참":fight.Trial?"죽 은   자 의   명 부":fight.Surge?"마 지 막   배 웅":fight.EchoFight?"산 속   사 당":fight.Tiger?"솔 재   숲":"일 곱 번 째   매 듭",gold,true,true);
        s.Box(new Rect(107,257,212,1),gold);
        var paths=fight.DreamLord?dreamBrush:fight.InkJudge?registerBrush:fight.Sentencer?sentenceStrokes:fight.Oblivion?forgetBrush:fight.Gatekeeper?gateBrush:fight.General?generalBrush:fight.Trial?wardenBrush:fight.Surge?riverBrush:fight.EchoFight?echoBrush:fight.Tiger?tigerInk:keeperInk;
        s.StartBrush();
        for(int pass=0;pass<2;pass++)
        for(int i=0;i<paths.Length;i++)
        {
            float visible=Mathf.Clamp01((t-.24f)*(fight.DreamLord?12:fight.InkJudge?14:fight.Sentencer?17:fight.Oblivion?13:fight.Gatekeeper?19:fight.General || fight.Trial || fight.Surge || fight.Tiger || fight.EchoFight?(fight.General?23:17):10)-i);
            if(visible==0)break;
            float[] path=paths[i];
            Vector2 a=Vector2.zero,b=Vector2.zero;
            for(int k=0;k<=visible*(path.Length/3-1)*7;k++)
            {
                int j=k/7;
                float u=k%7/7f;
                Vector3 l=Dab(path,j-1),m=Dab(path,j),r=Dab(path,j+1),h=Dab(path,j+2);
                Vector3 v=r-l,w=2*l-5*m+4*r-h,q=3*(m-r)+h-l;
                Vector3 p=m+.5f*u*(v+u*(w+u*q));
                Vector2 d=v+2*u*w+3*u*u*q;
                Vector2 across=new Vector2(-d.y,d.x).normalized*(p.z*(2+.17f*Mathf.Sin(k*2))+1-pass);
                Vector2 c=new Vector2((fight.Gatekeeper?72+1.68f*p.x:97+1.98f*p.x),291+1.98f*p.y+3*(1-pass)-p.x*.086f);
                Color ink=pass==0?dark:new Color(1,.86f+.075f*Mathf.Sin(k*.6f),.65f,inOut);
                if(k>0)s.Dab(a,b,c-across,c+across,ink);
                a=c+across;b=c-across;
            }
        }
        s.EndBrush();
        if(t>1.38f)
        {
            float seal=fade*Mathf.Clamp01((t-1.38f)*8);
            s.Round(new Rect(fight.Sentencer?548:536,361,42,45),4,new Color(.64f,.077f,.038f,seal));
            s.Text(fight.Sentencer?569:557,382,24,fight.DreamLord?"몽":fight.InkJudge?"록":fight.Sentencer?"형":fight.Oblivion?"망":fight.Gatekeeper?"문":fight.General?"장":fight.Trial?"명":fight.Surge?"수":fight.EchoFight?"귀":fight.Tiger?"산":"령",new Color(1,.9f,.68f,seal),true,true);
        }
    }
}
