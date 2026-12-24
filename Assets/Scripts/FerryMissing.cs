using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    bool MissingTalk=>page==Page.Missing;
    MissingStep conversation;
    int resident;
    Speech[] missingLines;
    static readonly Speech[] missingOffer={
        new Speech("덕구","어르신! 큰일 났어요. 이번엔 우리 순이가 없어졌어요!"),
        new Speech("월령","덕구야, 숨 좀 돌려라. 동생이 언제 나갔는데?"),
        new Speech("덕구","어젯밤에요. 말발굽 소리가 나길래 문을 열어 봤더니","순이가 맨발로 숲을 향해 걸어가고 있더라고요."),
        new Speech("윤소하","붙잡지 못하셨어요?"),
        new Speech("덕구","신발 한 켤레 챙기러 들어간 사이에 사라졌어요.","동생까지 벌써 다섯 명이에요. 혼자 돌아온 건 말순 씨뿐이고요."),
        new Speech("월령","소하야, 말순이한테 어젯밤 일을 좀 물어봐 주겠니?","다친 사람이 있을지 모르니 서둘러 다오.")};
    static readonly Speech[] missingWitness={
        new Speech("말순","말발굽 소리를 따라가는데 누가 자꾸 제 이름을 불러요.","정신을 차려 보니 대숲이었어요."),
        new Speech("윤소하","혹시 순이도 봤어요? 덕구 씨 동생이요."),
        new Speech("말순","네. 그 애가 제 손을 꽉 쥐고는 집으로 뛰라고 했어요.","덕분에 저만 돌아왔어요. 다들 서쪽 폐가로 끌려갔는데…"),
        new Speech("말순","순이네 집 앞에 제 짚신 한 짝이 벗겨졌어요.","거기서부터 말발굽 소리가 났으니 한번 가 보세요.")};
    static readonly Speech[] missingShoe={
        new Speech("윤소하","말순 씨 짚신이야. 옆에 말발굽 자국이 있어.","잠깐, 등불을 비추니까 사람들이 보여. 저 말을 따라가고 있어!")};
    static readonly Speech[][] missingRescue={
        new[]{new Speech("분이","아까부터 발이 꼼짝도 안 돼요. 좀 도와주세요!"),
              new Speech("윤소하","발목에 검은 실이 묶여 있어요. 잠깐만요.","됐어요. 길을 따라 마을로 돌아가세요.")},
        new[]{new Speech("칠복","말도 없는데 귓가에서 말발굽 소리가 계속 나요.","아이고, 또 들린다…"),
              new Speech("윤소하","제 등불만 보고 계세요. 제가 이 실을 끊을게요.","이제 괜찮아요. 어서 집으로 가세요.")},
        new[]{new Speech("정임","순이가 우리 대신 그 사람을 따라갔어요.","검은 옷을 입은 사람이요. 이름 하나를 계속 물었어요."),
              new Speech("윤소하","무슨 이름이었어요?"),
              new Speech("정임","그게… 기억이 안 나요. 미안해요.","순이는 저쪽 서쪽 돌탑으로 갔어요.")}};
    static readonly Speech[] missingSister={
        new Speech("순이","가야 해요… 역참으로 가야 해요…"),
        new Speech("윤소하","순이야, 오빠가 많이 걱정하고 있어. 거긴 왜 가야 해?"),
        new Speech("순이","검은 옷 입은 아저씨가 윤소하라는 사람을 찾아오랬어요.","데려오면 다들 집에 보내 준다고…"),
        new Speech("윤소하","내가 윤소하야. 잠깐, 네 등에 뭐가 붙어 있어."),
        new Speech("윤소하","검은 부적에 내 이름이… 이건 유천역으로 가는 지도잖아."),
        new Speech("순이","어… 말순 언니는요? 제가 뛰라고 했는데…"),
        new Speech("윤소하","무사히 돌아갔어. 네가 도와줬다던데, 넌 왜 같이 안 갔어?"),
        new Speech("순이","제가 도망가면 다들 못 돌아간댔어요.","그래서 그냥… 제가 따라가겠다고 했어요."),
        new Speech("순이","근데 언니, 저 발이 너무 아파요. 오빠 보고 싶어요."),
        new Speech("윤소하","월령 어르신 댁에서 기다리고 있어. 같이 돌아가자.")};
    static readonly Speech[] missingReport={
        new Speech("덕구","순이야! 아이고, 발 좀 봐. 이리 와 봐.","여기, 네 신발. 오빠가 가져왔어."),
        new Speech("순이","이거 다 젖었잖아. 오빠, 밤새 이걸 들고 나 찾으러 다녔어?"),
        new Speech("덕구","그냥 널 먼저 잡았어야 했는데… 미안하다, 순이야."),
        new Speech("순이","오빠, 나 좀 업어 줘. 집에 가고 싶어."),
        new Speech("덕구","그래. 신발은 내일 신자. 오빠가 말려 놓을게."),
        new Speech("윤소하","어르신, 순이 등에 이 부적이 붙어 있었어요.","그 사람이 절 찾으려고 사람들을 데려갔대요."),
        new Speech("월령","이건 유천역으로 가던 옛길이구나.","여기 이 표식 좀 보렴. 북쪽 숲에 서 있던 장승 셋이야.")};
    static readonly Speech[] missingDone={new Speech("월령","사람들이 다 돌아와서 정말 다행이다. 고맙구나, 소하야.","지도는 내가 좀 더 살펴보마.")};

    string MissingGoal()
    {
        if(quests.Missing==MissingStep.Complete)return "주민들이 무사히 돌아왔어요";
        if(quests.Across)return OldPier.BeyondBank(motor.Position)?"물길을 따라 버들마을로":"배 타고 주막으로 돌아가기";
        if(!motor.Vale)return "솔재 숲 끝에서 안개골로 이동";
        if(quests.NeedsLight && !fight.LanternLit)return "등불을 켜세요";
        switch(quests.Missing)
        {
            case MissingStep.Offer:return "월령에게 덕구의 사정 듣기";
            case MissingStep.Witness:return "마을에서 말순과 대화";
            case MissingStep.Shoe:return "순이네 집 앞 짚신 조사";
            case MissingStep.Trail:return "말발굽 자국 따라가기  "+quests.Hooves+" / "+(Hollow.Trail.Length-1);
            case MissingStep.Hunt:return "길 잃은 망자 처치  "+Hollow.Count(quests.LostSlain)+" / 5";
            case MissingStep.Rescue:return "폐가 주민 구조  "+Hollow.Count(quests.Freed)+" / 3";
            case MissingStep.Sister:return "서쪽 돌탑에서 순이 찾기";
            default:return "월령에게 부적 보여 주기";
        }
    }
    void VisitMissing()
    {
        if(!quests.AtMissing(fight))return;
        if(quests.NeedsLight && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        conversation=quests.Missing;
        switch(conversation)
        {
            case MissingStep.Offer:missingLines=missingOffer;break;
            case MissingStep.Witness:missingLines=missingWitness;break;
            case MissingStep.Shoe:missingLines=missingShoe;break;
            case MissingStep.Rescue:
                resident=quests.Prisoner(motor.Position);
                missingLines=missingRescue[resident];break;
            case MissingStep.Sister:missingLines=missingSister;break;
            case MissingStep.Report:missingLines=missingReport;break;
            default:return;
        }
        verse=0;Open(Page.Missing);
    }
    void AimMissing()
    {
        V dir=quests.MissingTarget(motor.Position)-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(dir.x,dir.z);
        if(quests.Missing==MissingStep.Trail)motor.Pitch=.358f;
    }
    void ConfirmMissing()
    {
        if(!MissingTalk)return;
        if(verse+1<missingLines.Length){verse++;pageTime=0;Follow();return;}
        QuestStage before=quests.MissingStage;
        if(!quests.AdvanceMissing(fight,conversation)){Open(Page.Play);return;}
        SaveQuest(before,quests.MissingStage);
        if(quests.Missing==MissingStep.Complete)
        {
            conversation=MissingStep.Complete;verse=0;missingLines=missingDone;Open(Page.Missing);return;
        }
        if(quests.Missing==MissingStep.Report)
        {
            motor.Position=MistVale.Elder+new V(0,0,2);
            Tell("순이를 데리고 마을로 돌아왔어요.");
        }
        else if(quests.Missing==MissingStep.Trail)Tell("금빛 말발굽 자국을 따라가세요.");
        else Tell(MissingGoal());
        AimMissing();Open(Page.Play);RefreshHero();
    }
    void DrawMissing(StoryCanvas s)
    {
        var p=missingLines[verse];
        bool done=conversation==MissingStep.Complete;
        s.Round(new Rect(399,20,482,53),12,inkBlue);
        s.Text(640,46,23,FerryQuests.MissingTitle+(done?"   ·   의뢰 완료":"    "+(verse+1)+" / "+missingLines.Length),amber,true,true);
        if(conversation==MissingStep.Sister && verse==4)
        {
            s.Round(new Rect(765,123,104,256),10,brass);
            s.Round(new Rect(767,125,100,252),10,inkBlue);
            BrushName(s,pageTime,817);
        }
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,p.who,amber,false,true);
        s.Text(126,514,23,p.a,paper);
        s.Text(126,550,23,p.b,paper);
        if(conversation==MissingStep.Offer || conversation>=MissingStep.Report)
            s.Text(286,615,18,(done?"획득   ":"보상   ")+"경험치 "+FerryQuests.MissingXp+"   ·   체력 물약 "+FerryQuests.MissingPotions+"개   ·   엽전 "+FerryQuests.MissingCoins+"개",jade);
        string action=conversation==MissingStep.Offer?"의뢰 수락":conversation==MissingStep.Report?"보상 받기":
            conversation==MissingStep.Rescue?"주민 구하기":conversation==MissingStep.Sister?"마을로 돌아가기":done?"대화 끝내기":"확인";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(verse==missingLines.Length-1?action:"다음"),amber);
    }
    void DrawMissingField(StoryCanvas s)
    {
        var step=quests.Missing;
        if(step==MissingStep.Complete || (!fight.LanternLit && quests.NeedsLight))return;
        V goal=quests.MissingTarget(motor.Position);
        string name=step==MissingStep.Offer?"월령  !":step==MissingStep.Witness?"말순":step==MissingStep.Shoe?"짚신":
            step==MissingStep.Trail?"말발굽":step==MissingStep.Hunt?"길 잃은 망자":step==MissingStep.Rescue?
            Hollow.Names[2+quests.Prisoner(motor.Position)]:step==MissingStep.Sister?"순이":"월령  ?";
        if(step==MissingStep.Hunt)goal=fight.Mobs[Hollow.First+Hollow.Nearest(Hollow.Guards,motor.Position,quests.LostSlain)].Position;
        if(step==MissingStep.Rescue)
        {
            for(int i=0;i<Hollow.Captives.Length;i++)
            {
                V at=Hollow.Captives[i];
                if((quests.Freed&(1<<i))!=0 || (at-goal).Length<.1f)continue;
                Vector2 pt=s.Project(World(at)+Vector3.up*2.08f);
                if(pt.x>143 && pt.x<1137 && pt.y>95 && pt.y<430 && cam.transform.InverseTransformPoint(World(at)).z>0)
                    s.Text(pt.x,pt.y,17,Hollow.Names[i+2],paper,true);
            }
        }
        if(step!=MissingStep.Trail || (goal-motor.Position).Length>5.6f || V.Dot(motor.Forward,goal-motor.Position)<1)
            Mark(s,goal,step==MissingStep.Shoe || step==MissingStep.Trail?.78f:2.18f,name,amber);
        if(quests.AtMissing(fight))
        {
            string label=step==MissingStep.Shoe?"짚신 조사":step==MissingStep.Rescue?"주민 구하기":step==MissingStep.Witness?
                "말순과 대화":step==MissingStep.Sister?"순이 돕기":"월령과 대화";
            Button(s,interact,(Application.isMobilePlatform?"":"F   ")+label,amber);
        }
    }
}
