using UnityEngine;

public sealed partial class FerryGame
{
    int inkBeat;
    // Keep the reverse of the same leaf on screen while lifting it towards the lantern.
    void ShowTornPage(StoryCanvas s)
    {
        float t=pageTime;
        if(WritingName && t>=3.18f)
        {
            s.Box(new Rect(-2000,-1000,5300,3000),new Color(0,0,0,Mathf.Clamp01((3.66f-t)*2.1f)));
            return;
        }
        float open=TurningPage?Mathf.SmoothStep(0,1,(t-.36f)/.57f):1;
        if(open<=0)return;
        float zoom=WritingName?Mathf.SmoothStep(0,1,t/.55f):0;
        float lit=TurningPage?Mathf.SmoothStep(0,1,(t-.65f)/.73f):1;
        float height=334+open*86+zoom*172;
        float y=238+open*24+zoom*98;
        float w=height*.24f*open;
        float top=y-height*.5f,left=640-w;
        s.Box(new Rect(-2000,-1000,5300,3000),new Color(.012f,.023f,.038f,.69f*open+.17f*zoom));
        Color light=new Color(.96f,.82f,.55f,open);
        Color ochre=new Color(.65f,.42f,.21f,open);
        s.Box(new Rect(left-6,top+7,w*2+12,height+5),new Color(.018f,.011f,.006f,.52f*open));
        s.Round(new Rect(left,top,w*2,height),2,light,ochre);
        // Rough torn edge, paper fibres and a line of punctures left by the binding.
        s.StartBrush();
        for(int j=0;j<96;j++)
        {
            float a=j/96f,b=(j+1)/96f;
            float y0=top+height*a,y1=top+height*b;
            float x0=left-5-4*Mathf.Sin(j*19.78f),x1=left-5-4*Mathf.Sin((j+1)*19.78f);
            s.Dab(new Vector2(x0,y0),new Vector2(left+.4f,y0),new Vector2(left+.4f,y1),new Vector2(x1,y1),Color.Lerp(light,ochre,a));
        }
        for(int j=0;j<360;j++)
        {
            float x=left+2*w*Mathf.Repeat(j*.618f,1),h=top+height*Mathf.Repeat(j*.1793f,1);
            float dx=open*(3+3*Mathf.Sin(j));
            s.Dab(new Vector2(x,h),new Vector2(x+.3f,h+.7f),new Vector2(x+dx,h+.6f),new Vector2(x+dx,h-.17f),new Color(.33f,.16f,.036f,.13f*open));
        }
        s.EndBrush();
        if(open<.94f)return;
        Color rule=new Color(.39f,.157f,.051f,.53f*lit);
        for(int k=-1;k<=1;k+=2)
        {
            s.Box(new Rect(640+w*.69f*k,top+height*.084f,1,height*.832f),rule);
            s.Box(new Rect(left+.19f*w,y+height*.416f*k,1.62f*w,1.5f),rule);
        }
        Color scarlet=new Color(.54f,.063f,.037f);
        for(int j=0;j<6;j++)
        {
            float at=top+height*(.119f+j*.15f);
            s.Round(new Rect(left+6,at,7,6),3,new Color(.19f,.081f,.035f));
            if(j==3 || j==4)continue;
            Vector2 p=new Vector2(left+9,at+3);
            s.StartBrush();
            for(int i=1;i<=23;i++)
            {
                float u=i/23f;
                Vector2 next=new Vector2(left+9-u*(j==0?53:27),at+3+Mathf.Sin(u*6+j)*6*u+(j==0?47:15)*u*u);
                s.Dab(p-Vector2.up*1.6f,p+Vector2.up*1.6f,next+Vector2.up*1.6f,next-Vector2.up*1.6f,scarlet);
                p=next;
            }
            s.EndBrush();
        }
        Color sumi=new Color(.121f,.065f,.023f,lit*.91f);
        for(int i=0;i<4;i++)
            s.Box(new Rect(611,top+height*(.191f+i*.153f),58,1),new Color(.28f,.121f,.04f,lit*.24f));
        s.Text(640,y+height*.32f,Mathf.RoundToInt(height*.045f),"죽은 자의 명부",sumi,true,true);
        if(!WritingName)return;
        BrushName(s,(t-.64f)*.69f,640,top+height*.15f,height*.0028f,true);
        float stamp=Mathf.Clamp01((t-2.49f)*11);
        if(stamp>0)
        {
            s.Round(new Rect(692,432,38,42),3,new Color(.62f,.072f,.048f,.91f*stamp));
            s.Text(711,452,24,"인",new Color(1,.79f,.55f,stamp),true,true);
        }
        if(t>2.88f)s.Box(new Rect(-2000,-1000,5300,3000),new Color(0,0,0,(t-2.88f)/.3f));
    }
}
