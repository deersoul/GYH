using UnityEngine;

public sealed partial class FerryGame
{
    enum Opening { Title, Credits, Crossing, FadeOut, FadeIn }
    Opening opening;
    OpeningRiver river;
    float artOffset;
    AudioClip keyTap;
    AudioSource typing;
    int cameraLayers,letters;
    const float FadeSeconds=.72f;
    static readonly Rect startGame=new Rect(110,386,342,70),
        information=new Rect(110,474,342,60),dismiss=new Rect(500,469,280,57);
    static readonly string[] narration={
        "홍수가 난 뒤부터 밤마다 빈 나룻배 한 척이 돌아왔다.",
        "뱃사공은 손님 한 명이 탈 때마다 줄에 매듭을 하나씩 묶었다.",
        "그날 배에 탄 사람은 여섯. 그런데 매듭은 일곱이었다.",
        "일곱 번째 매듭은 누구의 것일까?",
        "소하는 그날 밤을 기억하는 주모를 찾아갔다.",
        "주막 앞에서 등불을 켜는 순간, 빈 배에서 목소리가 들렸다.",
        "“저도… 그날 그 배에 탔어요.”",
        "이제 등불을 따라, 원혼들이 들려주는 조선의 야화 속으로 들어가 보자."
    };
    static int LastLetter
    {
        get {int total=0;foreach(string line in narration)total+=line.Length;return total;}
    }
    void LoadOpening()
    {
        river=new OpeningRiver();
        cameraLayers=cam.cullingMask;
        typing=gameObject.AddComponent<AudioSource>();
        typing.playOnAwake=false;
        var samples=new float[1000];
        var random=new System.Random(37);
        for(int i=0;i<samples.Length;i++)
        {
            float t=i/24000f;
            samples[i]=Mathf.Min(1,t*3100)*Mathf.Exp(-164*t)*(.29f*Mathf.Sin(5700*t)+
                .16f*Mathf.Sin(9780*t)+.33f*((float)random.NextDouble()-.5f));
        }
        keyTap=AudioClip.Create("Letter",samples.Length,1,24000,false);
        keyTap.SetData(samples,0);
    }
    void StartOpening(bool replay=false)
    {
        Open(Page.Intro);
        ChangeOpening(replay?Opening.Crossing:Opening.Title);
    }
    void ChangeOpening(Opening state)
    {
        // Keep the light continuous through the credits, and the ferry moving during the fade.
        bool sameArt=state==Opening.FadeOut || state==Opening.Credits ||
            (state==Opening.Title && opening==Opening.Credits);
        artOffset=sameArt?artOffset+pageTime:0;
        opening=state;pageTime=0;letters=0;
        cam.cullingMask=state==Opening.FadeIn?cameraLayers:0;
    }
    void StepOpening(bool advance,bool info,bool back)
    {
        if(opening==Opening.Title)
        {
            if(info)ChangeOpening(Opening.Credits);
            else if(advance)ChangeOpening(Opening.Crossing);
            else if(back)Application.Quit();
            return;
        }
        if(opening==Opening.Credits)
        {
            if(back || advance)ChangeOpening(Opening.Title);
            return;
        }
        if(opening==Opening.Crossing)
        {
            if(advance || back)
            {
                if(letters<LastLetter)letters=LastLetter;
                else ChangeOpening(Opening.FadeOut);
                return;
            }
            int previous=letters,shown=0;
            float time=pageTime-.28f;
            for(int i=0;i<narration.Length;i++)
            {
                if(i==5)time-=.61f;
                string line=narration[i];
                shown+=Mathf.Clamp(Mathf.FloorToInt(time/.053f),0,line.Length);
                time-=.053f*line.Length+.36f;
            }
            letters=Mathf.Max(letters,shown);
            if(letters>previous && !feedback.Muted)
            {
                typing.pitch=.92f+.17f*Mathf.Repeat(letters*.38197f,1);
                typing.PlayOneShot(keyTap,.134f);
            }
            return;
        }
        if(pageTime<FadeSeconds)return;
        if(opening==Opening.FadeOut)
        {
            ChangeOpening(Opening.FadeIn);
            RefreshHero();
        }
        else Open(Page.Play);
    }
    void OpeningInput(bool enter,bool esc)
    {
        bool key=enter || Input.GetKeyDown(KeyCode.Space);
        bool advance=key || (opening==Opening.Title?Pressed(startGame):
            opening==Opening.Credits?Pressed(dismiss):
            Input.GetMouseButtonDown(0) || (Input.touchCount>0 && Input.GetTouch(0).phase==TouchPhase.Began));
        StepOpening(advance,opening==Opening.Title && Pressed(information),esc);
    }
    static void Diamond(StoryCanvas s,float x,float y,float radius,Color tone)
    {
        var a=new Vector2(x-radius,y);var b=new Vector2(x+radius,y);
        s.Triangle(a,b,new Vector2(x,y-radius),tone);
        s.Triangle(a,b,new Vector2(x,y+radius),tone);
    }
    void FrontButton(StoryCanvas s,Rect r,string text,bool primary)
    {
        bool hover=!Application.isMobilePlatform && r.Contains(s.Local(Input.mousePosition));
        Color light=hover?paper:new Color(.99f,.817f,.526f);
        Color lacquer=new Color(.027f,.064f,.084f,.95f);
        Color gold=new Color(.743f,.455f,.193f);
        s.Round(r,9,light,gold);
        s.Round(Inset(r,1.6f),8,lacquer);
        if(primary)
        {
            s.Round(Inset(r,4),6,light,new Color(.888f,.638f,.332f));
            s.Round(Inset(r,7),5,gold);
            s.Round(Inset(r,8),4,light,new Color(.902f,.663f,.409f));
        }
        float x=r.center.x,y=r.center.y;
        for(int j=-1;j<=1;j+=2)
        {
            Diamond(s,x+j*119,y,5,primary?gold:amber);
            Diamond(s,x+j*119,y,2,primary?paper:lacquer);
        }
        s.Text(x,y-1,primary?28:22,text,primary?lacquer:light,true,true);
    }
    static Rect CoverRect(StoryCanvas s)
    {
        float w=1280+2*s.x0/s.scale,h=720+2*s.y0/s.scale;
        float k=Mathf.Max(w/1280,h/720);
        return new Rect(640-640*k,360-360*k,1280*k,720*k);
    }
    void IntroArt(StoryCanvas s)
    {
        Rect full=CoverRect(s);
        if(opening==Opening.Title || opening==Opening.Credits)
        {
            river.Draw(full,false,artOffset+pageTime);
            if(opening==Opening.Credits)
            {
                s.Box(full,new Color(.003f,.015f,.03f,.61f));
                Rect modal=new Rect(307,110,666,470);
                s.Round(modal,19,amber);
                s.Round(Inset(modal,2),18,new Color(.025f,.065f,.086f,.994f));
                s.Text(640,159,34,"개발자 정보",amber,true,true);
                s.Box(new Rect(374,197,532,1),new Color(1,.79f,.44f,.43f));
                s.Text(395,228,19,"개발",amber);
                s.Text(500,228,23,"개발자 사슴",paper);
                s.Text(395,273,19,"이메일",amber);
                s.Text(500,273,21,"deersoul6662@naver.com",paper);
                s.Text(395,318,19,"블로그",amber);
                s.Text(500,318,20,"https://blog.naver.com/deersoul6662",paper);
                s.Box(new Rect(374,350,532,1),new Color(1,.79f,.44f,.33f));
                s.Text(640,375,18,"강에 두고 온 말   ·   음원 발췌 및 편곡",amber,true);
                s.Text(640,402,16,"해금   국립국악원 (2022)   서도민요 006·007, 정악 009   공공누리 제1유형",paper,true);
                s.Text(640,428,16,"피아노   Salamander Grand Piano v3   ·   Alexander Holm   ·   CC BY 3.0",paper,true);
                FrontButton(s,dismiss,"돌아가기",false);
                return;
            }
            s.Text(284,239,117,"귀야행",new Color(.02f,.033f,.05f,.9f),true,true);
            s.Text(281,234,117,"귀야행",new Color(.72f,.454f,.173f),true,true);
            s.Text(281,232,117,"귀야행",new Color(1,.912f,.732f),true,true);
            for(int j=-1;j<=1;j+=2)
            {
                s.Box(new Rect(j<0?133:301,328,128,1.4f),amber);
                Diamond(s,281+15*j,329,3.4f,amber);
            }
            Diamond(s,281,329,9,amber);
            Diamond(s,281,329,5,new Color(.68f,.124f,.065f));
            FrontButton(s,startGame,"시작하기",true);
            FrontButton(s,information,"개발자 정보",false);
            Vector2 corner=s.Local(new Vector2(Screen.safeArea.xMax,Screen.safeArea.yMin));
            s.Text(corner.x-53,corner.y-25,15,Application.version,paper,true);
            return;
        }
        if(opening!=Opening.FadeIn)
        {
            river.Draw(full,true,artOffset+pageTime);
            s.Image(Texture2D.whiteTexture,new Rect(full.x,full.y,837-full.x,full.height),
                new Color(.006f,.026f,.051f,.52f),new Color(.006f,.026f,.051f,0));
            int rest=opening==Opening.FadeOut?LastLetter:letters;
            for(int i=0;i<narration.Length && rest>0;i++)
            {
                string line=narration[i];
                int count=Mathf.Min(rest,line.Length);
                string text=count==line.Length?line:line.Substring(0,count);
                float y=43+34*i+(i>=3?8:0)+(i>=5?15:0);
                int size=i==6?26:23;
                s.Text(82,y+2,size,text,Color.black,false,true);
                s.Text(81,y,size,text,i==3 || i==6?amber:paper,false,true);
                rest-=count;
            }
            if(letters==LastLetter)
                s.Text(640,662,19,Application.isMobilePlatform?"화면을 눌러 계속":"클릭 또는 Space로 계속",paper,true);
        }
        if(opening==Opening.FadeIn || opening==Opening.FadeOut)
        {
            float f=Mathf.SmoothStep(0,1,pageTime/FadeSeconds);
            s.Box(full,new Color(0,0,0,opening==Opening.FadeIn?1-f:f));
        }
    }
}
