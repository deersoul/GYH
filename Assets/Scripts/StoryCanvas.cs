using UnityEngine;

// Draw after bloom, in the same 1280 x 720 coordinate space as the hit tests.
sealed class StoryCanvas : MonoBehaviour
{
    public FerryGame game;
    Material ink;
    Font regular,book;
    public float scale,x0,y0;
    public void Setup(FerryGame owner,Font font)
    {
        game=owner;
        regular=font;
        book=Font.CreateDynamicFontFromOSFont(new[]{"Batang","AppleMyungjo","Malgun Gothic","Noto Sans CJK KR","Noto Sans KR","Arial"},30);
        ink=new Material(Resources.Load<Shader>("StoryInk"));
    }
    public void Layout(float w,float h)
    {
        scale=Mathf.Min(w/1280,h/720);
        x0=(w-1280*scale)*.5f;y0=(h-720*scale)*.5f;
    }
    public Vector2 Local(Vector2 point)
    {
        Layout(Screen.width,Screen.height);
        return new Vector2((point.x-x0)/scale,(Screen.height-point.y-y0)/scale);
    }
    public Vector2 Project(Vector3 world)
    {
        var p=GetComponent<Camera>().WorldToViewportPoint(world);
        if(p.z<=0){p.x=1-p.x;p.y=.05f;}
        return new Vector2(Mathf.Clamp((p.x*Screen.width-x0)/scale,86,1194),
            Mathf.Clamp(((1-p.y)*Screen.height-y0)/scale,155,532));
    }
    void Begin(Texture tex,bool letters)
    {
        ink.mainTexture=tex;
        ink.SetFloat("_Glyph",letters?1:0);
        ink.SetPass(0);
        GL.Begin(GL.QUADS);
    }
    static void V(float x,float y,Vector2 uv)
    {
        GL.TexCoord2(uv.x,uv.y); GL.Vertex3(x,y,0);
    }
    public void Image(Texture tex,Rect r,Color left,Color right)
    {
        Begin(tex,false);
        GL.Color(left);
        V(r.xMin,r.yMin,Vector2.up);V(r.xMin,r.yMax,Vector2.zero);
        GL.Color(right);
        V(r.xMax,r.yMax,Vector2.right);V(r.xMax,r.yMin,Vector2.one);
        GL.End();
    }
    public void Illustration(Texture tex,Rect r,Rect uv,bool silhouette)
    {
        Begin(tex,silhouette);
        GL.Color(silhouette?new Color(.19f,.31f,.35f):Color.white);
        V(r.xMin,r.yMin,new Vector2(uv.xMin,uv.yMax));V(r.xMin,r.yMax,uv.min);
        V(r.xMax,r.yMax,new Vector2(uv.xMax,uv.yMin));V(r.xMax,r.yMin,uv.max);
        GL.End();
    }
    public void StartBrush(){Begin(Texture2D.whiteTexture,false);}
    public void Dab(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color color)
    {
        GL.Color(color);
        V(a.x,a.y,Vector2.zero);V(b.x,b.y,Vector2.zero);
        V(c.x,c.y,Vector2.zero);V(d.x,d.y,Vector2.zero);
    }
    public void EndBrush(){GL.End();}
    public void Triangle(Vector2 a,Vector2 b,Vector2 c,Color color)
    {
        Begin(Texture2D.whiteTexture,false);
        GL.Color(color);
        V(a.x,a.y,Vector2.zero);V(b.x,b.y,Vector2.zero);
        V(c.x,c.y,Vector2.zero);V(c.x,c.y,Vector2.zero);
        GL.End();
    }
    public void Round(Rect rect,float r,Color color){Round(rect,r,color,color);}
    public void Round(Rect rect,float r,Color top,Color bottom)
    {
        Begin(Texture2D.whiteTexture,false);
        Color mid=Color.Lerp(top,bottom,.5f);
        Vector2 prev=new Vector2(rect.xMax,rect.yMax-r);
        for(int i=0;i<4;i++)
        {
            float x=(i==0 || i==3)?rect.xMax-r:rect.xMin+r;
            float y=i<2?rect.yMax-r:rect.yMin+r;
            for(int j=0;j<=8;j++)
            {
                float a=(8*i+j)*Mathf.PI/16;
                Vector2 next=new Vector2(x+r*Mathf.Cos(a),y+r*Mathf.Sin(a));
                GL.Color(mid);V(rect.center.x,rect.center.y,Vector2.zero);
                GL.Color(Color.Lerp(top,bottom,(prev.y-rect.y)/rect.height));V(prev.x,prev.y,Vector2.zero);
                GL.Color(Color.Lerp(top,bottom,(next.y-rect.y)/rect.height));
                V(next.x,next.y,Vector2.zero);V(next.x,next.y,Vector2.zero);
                prev=next;
            }
        }
        GL.Color(mid);V(rect.center.x,rect.center.y,Vector2.zero);
        GL.Color(Color.Lerp(top,bottom,(prev.y-rect.y)/rect.height));V(prev.x,prev.y,Vector2.zero);
        GL.Color(Color.Lerp(top,bottom,1-r/rect.height));
        V(rect.xMax,rect.yMax-r,Vector2.zero);V(rect.xMax,rect.yMax-r,Vector2.zero);
        GL.End();
    }
    public void Box(Rect r,Color c){Image(Texture2D.whiteTexture,r,c,c);}
    public float TextWidth(int size,string value)
    {
        int px=Mathf.Max(11,Mathf.RoundToInt(scale*size));
        regular.RequestCharactersInTexture(value,px,FontStyle.Normal);
        float width=0;
        foreach(char ch in value)
            if(regular.GetCharacterInfo(ch,out CharacterInfo glyph,px))width+=glyph.advance;
        return width*size/px;
    }
    public void Text(float x,float y,int size,string value,Color tint,bool center=false,bool serif=false)
    {
        Font font=serif?book:regular;
        int px=Mathf.Max(11,Mathf.RoundToInt(scale*size));
        float unit=size/(float)px;
        font.RequestCharactersInTexture(value,px,FontStyle.Normal);
        CharacterInfo info;
        if(center)
            foreach(char ch in value)
                if(font.GetCharacterInfo(ch,out info,px))x-=info.advance*unit*.5f;
        Begin(font.material.mainTexture,true);
        GL.Color(tint);
        float baseline=y+size*.37f;
        foreach(char ch in value)
        {
            if(!font.GetCharacterInfo(ch,out info,px))continue;
            float l=x+info.minX*unit,r=x+info.maxX*unit;
            float t=baseline-info.maxY*unit,b=baseline-info.minY*unit;
            V(l,t,info.uvTopLeft);V(l,b,info.uvBottomLeft);
            V(r,b,info.uvBottomRight);V(r,t,info.uvTopRight);
            x+=info.advance*unit;
        }
        GL.End();
    }
    public void Paint(RenderTexture src,RenderTexture dst)
    {
        if(!game || !game.ShowStory)return;
        Layout(src.width,src.height);
        RenderTexture.active=dst;
        GL.PushMatrix();
        try
        {
            GL.LoadPixelMatrix(-x0/scale,1280+x0/scale,720+y0/scale,-y0/scale);
            game.DrawStory(this);
        }
        finally { GL.PopMatrix(); }
    }
    void OnDestroy(){Destroy(ink);Destroy(book);}
}
