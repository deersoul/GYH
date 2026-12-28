using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    void DrawAnswerCourt(StoryCanvas s)
    {
        var a=quests.Answer;
        string key=Application.isMobilePlatform?"":"F   ";
        if(!motor.TribunalHall)
        {
            if(a==AnswerStep.Offer)
            {
                Mark(s,StillTown.Seoyul,2.3f,"서율  !",amber);
                if(AtAnswer)Button(s,interact,key+"증언서 보여주기",amber);
            }
            if(a!=AnswerStep.Offer || AtVerdict)Mark(s,Tribunal.Gate,3.3f,"저승 재판소",amber);
            if(AtVerdict)Button(s,interact,key+"재판소 입장",amber);
            return;
        }
        if(quests.AtTribunalExit(fight) || a==AnswerStep.Offer)
        {
            Mark(s,Tribunal.Exit,1.8f,"마을로",jade);
            if(AtVerdict)Button(s,interact,key+"마을로 돌아가기",jade);
            if(a==AnswerStep.Offer || AtVerdict)return;
        }
        string label=a==AnswerStep.Submit?"판결대":a==AnswerStep.Writ?"석방 문서":
            a==AnswerStep.Chains?(quests.BrokenChains!=quests.FreedGuards?"봉인된 옥졸귀":fight.LanternLit?"봉인 사슬":"등불의 흔적"):"유천역 거울";
        Mark(s,quests.AnswerTarget(fight),1.86f,label,amber);
        if(!AtAnswer)return;
        string action=a==AnswerStep.Submit?"증언서 올리기":a==AnswerStep.Chains?(fight.LanternLit?"사슬 풀기":"등불 켜기"):
            a==AnswerStep.Writ?"석방 문서 확인":"거울로 유천역 이동";
        Button(s,interact,key+action,amber);
    }
    static readonly string[] answerActions={"의뢰 수락","증언서 올리기","","석방 문서 받기","유천역으로","매듭 받기","보상 받기","닫기"};
    void DrawAnswer(StoryCanvas s)
    {
        var speech=AnswerLines[verse];
        bool last=verse==AnswerLines.Length-1;
        bool reveal=answerScene==AnswerStep.Ledger;
        bool writ=answerScene==AnswerStep.Writ;
        if(answerScene==AnswerStep.Offer && verse==2 || answerScene==AnswerStep.Submit && verse==0)
            DrawWitnessBook(s,true);
        else if(writ)DrawReleaseWrit(s);
        else if(reveal && verse>=RollVerse && verse<=RollVerse+2)DrawLostRegister(s);
        else if(AnswerFlashback)MemoryHeading(s,"주막 안방");
        else
        {
            string header=AnswerFamily?"유천역":motor.TribunalHall?"저승 재판소":"이름 없는 마을";
            s.Round(new Rect(361,19,558,45),14,inkBlue);
            s.Text(640,42,21,header+"    ·    열두 해 만의 대답     "+(verse+1)+" / "+AnswerLines.Length,amber,true,true);
        }
        if(reveal && last)
        {
            float darkness=Mathf.SmoothStep(0,1,(pageTime-.52f)/1.68f);
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.009f,.014f,.023f,.934f*darkness));
            Color gold=amber;gold.a=darkness;
            Color cream=paper;cream.a=darkness;
            s.Text(640,176,22,"제 4 장",gold,true,true);
            s.Text(640,254,52,"지워진 이름들",cream,true,true);
        }
        if(AnswerFlashback)
        {
            s.Round(new Rect(87,506,1106,162),22,inkBlue);
            s.Text(126,534,23,speech.who,amber,false,true);
            s.Text(264,534,23,speech.a,paper);s.Text(264,570,23,speech.b,paper);
        }
        else
        {
            s.Round(new Rect(87,438,1106,230),22,inkBlue);
            s.Text(126,474,23,speech.who,amber,false,true);
            s.Text(126,514,23,speech.a,paper);s.Text(126,550,23,speech.b,paper);
        }
        if(last && (answerScene==AnswerStep.Offer || reveal))s.Text(297,615,18,AnswerReward,jade);
        if(last && answerScene==AnswerStep.Father)s.Text(307,615,20,"장신구   ·   아버지의 매듭",jade,false,true);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        string action=last?answerActions[(int)answerScene]:reveal && verse==RollVerse-1?"등불로 비추기":reveal && verse==RollVerse?"뒷장 펼치기":AnswerFlashback?"대답하기":"다음";
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
        if(answerScene==AnswerStep.Mirror)
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.56f,.89f,.94f,Mathf.SmoothStep(.49f,0,pageTime*1.65f)));
    }
    void DrawReleaseWrit(StoryCanvas s)
    {
        Color umber=new Color(.238f,.124f,.073f),red=new Color(.58f,.097f,.049f);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.024f,.022f,.034f,.78f));
        s.Round(new Rect(239,48,811,351),10,new Color(.276f,.098f,.062f));
        s.Round(new Rect(250,40,780,350),6,new Color(.986f,.906f,.743f),new Color(.818f,.644f,.441f));
        for(int k=-1;k<=1;k+=2)s.Round(new Rect(623+388*k,30,34,371),10,umber);
        s.Text(640,96,31,"유천역 석방 문서",umber,true,true);
        s.Box(new Rect(309,132,662,1),new Color(.32f,.165f,.067f,.54f));
        s.Text(640,179,26,"윤소하   ·   이승 귀환 확인",umber,true,true);
        s.Text(640,230,22,"나루 주막의 장부와 주모의 증언을 근거로",umber,true,true);
        s.Text(640,269,23,"고발이 거짓임을 확인하고 석방 보류를 거둔다.",umber,true,true);
        red.a=verse==0?Mathf.SmoothStep(0,1,pageTime):1;
        s.Text(640,338,32,"형기 만료  ·  즉시 석방",red,true,true);
    }
    // Each black stroke conceals exactly one register entry. Keep the restored
    // name outside the count and keep the final tally visible on Soha's line.
    static void ErasedEntry(StoryCanvas s,int id,float x,float y,float width,float height,float fill)
    {
        Color ink=new Color(.081f,.049f,.044f,.89f);
        for(int j=0;j<6;j++)
        {
            float seed=id*13.61f+4.79f*j;
            float u=x+width*((j-2.5f)*.15f+.055f*Mathf.Sin(seed));
            float v=y+height*(.06f+.05f*Mathf.Cos(seed*2));
            float length=height*(.87f+.067f*Mathf.Sin(seed*7))*fill;
            float dx=width*(.105f*Mathf.Sin(id*67.13f)+.071f*Mathf.Sin(seed));
            Vector2 mid=new Vector2(u+dx*.73f,v+length*.47f);
            GaugeStroke(s,new Vector2(u,v),mid,width*.24f,ink);
            GaugeStroke(s,mid,new Vector2(u-dx,v+length),width*(j==5?.065f:.226f),ink);
        }
        GaugeGem(s,x+width*.63f,y+height*fill*.69f,width*.056f,width*.1f,ink);
    }
    void DrawLostRegister(StoryCanvas s)
    {
        bool first=verse==RollVerse;
        float sweep=Mathf.SmoothStep(0,1,pageTime/(first?1.28f:2.46f));
        if(verse>RollVerse+1)sweep=1;
        int others=FerryQuests.ErasedNames;
        int visible=first?1:Mathf.Min(others,1+(int)(others*sweep));
        Color umber=new Color(.212f,.105f,.054f),red=new Color(.53f,.078f,.035f);
        Color rule=new Color(.47f,.213f,.097f,.43f);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.01f,.016f,.026f,.88f));
        s.Round(new Rect(194,32,892,378),8,new Color(.24f,.079f,.043f),new Color(.127f,.032f,.014f));
        for(int j=3;j>=0;j--)
            s.Round(new Rect(204+j*2,25+j*4,866,368),6,
                new Color(.965f,.88f,.695f),new Color(.765f-j*.053f,.567f-j*.042f,.346f-j*.034f));
        s.StartBrush();
        for(int j=0;j<115;j++)
        {
            float x=221+Mathf.Repeat(j*143.53f,812),y=36+Mathf.Repeat(j*79.63f,338);
            GaugeStroke(s,new Vector2(x,y),new Vector2(x+14,y+3*Mathf.Sin(j)),1,new Color(.35f,.17f,.063f,.077f));
        }
        for(int j=0;j<2;j++)
        {
            float h=j*4;
            GaugeStroke(s,new Vector2(230,92+h),new Vector2(1006,92+h),1,rule);
            GaugeStroke(s,new Vector2(230,332+h),new Vector2(1006,332+h),1,rule);
        }
        for(int j=0;j<6;j++)
        {
            float y=51+57*j;
            GaugeGem(s,1031,y,5,6,umber);
            GaugeStroke(s,new Vector2(1031,y),new Vector2(1078,y+4),4,red);
            if(j<5)GaugeStroke(s,new Vector2(1031,y),new Vector2(1031,y+57),3,red);
        }
        for(int j=0;j<=23;j++)
        {
            float x=913-29*j;
            GaugeStroke(s,new Vector2(x,96),new Vector2(x,332),1,rule);
        }
        for(int j=1;j<3;j++)
            GaugeStroke(s,new Vector2(246,96+j*79),new Vector2(913,96+j*79),1,rule);
        for(int i=0;i<visible;i++)
        {
            float x=898-29*(i%23),y=101+79*(i/23);
            float fill=first?Mathf.Max(.025f,sweep):i==0 || sweep==1?1:Mathf.Clamp01(others*sweep+1-i);
            ErasedEntry(s,i,x,y,16,67,fill);
        }
        s.EndBrush();
        s.Text(624,60,31,"죽은 자의 명부",umber,true,true);
        s.Text(317,63,17,"열두 해 전",umber,true,true);
        for(int j=0;j<3;j++)s.Text(957,146+58*j,37,"윤소하"[j].ToString(),umber,true,true);
        float beam=first?960-sweep*67:898-29*((visible-1)%23);
        if(sweep<1 || first)
        {
            for(int j=0;j<11;j++)
                s.Round(new Rect(beam-18-9*j,96,36+18*j,236),20,new Color(1,.85f,.34f,.035f));
        }
        if(!first)s.Text(621,362,22,"윤소하 외     ·     지워진 이름   "+visible+"명",red,true,true);
        else s.Text(621,362,21,"윤소하 바로 옆, 먹으로 덮인 이름 하나",umber,true,true);
    }
}
