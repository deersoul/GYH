using UnityEngine;
using System;
using System.Collections.Generic;
using GYH;

// The four lesser spirits share a single mesh. Their lacquer masks and
// knotted cords are solid, while the wet cloth panels trail off in the air.
sealed class DrownedView : MonoBehaviour
{
    readonly List<Vector3> points=new List<Vector3>();
    readonly List<Color32> colors=new List<Color32>();
    readonly List<int> indices=new List<int>();
    readonly List<Material> variants=new List<Material>();
    Mesh mesh;
    const int Ink=0x122035, Lining=0x224558, Brass=0xb9844b, Cord=0xb22827,
              Bone=0xe7d4ae, Hollow=0x130e17, Light=0xff501c;
    const float Tau=Mathf.PI*2;
    static Vector3 Ring(float a){return new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));}
    static Vector3 Point(V a){return new Vector3(a.x,a.y,a.z);}
    void Patch(int w,int h,int color,Func<float,float,Vector3> pos)
    {
        Color32 c=new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,(byte)(color==Light?255:0));
        for(int y=0;y<=h;y++)
        for(int x=0;x<=w;x++)
        {
            int n=points.Count;
            points.Add(pos((float)x/w,(float)y/h));colors.Add(c);
            if(x==0 || y==0)continue;
            int a=n-w-2;
            indices.Add(a);indices.Add(a+1);indices.Add(n);
            indices.Add(a);indices.Add(n);indices.Add(n-1);
        }
    }
    void Oval(int color,Vector3 center,float width,float height,float depth,float tilt=0)
    {
        var rotation=Quaternion.Euler(0,0,tilt);
        Patch(18,10,color,(u,v)=>{
            float a=(v-.5f)*3.138f;
            Vector3 q=Ring(Tau*u)*Mathf.Cos(a);
            return center+rotation*new Vector3(width*q.x,height*Mathf.Sin(a),depth*q.z);
        });
    }
    void Line(int color,Vector3 start,Vector3 end,float r,float tip)
    {
        var rot=Quaternion.FromToRotation(Vector3.up,(end-start).normalized);
        Patch(8,1,color,(u,v)=>Vector3.Lerp(start,end,v)+rot*Ring(u*Tau)*Mathf.Lerp(r,tip,v));
    }
    Mesh crab;
    Mesh SculptCrab()
    {
        const int shell=0x23506a, lacquer=0x973630, gold=0xefaf52, cord=0xd79454;
        Vector3 center=Vector3.up*.77f;
        Oval(Ink,center,.88f,.45f,.69f);
        Oval(shell,center+Vector3.up*.16f,.86f,.46f,.68f);
        Oval(Brass,center+Vector3.forward*.1f,.87f,.19f,.62f);
        Oval(Hollow,center+Vector3.forward*.42f,.46f,.22f,.37f);
        // Cross two families of old fishing lines over the curved shell.
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=-3;j<=3;j++)
            {
                Vector3 prev=Vector3.zero;
                for(int k=0;k<=12;k++)
                {
                    float a=j*.33f,b=(k-6)*.242f;
                    Vector3 p=new Vector3(Mathf.Sin(a),Mathf.Cos(a)*Mathf.Cos(b),Mathf.Cos(a)*Mathf.Sin(b));
                    p=Quaternion.Euler(0,s*44,0)*p;
                    p=Vector3.Scale(p,new Vector3(.88f,.474f,.71f))+Vector3.up*.934f;
                    if(k>0)Line(j==0?gold:cord,prev,p,.016f,.016f);
                    prev=p;
                }
            }
            for(int j=0;j<4;j++)
            {
                float z=.32f-.31f*j;
                var hip=new Vector3(s*.54f,.66f,z);
                var knee=new Vector3(s*(1.05f+.18f*Mathf.Sin(j)),.98f-.07f*j,z*1.32f);
                var foot=new Vector3(s*(1.32f+.13f*Mathf.Sin(j)),.018f,z*1.72f);
                Line(shell,hip,knee,.113f,.079f);
                Oval(lacquer,knee,.107f,.109f,.11f);
                Line(Ink,knee,foot,.117f,.007f);
                Line(gold,knee,knee+(foot-knee)*.13f,.126f,.112f);
                var crest=new Vector3(s*(.72f-j*.052f),1.04f,z);
                Line(Brass,crest,crest+new Vector3(.26f*s,.18f,-.16f),.11f,.002f);
            }
            var eye=new Vector3(s*.285f,1.11f,.64f);
            Line(Ink,center+Vector3.forward*.44f,eye,.126f,.072f);
            Oval(Hollow,eye,.139f,.124f,.103f);
            Oval(Light,eye+Vector3.forward*.069f,.099f,.046f,.051f,19*s);
            for(int i=0;i<3;i++)
            {
                var tooth=new Vector3(s*(i+.56f)*.082f,.859f,.772f-.007f*i);
                Line(Bone,tooth,tooth+new Vector3(-.016f*s,-.137f,.04f),.053f,.002f);
            }
            var claw=new Vector3(s*.98f,.75f,.926f);
            Line(shell,new Vector3(s*.52f,.66f,.32f),claw,.162f,.11f);
            Oval(lacquer,claw,.292f,.286f,.29f);
            for(int j=-1;j<=1;j+=2)
            {
                Vector3 a=claw+new Vector3(-s*.13f,j*.179f,.21f);
                Vector3 b=a+new Vector3(-s*.25f,j*-.108f,.216f);
                Line(lacquer,claw,a,.192f,.142f);
                Line(Bone,a,b,.137f,.006f);
                Line(gold,a,Vector3.Lerp(a,b,.17f),.143f,.122f);
            }
        }
        Oval(gold,new Vector3(0,1.4f,0),.132f,.047f,.136f);
        Oval(Light,new Vector3(0,1.438f,0),.094f,.042f,.097f);
        var result=new Mesh{name="그물귀"};
        result.SetVertices(points);result.SetColors(colors);result.SetTriangles(indices,0);
        result.RecalculateNormals();
        result.bounds=new Bounds(Vector3.up,Vector3.one*4.5f);
        result.UploadMeshData(true);
        points.Clear();colors.Clear();indices.Clear();
        return result;
    }
    void Sculpt()
    {
        Vector3 up=Vector3.up;
        for(int j=0;j<20;j++)
        {
            float a=j*Tau/20;
            float end=.07f+.19f*(.5f+.5f*Mathf.Cos(j*7.7f));
            Patch(6,12,j%3==0?Lining:Ink,(u,v)=>{
                float angle=a+(u-.5f)*.37f+.32f*v*v;
                float width=.222f+.096f*Mathf.Sin(v*5.4f)+.019f*Mathf.Sin(u*Mathf.PI)+.256f*v*v;
                Vector3 q=Ring(angle)*width;
                return new Vector3(q.x,Mathf.Lerp(1.043f,end,v)-.076f*v*v*Mathf.Sin(u*3.14f),.78f*q.z-.25f*v*v);
            });
        }
        Oval(Ink,new Vector3(0,.94f,0),.344f,.272f,.246f);
        Oval(Ink,new Vector3(0,1.19f,-.024f),.29f,.323f,.273f);
        // Split ivory river mask, red brows, two ember eyes and a paper charm.
        Patch(40,24,Bone,(u,v)=>{
            float a=(u-.5f)*3.58f,b=(v-.5f)*3.13f;
            float x=Mathf.Sin(a)*Mathf.Cos(b);
            return new Vector3(.238f*x*(.73f+.47f*v),1.17f+.255f*Mathf.Sin(b),
                 .138f+.17f*Mathf.Cos(a)*Mathf.Cos(b)+.026f*Mathf.Pow(1-Mathf.Abs(x),9));
        });
        Oval(Hollow,new Vector3(0,1.053f,.302f),.054f,.018f,.015f);
        for(int s=-1;s<=1;s+=2)
        {
            Oval(Hollow,new Vector3(s*.094f,1.196f,.292f),.082f,.047f,.029f,16*s);
            Oval(Light,new Vector3(s*.09f,1.197f,.319f),.043f,.014f,.014f,16*s);
            Line(Cord,new Vector3(.041f*s,1.257f,.312f),new Vector3(.15f*s,1.313f,.235f),.016f,.006f);
            Line(Cord,new Vector3(.124f*s,1.165f,.291f),new Vector3(.079f*s,1.078f,.297f),.012f,.001f);
            Vector3 horn=new Vector3(.174f*s,1.376f,.053f);
            Line(Brass,horn,horn+new Vector3(s*.079f,.127f,-.033f),.061f,.028f);
            Line(Brass,horn+new Vector3(s*.079f,.127f,-.033f),horn+new Vector3(s*.084f,.225f,-.008f),.029f,.001f);
            for(int j=0;j<6;j++)
            {
                float z=.166f-j*.066f;
                Patch(4,10,j%2==0?Ink:Hollow,(u,v)=>new Vector3(
                    s*(.223f+.061f*Mathf.Sin(v*3)+.044f*v*v),1.302f-v*(.57f+j*.035f),z+(u-.5f)*.087f*(1-v)-.052f*v));
            }
            var elbow=new Vector3(.477f*s,.637f,.04f);
            Line(Lining,new Vector3(.215f*s,.994f,0),elbow,.134f,.157f);
            var hand=new Vector3(.463f*s,.716f,.367f);
            Line(Ink,elbow,hand,.173f,.103f);
            Line(Brass,hand-Vector3.forward*.053f,hand,.113f,.108f);
            Oval(Hollow,hand,.084f,.082f,.099f);
            for(int j=-1;j<=1;j++)
            {
                var root=hand+new Vector3(.037f*j,0,.058f);
                Line(Bone,root,root+new Vector3(.023f*j,-.049f,.132f),.019f,.002f);
            }
            Line(Cord,new Vector3(s*.23f,.99f,.17f),new Vector3(0,.819f,.286f),.034f,.024f);
            Line(Cord,new Vector3(0,.82f,.271f),new Vector3(s*.127f,.434f,.241f),.037f,.011f);
        }
        Oval(Brass,new Vector3(0,.814f,.292f),.086f,.086f,.049f);
        Oval(Light,new Vector3(0,.814f,.343f),.031f,.031f,.011f);
        mesh=new Mesh{name="Drowned mask and river silk"};
        mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals();
        mesh.bounds=new Bounds(Vector3.up*.86f,Vector3.one*3);
        mesh.UploadMeshData(true);
        points.Clear();colors.Clear();indices.Clear();
    }
    GameObject[] actors;
    public void Setup(int count)
    {
        Sculpt();
        actors=new GameObject[count];
        var shader=Resources.Load<Shader>("Drowned");
        for(int i=0;i<count;i++)
        {
            var node=new GameObject("Water spirit "+(i+1));
            node.transform.SetParent(transform,false);
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var material=new Material(shader);
            material.SetFloat("_Seed",i*1.92f);
            node.AddComponent<MeshRenderer>().sharedMaterial=material;
            variants.Add(material);
            actors[i]=node;
        }
    }
    bool netModels;
    public void Sync(Encounter f,bool hidden)
    {
        if(f.Nets!=netModels)
        {
            if(f.Nets && !crab)crab=SculptCrab();
            netModels=f.Nets;
            for(int i=0;i<actors.Length;i++)
            {
                actors[i].GetComponent<MeshFilter>().sharedMesh=f.Nets?crab:mesh;
                variants[i].SetFloat("_Crab",f.Nets?1:0);
            }
        }
        for(int i=0;i<actors.Length;i++)
        {
            var m=i<f.Mobs.Length?f.Mobs[i]:null;
            bool active=!hidden && !(f.Surge && i==0) && m!=null && (m.Hp>0 || m.DeathAge<.42f);
            var obj=actors[i];
            if(active!=obj.activeSelf)obj.SetActive(active);
            if(!active)continue;
            V d=(m.Warning>0?m.Strike:f.Player.Position)-m.Position;
            if(f.Roaming && m.Temperament==Encounter.Temper.Return)d=Encounter.Lairs[i]-m.Position;
            obj.transform.SetPositionAndRotation(Point(m.Position),d.Length<.01f?Quaternion.identity:Quaternion.LookRotation(Point(d)));
            var mat=variants[i];
            mat.SetFloat("_Clock",f.Time);
            mat.SetFloat("_Hurt",Mathf.Clamp01(m.Flash*5));
            mat.SetFloat("_Warn",m.Warning>0?1-m.Warning/f.WindupTime:0);
            mat.SetFloat("_Slash",Mathf.Sin(m.Splash/.26f*Mathf.PI));
            mat.SetFloat("_Fade",m.DeathAge/.42f);
        }
    }
    public void Mirror(bool on){foreach(var m in variants)m.SetFloat("_Mirror",on?1:0);}
    void OnDestroy(){Destroy(crab);Destroy(mesh);foreach(var m in variants)Destroy(m);}
}