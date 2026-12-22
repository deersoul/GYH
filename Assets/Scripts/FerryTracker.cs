using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    static readonly Color lavender=new Color(.809f,.726f,1), muted=new Color(.68f,.746f,.79f);
    // Anchor both drawing and hit tests to the highest action in the safe area.
    Vector2 UtilityAnchor
    {
        get
        {
            bool explore=village && !fight.InRange;
            Vector2 top=explore?RollCenter:BrandCenter;
            top.x=(RollCenter.x+CastCenter.x)*.5f;
            top.y+=Radius*(explore?1.02f:.83f);
            Vector2 local=canvas.Local(top);
            return new Vector2(local.x,local.y-66);
        }
    }
    Rect sightButton {get {Vector2 p=UtilityAnchor;return new Rect(p.x-143,p.y,146,54);}}
    Rect potion {get {Vector2 p=UtilityAnchor;return new Rect(p.x+12,p.y,131,54);}}
    void UsePotion()
    {
        int before=fight.Health;
        if(quests.Drink(fight))
        {
            SaveBook();
            Tell("체력 +"+(fight.Health-before)+"   ·   남은 물약 "+quests.Potions+"개");
        }
        else Tell(quests.Potions==0?"체력 물약이 없어요.":"체력이 가득 찼어요.");
    }
    Texture2D potionIcon;
    // Paint a corked ruby flask once, with mipmaps for small screens.
    static Texture2D Flask()
    {
        const int n=192;
        var pixels=new Color32[n*n];
        for(int j=0;j<n;j++)for(int i=0;i<n;i++)
        {
            float u=(i+.5f)*2/n-1,v=(j+.5f)*2/n-1;
            float x=.97f*u-.243f*v,y=.243f*u+.97f*v;
            float a=Mathf.Abs(x),b=y+.269f;
            float r=Mathf.Sqrt(x*x+b*b);
            float spec=Mathf.Exp(-27*(x+.136f)*(x+.136f));
            Color ink=Color.clear;
            if(r<.687f || (a<.267f && y>.24f && y<.67f))
            {
                ink=new Color(.21f,.136f,.18f);
                if(r<.655f || (a<.226f && y>.24f))
                {
                    bool neck=y>.28f && a<.223f;
                    float rim=neck?a/.226f:r/.65f;
                    ink=Color.Lerp(new Color(.19f,.075f,.15f),new Color(.98f,.81f,.62f),Mathf.Pow(rim,7));
                    ink+=new Color(.24f,.34f,.43f)*spec;
                    float level=y-.018f+x*x*.23f;
                    if(r<.572f && level<.06f)
                    {
                        float glow=Mathf.Clamp01(.76f-.65f*r+.38f*Mathf.Sin(y*6)+.45f*x);
                        ink=Color.Lerp(new Color(.42f,.004f,.058f),new Color(1.34f,.09f,.043f),glow);
                        ink+=new Color(.75f,.21f,.033f)*Mathf.Exp(-38*(b+.38f)*(b+.38f));
                        if(level>-.049f)ink=Color.Lerp(new Color(.89f,.035f,.105f),new Color(1,.59f,.36f),Mathf.Abs(level)*17);
                        if(Mathf.Abs(r-.54f)<.016f)ink+=new Color(.43f,.112f,.13f);
                        if((a<.064f && Mathf.Abs(b)<.215f) || (a<.215f && Mathf.Abs(b)<.064f))
                            ink=new Color(1,.92f,.7f);
                    }
                    float gleam=(x+.394f)*(x+.394f)*94+(b-.227f)*(b-.227f)*35;
                    if(gleam<1 || (r>.593f && r<.623f && x>.33f && y<-.14f))
                        ink=Color.Lerp(ink,Color.white,.93f);
                    if((x-.265f)*(x-.265f)+(b+.211f)*(b+.211f)<.0029f)ink=new Color(1,.72f,.38f);
                }
            }
            if(y>.609f && y<.921f-.49f*x*x && a<.188f+.089f*(y-.61f))
            {
                ink=Color.Lerp(new Color(.39f,.154f,.052f),new Color(.94f,.52f,.21f),spec);
                if(y>.834f-.43f*x*x)ink=new Color(1,.745f,.397f);
            }
            float ring=y+.47f*x*x;
            if((a<.317f && ring>.522f && ring<.697f) || (a<.302f && ring>.324f && ring<.436f))
            {
                float shine=.76f*spec+.38f*Mathf.Sin((ring-.37f)*39)+.31f;
                ink=Color.Lerp(new Color(.37f,.141f,.043f),new Color(1.17f,.899f,.44f),shine);
                if(ring>.665f || Mathf.Abs(ring-.417f)<.019f)ink=new Color(1,.94f,.696f);
            }
            if(ink.a>0)ink.a=1;
            pixels[j*n+i]=ink;
        }
        var icon=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        icon.SetPixels32(pixels);icon.Apply(true,true);
        return icon;
    }
    void DrawPotion(StoryCanvas s)
    {
        bool stocked=quests.Potions>0;
        Color gold=stocked?amber:muted;
        float x=potion.x+27,y=potion.center.y;
        s.Round(potion,12,gold);
        s.Round(Inset(potion,1.5f),11,inkBlue);
        Color tint=stocked?Color.white:new Color(.81f,.74f,.74f);
        s.Image(potionIcon,new Rect(x-25,y-25,50,50),tint,tint);
        s.Text(x+54,y-10,13,Application.isMobilePlatform?"체력 물약":"[3] 체력 물약",gold,true);
        s.Text(x+54,y+9,18,quests.Potions+"개",stocked?paper:muted,true);
    }
    static int Priority(QuestStage stage)
    {
        if(stage==QuestStage.Ready)return 0;
        if(stage==QuestStage.Complete)return 3;
        return stage==QuestStage.Available?2:1;
    }
    void DrawTracker(StoryCanvas s)
    {
        // Most layouts have room for three full rows even above combat skills.
        float y=Mathf.Max(8,Mathf.Min(20,sightButton.y-202));
        QuestStage main=quests.SilverPin?quests.SnowStage:quests.HasJadeRing?quests.DreamStage:quests.WolhaOpen?quests.MoonStage:quests.AnswerOpen?quests.AnswerStage:quests.WitnessOpen?quests.Witness:quests.VerdictOpen?quests.VerdictStage:quests.ForgottenOpen?quests.ForgottenStage:quests.NamesOpen?quests.NamesStage:quests.NightOpen?quests.Night:quests.FareOpen?quests.Fare:quests.TempleOpen?quests.TempleStage:quests.StationOpen?quests.StationStage:quests.MissingOpen?quests.MissingStage:quests.LedgerOpen?quests.LedgerStage:quests.SendOpen?quests.SendStage:quests.PaperOpen?quests.PaperStage:quests.EchoOpen?quests.EchoStage:quests.ShrineOpen?quests.ShrineStage:quests.CanSail?quests.FloodStage:quests.LightsUnlocked?LightStage:quests.GuestUnlocked?quests.Guest:quests.HuntUnlocked?quests.Hunt:quests.Stage(true);
        for(int rank=0;rank<4;rank++)
        {
            if(Priority(main)==rank)
                y=Card(s,y,"메인",quests.SilverPin?FerryQuests.SnowTitle:quests.HasJadeRing?FerryQuests.DreamTitle:quests.WolhaOpen?FerryQuests.WolhaTitle:quests.AnswerOpen?FerryQuests.AnswerTitle:quests.WitnessOpen?FerryQuests.WitnessTitle:quests.VerdictOpen?FerryQuests.VerdictTitle:quests.ForgottenOpen?FerryQuests.ForgottenTitle:quests.NamesOpen?FerryQuests.NamesTitle:quests.NightOpen?FerryQuests.NightTitle:quests.FareOpen?FerryQuests.FareTitle:quests.TempleOpen?FerryQuests.TempleTitle:quests.StationOpen?FerryQuests.StationTitle:quests.MissingOpen?FerryQuests.MissingTitle:quests.LedgerOpen?FerryQuests.LedgerTitle:quests.SendOpen?FerryQuests.SendTitle:quests.PaperOpen?FerryQuests.PaperTitle:quests.EchoOpen?FerryQuests.EchoTitle:quests.ShrineOpen?FerryQuests.ShrineTitle:quests.CanSail?FerryQuests.FloodTitle:quests.LightsUnlocked?FerryQuests.LightsTitle:quests.GuestUnlocked?FerryQuests.GuestTitle:quests.HuntUnlocked?FerryQuests.HuntTitle:FerryQuests.Name(true,quests.SecondChapter),
                    main,Goal(true),amber);
            if(Priority(quests.Side)==rank)
                y=Card(s,y,"서브",FerryQuests.Name(false),quests.Side,Goal(false),jade);
            if(quests.Flower!=QuestStage.Available && Priority(quests.Flower)==rank)
                y=Card(s,y,"숨은","옥이의 꽃신",quests.Flower,
                    !fight.LanternLit?"등불을 켜서 흔적 찾기":quests.Flower==QuestStage.Accepted?
                    "나루 왼쪽 난간에서 꽃신 찾기":"주막 뒤 월선에게 편지 읽어 주기",lavender);
        }
    }
    float Card(StoryCanvas s,float y,string type,string title,QuestStage stage,string task,Color accent)
    {
        bool done=stage==QuestStage.Complete,ready=stage==QuestStage.Ready,offer=stage==QuestStage.Available;
        string status=done?"완료":ready?(title==FerryQuests.FareTitle?"뱃삯 내기":"보상 받기"):offer?"수락 가능":"진행 중";
        if(done)accent=muted;
        Color state=ready?new Color(.58f,1,.59f):offer?muted:accent;
        Color dark=new Color(.027f,.063f,.09f,.976f);
        float h=done?37:Mathf.Clamp((sightButton.y-24)/3,53,61);
        Rect r=new Rect(930,y,324,h);
        s.Round(r,11,new Color(accent.r,accent.g,accent.b,done?.28f:.82f));
        s.Round(Inset(r,1),10,Color.Lerp(dark,accent,done?.015f:.085f),dark);
        s.Round(new Rect(939,y+9,3,h-18),2,accent);
        s.Round(new Rect(950,y+8,43,21),6,new Color(accent.r,accent.g,accent.b,.166f));
        s.Text(971,y+18,14,type,accent,true);
        s.Text(1002,y+18,16,title,done?muted:paper);
        s.Round(new Rect(1169,y+8,75,21),12,done?inkBlue:state);
        s.Text(1206,y+18,14,status,done?muted:dark,true);
        if(!done)
        {
            float line=y+h-15;
            s.Triangle(new Vector2(953,line-5),new Vector2(959,line),new Vector2(953,line+5),accent);
            s.Text(968,line,16,task,offer?muted:Color.white);
        }
        return y+h+5;
    }
}
