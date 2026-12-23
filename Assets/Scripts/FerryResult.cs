using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    // Ambushes and field defeats have their own quest-specific transitions.
    bool ResultOpen => page==Page.Play && !village && fight.Finished && !fight.Roaming &&
        !fight.Rescue && !fight.Nets && !fight.EchoFight && !fight.Surge;
    bool Won => fight.Health>0;
    enum Outcome { None, Back, Explore, Retry }
    Texture2D resultLamp,resultBank;

    Rect ResultButton(Outcome action)
    {
        if((action==Outcome.Explore && !Won) || (action==Outcome.Retry && Won && fight.Tiger))return Rect.zero;
        if(Won && !fight.Tiger)
            return new Rect(action==Outcome.Back?304:action==Outcome.Explore?544:768,530,
                action==Outcome.Back?226:208,63);
        return new Rect(action==Outcome.Back?367:648,530,265,63);
    }
    Outcome ResultAt(Vector2 local)
    {
        if(ResultButton(Outcome.Back).Contains(local))return Outcome.Back;
        if(ResultButton(Outcome.Explore).Contains(local))return Outcome.Explore;
        if(ResultButton(Outcome.Retry).Contains(local))return Outcome.Retry;
        return Outcome.None;
    }
    void ResultInput(bool enter,bool esc,bool f)
    {
        Outcome choice=Outcome.None;
        if(f && Won)choice=Outcome.Explore;
        else if((Input.GetKeyDown(KeyCode.R) || (f && fight.Tiger)) && (!Won || !fight.Tiger))choice=Outcome.Retry;
        else if(enter || esc)choice=Outcome.Back;
        else if(Input.GetMouseButtonDown(0))choice=ResultAt(canvas.Local(Input.mousePosition));
        else for(int i=0;i<Input.touchCount && choice==Outcome.None;i++)
        {
            Touch t=Input.GetTouch(i);
            if(t.phase==TouchPhase.Began)choice=ResultAt(canvas.Local(t.position));
        }
        ResolveResult(choice);
    }
    void ResolveResult(Outcome choice)
    {
        if(choice==Outcome.Back){if(fight.Tiger)ReturnToYeoni();else Scene(true);}
        else if(choice==Outcome.Explore && Won)Scene(true,true);
        else if(choice==Outcome.Retry && !Won && fight.Tiger)BeginHunt(true);
        else if(choice==Outcome.Retry && !fight.Tiger)Scene(false);
    }

    static readonly Color brass=new Color32(185,145,83,255), mist=new Color32(187,206,213,255),
        dusk=new Color32(9,23,34,255);
    static void ResultRule(StoryCanvas s,float x,float y,float span)
    {
        Color fade=new Color(brass.r,brass.g,brass.b,0);
        s.Image(Texture2D.whiteTexture,new Rect(x-span,y,span,1),fade,brass);
        s.Image(Texture2D.whiteTexture,new Rect(x,y,span,1),brass,fade);
        Diamond(s,x,y,5,amber);
        Diamond(s,x,y,3,dusk);
    }
    void ResultAction(StoryCanvas s,Outcome action,string key,string title)
    {
        Rect box=ResultButton(action);
        if(box.width==0)return;
        bool primary=action==Outcome.Back;
        bool keys=!Application.isMobilePlatform;
        bool hover=keys && box.Contains(s.Local(Input.mousePosition));
        Color line=hover?paper:primary?jade:brass;
        s.Round(box,8,line);
        Color top=primary?new Color32(31,109,110,255):new Color32(30,48,60,255);
        Color bottom=primary?new Color32(12,63,70,255):dusk;
        Rect body=new Rect(box.x+1.5f,box.y+1.5f,box.width-3,box.height-3);
        s.Round(body,7,hover?Color.Lerp(top,line,.24f):top,bottom);
        float y=box.center.y;
        float cap=primary?58:32;
        if(keys)
        {
            s.Round(new Rect(box.x+14,y-15,cap,30),5,new Color(0,.03f,.07f,.54f));
            s.Text(box.x+14+cap*.5f,y,17,key,primary?jade:amber,true);
        }
        s.Text(box.center.x+(keys?(cap+10)*.5f:0),y,22,title,paper,true);
    }
    void DrawResult(StoryCanvas s)
    {
        if(!resultBank)resultBank=Resources.Load<Texture2D>("GyhMoonbank");
        if(!resultLamp)resultLamp=Resources.Load<Texture2D>("GyhEmblem");
        float dx=s.x0/s.scale,dy=s.y0/s.scale;
        s.Box(new Rect(-dx,-dy,1280+2*dx,720+2*dy),new Color(.007f,.022f,.05f,.60f));
        s.Box(new Rect(260,103,760,536),new Color(0,.01f,.03f,.5f));
        s.Box(new Rect(264,100,752,530),brass);
        var frame=new Rect(266,102,748,526);
        s.Box(frame,dusk);
        Color tint=new Color(1,1,1,.90f);
        s.Image(resultBank,frame,tint,tint);
        s.Box(new Rect(266,278,748,350),new Color(.02f,.065f,.103f,.83f));
        // Paired stepped corners echo the lattice on the inn doors.
        for(int i=-1;i<=1;i+=2)
        for(int j=-1;j<=1;j+=2)
        {
            float x=640-363*i,y=365-252*j;
            s.Box(new Rect(x,y,48*i,1.5f*j),brass);
            s.Box(new Rect(x,y,1.5f*i,48*j),brass);
            s.Box(new Rect(x+12*i,y,1.5f*i,13*j),brass);
            s.Box(new Rect(x,y+12*j,13*i,1.5f*j),brass);
            Diamond(s,x+19*i,y+19*j,4,amber);
        }
        s.Round(new Rect(583,44,114,114),57,brass);
        s.Round(new Rect(585,46,110,110),55,dusk);
        if(Won)Glow(s,new Vector2(640,101),49,new Color(1,.52f,.12f));
        Color light=Won?Color.white:new Color(.5f,.58f,.72f);
        s.Image(resultLamp,new Rect(575,36,130,130),light,light);
        string title=Won?(fight.Tiger?"장산범 처치":"나루지기 제압"):"등불이 꺼졌다";
        ResultRule(s,409,194,94);
        ResultRule(s,871,194,94);
        s.Text(640,195,46,title,Won?amber:paper,true,true);
        bool finisher=Won && fight.ImpactCount>0;
        s.Text(finisher?451:542,245,21,"부적 명중  "+fight.Hits,paper,true);
        Diamond(s,finisher?544:640,245,3,brass);
        s.Text(finisher?640:738,245,21,"회피 성공  "+fight.Dodges,paper,true);
        if(finisher)
        {
            Diamond(s,736,245,3,brass);
            var hit=fight.Impacts[(fight.ImpactCount-1)%fight.Impacts.Length];
            s.Text(835,245,21,"마지막 피해  "+Loss(hit.Amount),amber,true);
        }
        ResultRule(s,640,278,355);

        HeroProgress hero=fight.Hero;
        bool raised=hero.Level>fight.StartingLevel;
        s.Text(465,315,20,"획득 경험치",mist,true);
        s.Text(465,362,41,"+"+fight.Earned,amber,true);
        int count=fight.Mobs.Length-fight.Alive;
        string detail="물귀 "+count+"마리  +"+(count*HeroProgress.DrownedXp);
        if(fight.Tiger)detail=Won?"연이에게 보상을 받으세요":"장산범   ·   미처치";
        else if(fight.Spirit==0)detail+="   ·   나루지기  +"+HeroProgress.KeeperXp;
        s.Text(465,414,18,detail,paper,true);
        s.Box(new Rect(640,309,1,121),new Color(.74f,.6f,.34f,.45f));
        s.Text(815,315,20,raised?"레벨 업":"현재 레벨",raised?jade:mist,true);
        string level="Lv. "+(raised?fight.StartingLevel+"  →  ":"")+hero.Level;
        s.Text(815,359,34,level,raised?jade:paper,true);
        s.Round(new Rect(685,390,260,7),3,new Color(.15f,.24f,.29f));
        float fill=260f*hero.Current/hero.Required;
        if(fill>0)s.Round(new Rect(685,390,fill,7),Mathf.Min(3,fill*.5f),jade);
        s.Text(815,418,18,"경험치  "+hero.Current+" / "+hero.Required,paper,true);
        s.Round(new Rect(305,451,670,51),5,new Color(.12f,.23f,.28f,.48f));
        s.Text(484,476,20,"공격력  "+hero.Attack,paper,true);
        Diamond(s,640,476,3,brass);
        s.Text(796,476,20,"최대 체력  "+hero.MaxHealth,paper,true);
        ResultAction(s,Outcome.Back,"Enter",fight.Tiger?"연이에게":"주막으로");
        ResultAction(s,Outcome.Explore,"F","계속 탐색");
        ResultAction(s,Outcome.Retry,"R","다시 도전");
    }
}
