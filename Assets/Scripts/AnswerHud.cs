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
        else if(writ || reveal && (verse==RollVerse || verse==RollVerse+1))
            DrawAnswerBook(s,writ);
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
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,speech.who,amber,false,true);
        s.Text(126,514,23,speech.a,paper);s.Text(126,550,23,speech.b,paper);
        if(last && (answerScene==AnswerStep.Offer || reveal))s.Text(297,615,18,AnswerReward,jade);
        if(last && answerScene==AnswerStep.Father)s.Text(307,615,20,"장신구   ·   아버지의 매듭",jade,false,true);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        string action=last?answerActions[(int)answerScene]:reveal && verse==RollVerse-1?"등불로 비추기":"다음";
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
        if(answerScene==AnswerStep.Mirror)
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.56f,.89f,.94f,Mathf.SmoothStep(.49f,0,pageTime*1.65f)));
    }
    void DrawAnswerBook(StoryCanvas s,bool writ)
    {
        Color umber=new Color(.238f,.124f,.073f),red=new Color(.58f,.097f,.049f);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.024f,.022f,.034f,.78f));
        s.Round(new Rect(239,48,811,351),10,new Color(.276f,.098f,.062f));
        s.Round(new Rect(250,40,780,350),6,new Color(.986f,.906f,.743f),new Color(.818f,.644f,.441f));
        for(int k=-1;k<=1;k+=2)s.Round(new Rect(623+388*k,30,34,371),10,umber);
        s.Text(640,96,31,writ?"유천역 석방 문서":"죽은 자의 명부",umber,true,true);
        s.Box(new Rect(309,132,662,1),new Color(.32f,.165f,.067f,.54f));
        if(writ)
        {
            s.Text(640,179,26,"윤소하   ·   이승 귀환 확인",umber,true,true);
            s.Text(640,230,22,"나루 주막의 장부와 주모의 증언을 근거로",umber,true,true);
            s.Text(640,269,23,"고발이 거짓임을 확인하고 석방 보류를 거둔다.",umber,true,true);
            red.a=verse==0?Mathf.SmoothStep(0,1,pageTime):1;
            s.Text(640,338,32,"형기 만료  ·  즉시 석방",red,true,true);
            return;
        }
        int visible=verse==RollVerse?Mathf.Min(FerryQuests.ErasedNames,(int)(pageTime*36)):FerryQuests.ErasedNames;
        // Twenty-three columns on each of three ruled rows. Each obscured entry is one other person.
        s.StartBrush();
        for(int i=0;i<FerryQuests.ErasedNames;i++)
        {
            float x=321+i%23*29,y=149+i/23*55;
            GaugeStroke(s,new Vector2(x-12,y),new Vector2(x-12,y+49),1,new Color(.37f,.17f,.075f,.26f));
            for(int j=0;j<3;j++)
                GaugeStroke(s,new Vector2(x-4,y+8+15*j),new Vector2(x+5,y+9+15*j),3,new Color(.29f,.18f,.1f,.26f));
            if(i>=visible)continue;

            for(int j=0;j<5;j++)
            {
                float u=x-7+j*3.55f;
                GaugeStroke(s,new Vector2(u+2,y+2+Mathf.Sin(i*3+j)*3),new Vector2(u-2,y+44+Mathf.Cos(i+j)*3),
                    6,new Color(.051f,.037f,.032f,.91f));
            }
        }
        s.EndBrush();
        s.Text(640,345,24,"윤소하 외   ·   지워진 이름   "+visible+"명",red,true,true);
    }
}
