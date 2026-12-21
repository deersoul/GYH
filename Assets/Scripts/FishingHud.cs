using UnityEngine;
using GYH;
using static UnityEngine.Mathf;

public sealed partial class FerryGame
{
    static readonly Color pondInk=new Color(.018f,.067f,.095f,.946f),gilt=new Color(.73f,.52f,.28f);
    static readonly Color[] rankInk={new Color(.87f,.85f,.74f),jade,new Color(.48f,.76f,1),new Color(.84f,.61f,1),amber};
    static readonly Rect fishQuick=new Rect(485,463,310,61);
    static string FishLength(int mm)=>(mm*.1f).ToString("0.0")+" cm";
    static void PondPanel(StoryCanvas s,Rect area,Color edge)
    {
        s.Round(area,16,edge);
        s.Round(Inset(area,1.6f),15,new Color(.048f,.143f,.16f,.99f),pondInk);
    }
    static void FishKey(StoryCanvas s,Rect r,string text,bool bright=false)
    {
        if(bright){
            s.Round(r,18,amber);
            s.Round(Inset(r,3),16,new Color(1,.894f,.635f),new Color(.825f,.526f,.213f));
            Diamond(s,r.x+25,r.center.y,5,pondInk); Diamond(s,r.xMax-25,r.center.y,5,pondInk);
        }
        else PondPanel(s,r,gilt);
        s.Text(r.center.x,r.center.y,bright?24:19,text,bright?pondInk:paper,true);
    }
    void DrawFishBook(StoryCanvas s)
    {
        s.Box(new Rect(-1200,-1000,3680,2720),new Color(.008f,.027f,.045f,.24f));
        PondPanel(s,new Rect(49,115,679,548),gilt);
        s.Text(640,67,34,"물고기 도감",paper,true,true);
        FishKey(s,fishBack,"돌아가기");
        s.Text(1102,69,22,"수집   "+quests.SpeciesCount+" / "+Angling.Fish.Length,amber,true);
        for(int i=0;i<Angling.Fish.Length;i++)
        {
            var entry=Angling.Fish[i];
            bool got=quests.FishCount[i]>0,select=chosenFish==i;
            Color tone=rankInk[entry.Rank];
            Rect r=SpeciesCard(i);
            if(select)s.Round(r,11,jade);
            s.Round(Inset(r,2),10,select?new Color(.073f,.252f,.248f):new Color(.067f,.121f,.155f));
            Rect tile=new Rect((i%plateColumns)/(float)plateColumns,(i/plateColumns)/(float)PlateRows,1f/plateColumns,1f/PlateRows);
            s.Illustration(fishPlate,new Rect(r.x+5,r.center.y-27,81,54),tile,!got);
            s.Text(r.x+88,r.y+26,18,entry.Name,got?paper:new Color(.64f,.72f,.74f));
            s.Text(r.x+88,r.y+54,15,got?FishLength(quests.FishBest[i]):entry.Rank>=3?"등불 필요":"미발견",tone);
            if(quests.FishCharm==i+1)Diamond(s,r.xMax-13,r.y+15,5,amber);
        }
        s.Text(385,625,17,"마릿수와 최고 기록은 교환해도 남아요.",paper,true);
        int id=chosenFish;
        var fish=Angling.Fish[id];
        bool known=quests.FishCount[id]>0;
        PondPanel(s,new Rect(787,129,318,76),rankInk[fish.Rank]);
        s.Text(946,167,25,Angling.Ranks[fish.Rank]+"   ·   "+fish.Name,rankInk[fish.Rank],true,true);
        if(!known) s.Text(946,323,60,"?",amber,true,true);
        PondPanel(s,new Rect(751,456,390,66),gilt);
        s.Text(946,489,19,known?"총 "+quests.FishCount[id]+"마리    ·    최고 "+FishLength(quests.FishBest[id]):
            fish.Rank>=3?"등불을 밝힌 밤에만 나타나요.":"달빛 나루에서 낚을 수 있어요.",paper,true);
        if(known)FishKey(s,fishEquip,quests.FishCharm==id+1?"소환 해제":"머리 위에 소환",true);
    }
    void LineOnPond(StoryCanvas s)
    {
        float age=castLine.Age;
        bool waiting=castLine.Stage==CastStage.Waiting;
        Vector2 end=floatPoint;
        s.StartBrush();
        Vector2 last=rodPoint;
        for(int j=1;j<=22;j++)
        {
            float u=j/22f;
            Vector2 p=Vector2.Lerp(rodPoint,end,u)+Vector2.up*((waiting?84:16)*u*(1-u));
            GaugeStroke(s,last,p,1.36f,new Color(.96f,.921f,.71f,.75f));
            last=p;
        }
        if(!waiting || age>.76f)
        for(int i=0;i<3;i++)
        {
            float u=Repeat((waiting?.53f:1.28f)*age+i/3f,1);
            float radius=11+u*(waiting?64:108);
            Vector2 prev=end+new Vector2(radius,0);
            for(int j=1;j<=48;j++)
            {
                float a=2*PI*j/48;
                Vector2 q=end+new Vector2(Cos(a)*radius,Sin(a)*radius*.34f);
                GaugeStroke(s,prev,q,1.9f-u,new Color(.54f,.93f,1,(1-u)*.61f));
                prev=q;
            }
        }
        s.EndBrush();
    }
    void TensionMeter(StoryCanvas s)
    {
        PondPanel(s,new Rect(351,419,578,140),gilt);
        s.Text(393,451,18,"장력",amber);
        s.Round(new Rect(470,444,404,14),7,new Color(.86f,.293f,.19f));
        s.Box(new Rect(562,444,223,14),jade);
        Diamond(s,470+404*castLine.Tension,451,13,pondInk);
        Diamond(s,470+404*castLine.Tension,451,10,Color.white);
        s.Text(393,490,18,"감기",paper);
        s.Round(new Rect(470,484,404,12),6,new Color(.08f,.26f,.27f));
        float w=404*castLine.Progress;
        if(w>1)s.Box(new Rect(470,484,w,12),amber);
        s.Text(640,532,17,"누르면 감고, 떼면 풀려요. 장력을 초록 구간에 맞춰 보세요.",paper,true);
    }
    void DrawFishing(StoryCanvas s)
    {
        if(fishBook){DrawFishBook(s);return;}
        var stage=castLine.Stage;
        bool idle=castLine.Idle;
        string f=Application.isMobilePlatform?"":"F   ";
        if(stage!=CastStage.Lift)FishKey(s,fishBack,idle?"나가기":"그만두기");
        if(idle)
        {
            FishKey(s,fishLog,"물고기 도감    "+quests.SpeciesCount+" / "+Angling.Fish.Length);
            FishKey(s,fishLight,fight.LanternLit?"등불 끄기":"등불 켜기");
            FishKey(s,fishSell,"교환  ·  "+quests.SpareFish+"마리");
            s.Text(fishSell.center.x,678,16,"중복 5마리당 엽전 1개",paper,true);
        }
        if(!idle && stage!=CastStage.Lift)LineOnPond(s);
        if(stage==CastStage.Bite || stage==CastStage.Lift)
        {
            float u=Clamp01(castLine.Age*1.33f);
            for(int j=0;j<24 && u<1;j++)
            {
                float a=j*2.4f,extent=73+35*Sin(j*1.7f);
                var p=floatPoint+new Vector2(Cos(a)*extent*u,Sin(a)*extent*u*.32f-(24+j*2)*Sin(PI*u));
                float r=1.4f+.83f*Cos(j*7);
                s.Round(new Rect(p.x,p.y,r*2,r*3),r,new Color(.66f,.97f,1,1-u));
            }
        }
        string title="달빛 나루";
        string subtitle=fight.LanternLit?"등불을 따라 영혼 물고기가 찾아옵니다":"등불을 켜면 영혼 물고기도 만날 수 있어요";
        string action=f+"낚싯대 던지기";
        if(stage==CastStage.Waiting)
        {
            title=castLine.Age<.78f?"채비를 던지는 중":"입질을 기다리는 중";
            subtitle="찌가 잠기는 순간 낚아채세요";
            float progress=castLine.Age/Angling.Wait;
            PondPanel(s,fishAction,gilt);
            s.Text(640,611,21,"입질까지   "+CeilToInt(Angling.Wait-castLine.Age)+"초",paper,true);
            s.Box(new Rect(498,638,284,5),new Color(.11f,.26f,.31f));
            s.Box(new Rect(498,638,284*progress,5),jade);
            action=null;
        }
        else if(stage==CastStage.Bite)
        {
            title="입질이 왔다!";subtitle="지금 낚아채세요";
            action=f+"낚아채기";
            float w=320*Clamp01(1-castLine.Age/castLine.Window);
            s.Box(new Rect(640-w*.5f,561,w,7),amber);
            Diamond(s,640,219,33,amber);s.Text(640,219,35,"!",pondInk,true);
        }
        else if(stage==CastStage.Reel)
        {
            title=castLine.Perfect && castLine.Age<1.25f?"정확한 챔질!":castLine.Pull>.58f?"힘껏 당겨진다!":"줄다리기";
            subtitle="줄의 장력에 맞춰 감기";
            TensionMeter(s);action=f+"꾹 눌러 감기";
        }
        else if(stage==CastStage.Lift){title="수면 위로…";subtitle="";action=null;}
        else if(stage==CastStage.Caught || stage==CastStage.Stone)
        {
            bool stone=stage==CastStage.Stone;
            title=stone?"이끼 낀 돌멩이":castLine.Target.Name+"    "+FishLength(castLine.Size);
            subtitle=stone?"꽝!  묵직하긴 하더라니…":Angling.Ranks[castLine.Target.Rank]+"   ·   "+
                (castLine.First?"도감에 처음 등록했어요":castLine.Record?"최고 길이 갱신!":"총 "+quests.FishCount[castLine.Id]+"마리");
            if(!stone) {
                FishKey(s,fishQuick,quests.FishCharm==castLine.Id+1?"소환 해제":"머리 위에 소환");
            }
            action=f+"다시 던지기";
        }
        else if(stage==CastStage.Lost)
        {
            title="놓쳤다!";subtitle=castLine.Reason;action=f+"다시 던지기";
        }
        PondPanel(s,new Rect(373,33,534,101),stage==CastStage.Bite?amber:gilt);
        s.Text(640,67,30,title,amber,true,true);
        s.Text(640,109,18,subtitle,paper,true);
        if(action!=null)FishKey(s,fishAction,action,true);
        if(idle)
        {
            s.Round(new Rect(430,668,420,38),16,pondInk);
            s.Text(640,687,17,"무료   ·   입질까지 "+Angling.Wait+"초   ·   꽝 확률 50%",paper,true);
        }
        if(noticeTime>0){PondPanel(s,new Rect(937,507,320,60),gilt);s.Text(1097,537,18,notice,jade,true);}
    }
}
