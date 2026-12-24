using UnityEngine;

public sealed partial class FerryGame
{
    // Coordinates and brush pressure along each stroke of the name on the black slip.
    static readonly float[][] signature={
        new float[]{-4,2,1, 4,1,3, 11,5,3.8f, 9,11,2, 1,16,1.3f, -9,15,3, -12,10,3.6f, -8,5,2, 3,2,.4f},
        new float[]{-26,24,.5f, -21,26,3.4f, -9,24,2, 10,21,1.4f, 21,20,3.1f, 26,22,.2f},
        new float[]{-11,25,2.5f, -9,29,2.7f, -11,38,.1f},
        new float[]{7,23,2.7f, 6,30,2, 3,41,.2f},
        new float[]{-15,37,.7f, -12,40,3.4f, -13,49,3, -10,51,3.4f, 5,49,2, 16,48,3.5f, 22,50,.2f},
        new float[]{0,69,1, 3,73,3.8f, -4,81,3.4f, -15,90,1.6f, -24,94,.1f},
        new float[]{-2,78,.7f, 6,83,2.4f, 15,88,4, 20,93,.3f},
        new float[]{-5,92,.5f, 0,95,3.7f, -1,108,2.1f},
        new float[]{-27,110,.4f, -21,112,3.7f, -10,110,2.2f, 11,108,1.6f, 22,107,3.8f, 28,110,.1f},
        new float[]{-17,132,.3f, -11,134,3.1f, -6,137,2.1f, -10,140,.1f},
        new float[]{-28,145,.3f, -23,147,3, -12,144,1.9f, 1,142,3.3f, 6,144,.1f},
        new float[]{-12,151,.4f, -4,152,3, -3,158,3, -10,166,1.8f, -19,167,3, -22,161,3.5f, -19,155,2, -9,151,.2f},
        new float[]{8,128,.5f, 13,132,4, 12,148,2.6f, 10,170,2.9f, 8,182,.1f},
        new float[]{12,149,1.6f, 22,146,3.7f, 29,147,.15f}
    };
    static Vector3 Dab(float[] stroke,int n)
    {
        int i=Mathf.Clamp(n*3,0,stroke.Length-3);
        return new Vector3(stroke[i],stroke[i+1],stroke[i+2]);
    }
    static void BrushName(StoryCanvas s,float time,float x=640,float y=154,float size=1,bool soot=false)
    {
        s.StartBrush();
        Vector2 origin=new Vector2(x,y);
        for(int i=0;i<signature.Length;i++)
        {
            float[] stroke=signature[i];
            Vector2 left=origin,right=origin;
            int count=(stroke.Length/3-1)*5;
            float visible=Mathf.Clamp01(time*11-i);
            if(visible==0)break;
            for(int k=0;k<=visible*count;k++)
            {
                int n=k/5;
                float t=(k%5)*.2f;
                Vector3 a=Dab(stroke,n-1),b=Dab(stroke,n),c=Dab(stroke,n+1),d=Dab(stroke,n+2);
                Vector3 u=c-a,v=2*a-5*b+4*c-d,w=3*(b-c)+d-a;
                Vector3 p=b+.5f*t*(u+t*(v+t*w));
                Vector2 tangent=u+2*t*v+3*t*t*w;
                Vector2 across=new Vector2(-tangent.y,tangent.x).normalized*(p.z*(1+.07f*Mathf.Sin(k*12)));
                across*=size;
                Vector2 center=origin+(Vector2)p*size;
                Color ink=Color.Lerp(new Color(1,.68f,.29f),new Color(1,.954f,.72f),.47f+.36f*Mathf.Sin(k*.58f));
                if(soot)ink=Color.Lerp(new Color(.047f,.033f,.03f),new Color(.17f,.105f,.072f),.42f+.39f*Mathf.Sin(k*.58f));
                if(k>0)
                {
                    s.Dab(left,right,center-across,center+across,ink);
                }
                left=center+across;right=center-across;
            }
        }
        s.EndBrush();
    }
}
