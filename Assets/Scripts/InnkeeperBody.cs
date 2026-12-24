using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V3=UnityEngine.Vector3;

// Build the rig and its indexed cloth surfaces once. The cloth solver updates a sparse displacement grid.
sealed partial class InnkeeperBody : MonoBehaviour
{
    const float Tau=PI*2;
    static readonly V3 X=V3.right,Y=V3.up,Z=V3.forward;
    enum Cloth { Jade, Wine, Ivory, Brocade, Gold, Cord, Skin, Nail, Stone, Fringe, Digit }
    readonly List<Transform> bones=new List<Transform>();
    readonly List<V3> pivots=new List<V3>();
    readonly List<V3> points=new List<V3>(), uv=new List<V3>();
    readonly List<BoneWeight> weights=new List<BoneWeight>();
    readonly List<int> indices=new List<int>();
    readonly List<Vector2Int> seams=new List<Vector2Int>();
    Mesh mesh;
    Material material;
    int hips,chest;
    readonly int[] upper=new int[2],lower=new int[2],hand=new int[2];
    BoneWeight binding;
    int Joint(string name,V3 at,int parent=-1)
    {
        var node=new GameObject(name).transform;
        node.SetParent(parent<0?transform:bones[parent],false);
        node.localPosition=at-(parent<0?V3.zero:pivots[parent]);
        bones.Add(node);
        pivots.Add(at);
        return bones.Count-1;
    }
    void Bind(int a,int b=0,float mix=0)
    {
        mix=Clamp01(mix);
        binding=new BoneWeight {boneIndex0=a,boneIndex1=b,weight0=1-mix,weight1=mix};
    }
    static float Ease(float a,float b,float t) {return SmoothStep(0,1,InverseLerp(a,b,t));}
    static V3 Ring(float a) {return new V3(Sin(a),0,Cos(a));}
    void Grid(Cloth type,int cols,int rows,Func<float,float,V3> point,bool loop=true,float repeat=1,Sheet panel=default,float from=0,float to=1)
    {
        for(int j=0;j<=rows;j++)
        {
            float v=(float)j/rows;
            if(loop)seams.Add(new Vector2Int(points.Count,points.Count+cols));
            for(int i=0;i<=cols;i++)
            {
                float u=(float)i/cols;
                int k=points.Count;
                points.Add(point(u,v));
                weights.Add(binding);
                lookup.Add(panel.rows==0?rigidMap:panel.Map(u,Lerp(from,to,v)));
                uv.Add(new V3(u*repeat,v,(int)type));
                if(i==0 || j==0)continue;
                indices.Add(k-cols-2); indices.Add(k-cols-1);indices.Add(k);
                indices.Add(k-cols-2); indices.Add(k);indices.Add(k-1);
            }
        }
    }
    void Bead(Cloth type,V3 at,float x,float y,float z,int n=12)
    {
        Grid(type,n,8,(u,v)=>{
            float a=Tau*u,b=(v-.5f)*3.139f;
            return at+new V3(x*Cos(b)*Sin(a),y*Sin(b),z*Cos(b)*Cos(a));
        });
    }
    V3 Skirt(float u,float h)
    {
        float a=(u-.5f)*Tau;
        float gather=.58f*Sin(5*a-2*h)+.32f*Cos(9*a+3*h);
        float fold=Sin(22*a+gather+.88f*h)+.38f*Sin(39*a-1.7f*h);
        float r=.161f+.282f*Sin(1.43f*h)+(.007f+.011f*h)*fold+.018f*gather*h;
        return new V3(Sin(a)*r,1.12f-1.038f*h+h*h*(.013f*gather+.004f*fold),Cos(a)*r*.91f-.023f*h);
    }
    void Dress()
    {
        if(trousers)Baji();
        else SkirtLayers();
        JacketLayers();
    }
    void SkirtLayers()
    {
        Func<float,float,V3> pleat=(u,h)=>{
            Bind(0,hips,Ease(0,.74f,1-h));return Skirt(u,h);
        };
        skirt=Weave(Part.Skirt,12,6,pleat);
        Grid(Cloth.Wine,128,23,(u,v)=>pleat(u,1-v),true,5,skirt,1,0);
        Bind(0);
        Grid(Cloth.Brocade,128,4,(u,v)=>Skirt(u,.968f+.031f*v)+Ring((u-.5f)*Tau)*.0035f,true,8,skirt,.968f,.999f);
        Grid(Cloth.Cord,128,3,(u,v)=>Skirt(u,1)-Y*(.031f*v)-Ring((u-.5f)*Tau)*(.009f*v),true,1,skirt,1,1);
        Grid(Cloth.Gold,128,1,(u,v)=>Skirt(u,.966f+v*.004f)+Ring((u-.5f)*Tau)*.002f,true,1,skirt,.966f,.97f);
        Bind(hips);
        Grid(Cloth.Brocade,72,4,(u,v)=>new V3((.215f-.023f*v)*Sin(u*Tau),1.031f+.083f*v,(.197f-.019f*v)*Cos(u*Tau)),true,3);
    }
    void JacketLayers()
    {
        Grid(Cloth.Jade,72,24,(u,v)=>{
            Bind(hips,chest,Ease(0,.76f,v));
            return Jacket((u-.5f)*Tau,v);
        },true,3);
        Bind(chest);
        foreach(int s in new[]{-1,1})
        {
            Grid(Cloth.Brocade,8,28,(u,v)=>Collar(s,u,v),false);
            Grid(Cloth.Ivory,4,28,(u,v)=>Collar(s,.4f+.54f*u,v)+Ring(s*.69f)*.0025f,false);
            Grid(Cloth.Gold,1,28,(u,v)=>Collar(s,.07f+.034f*u,v)+Ring(s*.67f)*.002f,false);
        }
        Grid(Cloth.Ivory,34,4,(u,v)=>Neck(u,.4f+.54f*v),false);
        if(!trousers)Ribbons();
    }
    static V3 Jacket(float a,float v)
    {
        float gather=.003f*Sin(13*a+v*5)+.002f*Sin(21*a-8*v);
        float width=.176f+.038f*Sin(2.69f*v)-.121f*Ease(.70f,1,v)+gather;
        float depth=.159f+.039f*Sin(PI*v)-.094f*Ease(.66f,1,v)+gather;
        return new V3(width*Sin(a),1.094f+.327f*v+.004f*Sin(a*5)*(1-v)-.019f*Ease(.76f,1,v)*Max(0,Cos(a)),depth*Cos(a)-.018f*v);
    }
    static V3 Neck(float t,float u)
    {
        return Ring(1.51f+t*(Tau-3.02f))*(.082f-.025f*u)-Z*.016f+Y*(1.391f+.038f*u);
    }
    V3 Collar(int s,float u,float v)
    {
        float t=.16f+.84f*v;
        float a=s*(-.46f+1.18f*v+.76f*Ease(.63f,1,v)+(.5f-u)*(.32f+.14f*v));
        V3 p=Jacket(a,t)+Ring(a)*(s>0?.014f:.006f);
        return V3.Lerp(p,Neck(s>0?0:1,u),Ease(.77f,1,v));
    }
    void Ribbons()
    {
        V3 root=new V3(.075f,1.18f,.199f);
        Bind(chest);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            Func<float,float,V3> tail=(u,v)=>{
                float h=v*(i==0?.42f:.33f);
                return root+new V3((u-.5f)*.049f+v*(s*.062f+.021f*Sin(6*v)),-h,
                    .02f-.013f*i+.01f*Sin(u*PI)+.114f*v-.009f*Sin(v*Tau)-i*.035f*v);
            };
            ribbons[i]=Weave(Part.Ribbon,2,7,tail);
            Grid(Cloth.Cord,6,24,tail,false,1,ribbons[i]);
            Grid(Cloth.Cord,5,22,(u,v)=>{
                float a=PI*v;
                return root+new V3(s*(.013f+.092f*Sin(a)),.032f*Sin(a)+(.043f+.014f*Sin(a))*(u-.5f),
                    .017f-.026f*Cos(a)-.016f*Sin(a)+.006f*Sin(PI*u));
            },false);
        }
        Bead(Cloth.Cord,root+Z*.028f,.026f,.025f,.017f);
        Bead(Cloth.Gold,root+Z*.043f,.015f,.015f,.005f);
        Bead(Cloth.Stone,root+Z*.046f,.011f,.011f,.006f);
        V3 hook=new V3(-.073f,1.061f,.183f);
        Bind(hips);
        V3 pendant=hook-Y*.193f+Z*.067f;
        V3 fringe=pendant-Y*.19f+Z*.062f-X*.021f;
        cord=Weave(Part.Cord,1,9,(u,v)=>v<.5f?V3.Lerp(hook,pendant,2*v):V3.Lerp(pendant,fringe,v*2-1));
        Thread(Cloth.Gold,hook,pendant,.003f,.003f,0,.5f);
        rigidMap=cord.Map(0,.5f);
        Bead(Cloth.Gold,pendant,.023f,.024f,.011f,32);
        Bead(Cloth.Stone,pendant+Z*.007f,.018f,.019f,.01f,32);
        // A small granulated rim on the jade setting.
        for(int i=0;i<24;i++)
        {
            float a=i*Tau/24;
            V3 stud=pendant+Z*.0074f+X*(.020f*Sin(a))+Y*(.021f*Cos(a));
            float r=i%6==0?.00175f:.00104f;
            Bead(Cloth.Gold,stud,r,r,r,8);
        }
        Thread(Cloth.Gold,pendant,pendant-Y*.034f+Z*.011f-X*.004f,.004f,.006f,.5f,.59f);
        rigidMap=cord.Map(0,.59f);
        Bead(Cloth.Gold,pendant-Y*.034f+Z*.011f-X*.004f,.013f,.012f,.013f,24);
        Grid(Cloth.Gold,24,4,(u,v)=>pendant-Y*(.036f+.004f*v)+Z*.011f-X*.004f+
            Ring(Tau*u)*(.0134f+.0006f*Sin(v*PI)));
        rigidMap=Vector4.zero;
    }
    // Sweep from the shoulder over a rounded elbow to the sloping baerae and cuff.
    void Arm(int id,int s)
    {
        V3 shoulder=new V3(s*(trousers?.178f:.154f),1.327f,-.012f);
        V3 elbow=new V3(s*(trousers?.293f:.261f),.988f,.055f);
        V3 wrist=new V3(s*.073f,1.032f+s*.027f,.296f+s*.0175f);
        upper[id]=Joint("Shoulder "+s,shoulder,chest);
        lower[id]=Joint("Elbow "+s,elbow,upper[id]);
        hand[id]=Joint("Wrist "+s,wrist,lower[id]);
        V3 d1=(elbow-shoulder).normalized,d2=(wrist-elbow).normalized;
        V3 side=V3.Cross(d1,d2).normalized;
        Func<float,float,V3> sleeve=(u,t)=>{
            float k=Ease(.33f,.72f,t);
            Bind(upper[id],lower[id],k);
            if(t<.21f)Bind(chest,upper[id],Ease(.015f,.21f,t));
            V3 a=V3.LerpUnclamped(shoulder,elbow,(t-.04f)/.51f);
            V3 b=V3.LerpUnclamped(elbow,wrist,(t-.55f)/.45f);
            V3 center=V3.Lerp(a,b,Ease(.39f,.69f,t));
            V3 tangent=V3.Slerp(d1,d2,k);
            V3 down=V3.Cross(tangent,side).normalized;
            float angle=u*Tau;
            float fold=.005f*Cos(7*angle-5*t)+.0038f*Cos(11*angle+3*t)
                +.006f*Sin(t*61+2*Cos(angle))*Sin(PI*t);
            fold*=1-.85f*Ease(.77f,.97f,t);
            float cap=Sqrt(1-Pow(1-Clamp01(t/.21f),2));
            float w=(.103f+.015f*Sin(PI*t)-.045f*Ease(.61f,1,t)+fold)*cap;
            if(trousers)w*=.88f;
            float depth=w+(.026f+.06f*Max(0,Sin(angle)))*k*(1-Ease(.68f,1,t))*(trousers?.54f:1);
            return center+side*(w*Cos(angle))+down*(depth*Sin(angle));
        };
        Sheet arm=sleeves[id]=trousers?default:Weave(Part.Sleeve,6,6,sleeve);
        Grid(Cloth.Jade,36,35,(u,v)=>sleeve(u,1-v*.999f),true,2,arm,1,.001f);
        Grid(Cloth.Brocade,36,6,(u,v)=>sleeve(u,.982f-.113f*v)+
            (side*Cos(u*Tau)+V3.Cross(d2,side)*Sin(u*Tau))*.003f,true,1,arm,.982f,.869f);
        Grid(Cloth.Ivory,36,4,(u,v)=>sleeve(u,1-.06f*v)+
            (side*Cos(u*Tau)+V3.Cross(d2,side)*Sin(u*Tau))*.005f,true,1,arm,1,.94f);
        Grid(Cloth.Gold,36,1,(u,v)=>sleeve(u,.878f-.006f*v)+
            (side*Cos(u*Tau)+V3.Cross(d2,side)*Sin(u*Tau))*.004f,true,1,arm,.878f,.872f);
        Grid(Cloth.Brocade,36,3,(u,v)=>V3.Lerp(sleeve(u,1),wrist-d2*.032f,v));
        MakeHand(id,s,wrist,d2);
    }

    // Rest one hand over the other. Keep the wrist anchored to its own sleeve.
    readonly V3[] palmTips=new V3[2];
    readonly int[] knuckles=new int[10];
    readonly V3[] curlAxes=new V3[10];

    void MakeHand(int id,int s,V3 wrist,V3 forearm)
    {
        bool top=id==1;
        V3 aim=new V3(-s,top?-.13f:.028f,top?.201f:.17f).normalized;
        V3 wide=Quaternion.AngleAxis(s*(top?39:47),aim)*(V3.Cross(aim,Z).normalized*s);
        V3 back=V3.Cross(wide,aim)*s;
        palmTips[id]=wrist+aim*.119f-back*.009f;
        // A smooth heel, arched metacarpals, and a slightly sloping little-finger edge.
        Grid(Cloth.Skin,28,24,(u,v)=>{
            float a=u*Tau,c=Cos(a),n=Sin(a),l=-.078f+.175f*v;
            Bind(lower[id],hand[id],Ease(-.034f,.018f,l));
            float arch=Ease(.002f,.06f,l),cap=Ease(.065f,.103f,l);
            float round=Sqrt(Max(.0001f,1-cap*cap));
            float heel=1-Ease(-.067f,.015f,l);
            float w=(.024f+.0135f*arch+.006f*heel)*(1+.135f*n*n);
            float thick=(.0185f+.005f*heel-.006f*arch)*(1+.11f*c*c);
            float pad=.004f*Pow(Max(0,c),2)*Sin(PI*v);
            float ridge=-.0011f*Cos(c*13.2f)*arch*Max(0,n);
            float blend=Ease(-.045f,.026f,l);
            V3 center=wrist+V3.Lerp(forearm,aim,blend)*l;
            Quaternion turn=Quaternion.Slerp(Quaternion.FromToRotation(aim,forearm),Quaternion.identity,blend);
            return center+aim*(arch*(.004f*c-.007f*c*c))
                +turn*(round*(wide*(w*c)+back*(n*thick-pad+ridge-.003f*c*c)));
        });
        for(int j=0;j<4;j++)
        {
            float x=1.5f-j;
            float along=j==0?.074f:j==1?.078f:j==2?.074f:.066f;
            float len=j==0?.073f:j==1?.08f:j==2?.074f:.059f;
            float r=j==3?.0074f:.0091f-.00032f*j;
            V3 start=wrist+aim*along+wide*(x*.0173f)-back*(.0016f*x*x);
            V3 dir=(aim+wide*((top?.008f:-.01f)*x)-back*(.038f+.018f*j)).normalized;
            Finger(id,j,start,dir,back,len,r,(top?.53f:.71f)+.104f*j);
        }
        // Oppose the thumb across the palm, with a broad base and a short outer joint.
        V3 thumbBase=wrist+aim*.017f+wide*.012f-back*.003f;
        V3 thumb=(aim*.79f+wide*.63f-back*.16f).normalized;
        Finger(id,4,thumbBase,thumb,(wide*.86f+back*.58f).normalized,.078f,.0122f,.68f);
    }

    void Finger(int id,int finger,V3 start,V3 aim,V3 outward,float length,float width,float bend)
    {
        int k=id*5+finger;
        bool thumb=finger==4;
        V3 side=V3.Cross(aim,outward).normalized;
        V3 back=V3.Cross(side,aim);
        curlAxes[k]=side;
        knuckles[k]=Joint("Digit "+k,start,hand[id]);
        // Distribute flexion over the three phalanges, rounding the two joints.
        float joint=thumb?.53f:.45f;
        float first=thumb?.25f:.15f;
        V3 d0=aim*Cos(first*bend)-back*Sin(first*bend);
        V3 d1=aim*Cos(.68f*bend)-back*Sin(.68f*bend);
        V3 d2=aim*Cos(bend)-back*Sin(bend);
        Func<float,float,V3> digit=(u,t)=>{
            Bind(hand[id],knuckles[k],Ease(0,.21f,t));
            float v=Ease(joint-.108f,joint+.108f,t),w=Ease(.64f,.82f,t);
            V3 axis=V3.Lerp(V3.Lerp(d0,d1,v),d2,w).normalized;
            V3 n=V3.Cross(side,axis);
            V3 center=start+length*(d0*t+(d1-d0)*(v*(t-joint))+(d2-d1)*(w*(t-.73f)));
            float cap=Clamp01((t-.886f)/.114f);
            float swelling=.082f*Exp(-Pow((t-joint)*14,2))+.063f*Exp(-Pow((t-.73f)*17,2));
            float root=thumb?.45f+.55f*Ease(0,.27f,t):1;
            float r=width*root*(1-.28f*t+swelling+.075f*Ease(.76f,.89f,t)
                +(thumb?.41f:.04f)*(1-Ease(0,.49f,t)))*Sqrt(Max(.0001f,1-cap*cap));
            return center+r*(side*Sin(u*Tau)+n*(.92f*Cos(u*Tau)));
        };
        Grid(Cloth.Digit,12,19,digit);
        Grid(Cloth.Nail,8,6,(u,v)=>{
            float z=2*u-1;
            float t=.858f+(v-.5f)*.152f*Sqrt(1-.69f*z*z);
            return digit(z*.104f,t)+V3.Cross(side,d2)*.00045f;
        },false);
    }

    public static InnkeeperBody Create(Transform parent,V3 location,bool sister=false)
    {
        var obj=new GameObject(sister?"연이":"주모");
        obj.transform.SetParent(parent,false);
        obj.transform.SetPositionAndRotation(location,Quaternion.Euler(0,sister?-70.56f:109.44f,0));
        var rig=obj.AddComponent<InnkeeperBody>();
        rig.Build();
        if(sister)rig.material.SetFloat("_Sister",1);
        return rig;
    }
    void Build()
    {
        Joint("Root",V3.zero);
        hips=Joint("Waist",Y*.98f,0);
        chest=Joint("Chest",Y*1.103f,hips);
        Dress();
        Arm(0,-1); Arm(1,1);
        mesh=new Mesh{name="Innkeeper hanbok"};
        mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.SetUVs(1,lookup);mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals();
        var normals=mesh.normals;
        foreach(var seam in seams)
            normals[seam.x]=normals[seam.y]=(normals[seam.x]+normals[seam.y]).normalized;
        mesh.normals=normals;
        mesh.boneWeights=weights.ToArray();
        var bind=new Matrix4x4[bones.Count];
        for(int i=0;i<bind.Length;i++)bind[i]=bones[i].worldToLocalMatrix*transform.localToWorldMatrix;
        mesh.bindposes=bind;
        material=new Material(Resources.Load<Shader>("InnkeeperSilk"));
        material.SetTexture("_Silks",Resources.Load<Texture2D>("GuideSilk"));
        var skin=gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh=mesh;skin.bones=bones.ToArray();skin.rootBone=bones[0];
        skin.sharedMaterial=material;
        skin.localBounds=new Bounds(Y*.9f,new V3(1.7f,2.1f,1.9f));
        skin.quality=SkinQuality.Bone2;
        lookup.Clear();lookup.TrimExcess();
        pose=new Matrix4x4[bones.Count];
        lengths=new float[constraints.Count];
        material.SetVectorArray(FabricMotion,offsets);
        if(!trousers)BuildFringe();
        mesh.UploadMeshData(true);
        points.Clear();points.TrimExcess();uv.Clear();uv.TrimExcess();
        weights.Clear();weights.TrimExcess();indices.Clear();indices.TrimExcess();
        Debug.Log("GYH innkeeper "+mesh.vertexCount+" vertices, "+bones.Count+" joints");
    }
    public void WillowOutfit(int style){material.SetFloat("_Willow",style);}
    public void Spirit(float time,float fade)
    {
        material.SetFloat("_Spirit",fade);
        material.SetFloat("_SpiritTime",time);
    }
    public void Mirror(bool state){material.SetFloat("_MirrorPass",state?1:0);}
    public V3 Head {get{return bones[chest].TransformPoint(new V3(0,.487f,.013f));}}
    public float Bow {get{return bow;}}
    public float Reach {get{return gesture;}}
    public float Lean {get;private set;}
    public float Voice {get;private set;}
    float gesture,bow,attention;
    public void Pose(float t,float elapsed,bool talking,bool detail,bool thanks,float dt,bool near,
        float kneel=0,int reaching=-1,V3 touch=default(V3),float blend=0)
    {
        float breath=Sin(t*1.73f)+.22f*Sin(t*3.46f-.63f);
        float shift=Sin(t*.79f+.51f*Sin(t*.44f));
        float f=1-Exp(-9*dt);
        attention=Lerp(attention,talking?1:0,f);
        float speak=talking && !thanks?Ease(.02f,.32f,elapsed)*(1-Ease(3.85f,4.28f,elapsed)):0;
        float beat=.5f+.5f*Sin(4.1f*elapsed+.7f*Sin(elapsed*3.2f));
        float open=detail?1:.26f;
        gesture=Lerp(gesture,open*speak*(.77f+.23f*beat),f);
        bow=Lerp(bow,thanks?Ease(.05f,.5f,elapsed)*(1-Ease(.66f,1.48f,elapsed)):0,f);
        float syllable=(.53f+.35f*Sin(18*elapsed)+.12f*Sin(29*elapsed))*(.74f+.26f*Sin(5.57f*elapsed));
        Voice=Lerp(Voice,speak*syllable,1-Exp(-32*dt));
        float sway=shift*(1-.65f*attention);
        bones[hips].localPosition=pivots[hips]+X*(.014f*sway-.014f*gesture)+Y*(.003f*breath-.012f*bow-.451f*kneel)-Z*(.026f*bow);
        bones[hips].localRotation=Quaternion.Euler(0,1.7f*sway,-.9f*sway);
        Lean=1+.67f*breath+7*bow+gesture*2.3f+6*kneel;
        bones[chest].localRotation=Quaternion.Euler(Lean,-6*gesture+1.6f*Sin(.82f*t),1.9f*sway);
        for(int i=0;i<2;i++)
        {
            int s=2*i-1;
            float lift=i==1?gesture:0;
            bones[upper[i]].localRotation=Quaternion.Euler(-2-.9f*breath-12*lift,0,s*(1.1f+5*lift+.85f*Sin(t*1.19f)));
            bones[lower[i]].localRotation=Quaternion.Euler(2-.66f*breath-22*lift,29*lift,s*1.2f*sway);
            bones[hand[i]].localRotation=Quaternion.Euler(124*Ease(.06f,.96f,lift),-9*lift+1.2f*sway,-4*lift);
            for(int j=0;j<5;j++)
            {
                int k=5*i+j;
                float relax=lift*(j==4?6:14-j*1.6f)-bow*2.5f;
                float motion=(.64f+1.12f*lift)*Sin(t*1.85f+k*.55f);
                bones[knuckles[k]].localRotation=Quaternion.AngleAxis(relax+motion,curlAxes[k]);
            }
        }
        if(reaching>=0 && blend>0)TouchHead(reaching,touch,blend);
        if(!trousers)Simulate(t,dt,near);
    }
    // Solve in world space before cloth integration so the cuff stays on the wrist.
    void TouchHead(int i,V3 target,float blend)
    {
        var a=bones[upper[i]];var b=bones[lower[i]];var c=bones[hand[i]];
        float l=(a.position-b.position).magnitude,r=(b.position-c.position).magnitude;
        V3 dir=(target-a.position).normalized;
        float d=Clamp((target-a.position).magnitude,.08f,l+r-.006f);
        V3 pole=V3.ProjectOnPlane(transform.right*(i==0?-1:1)-transform.up,dir).normalized;
        float along=(l*l-r*r+d*d)/(2*d);
        V3 elbow=dir*along+pole*Sqrt(Max(0,l*l-along*along));
        var upperStart=a.rotation;
        a.rotation=Quaternion.FromToRotation(b.position-a.position,elbow)*a.rotation;
        b.rotation=Quaternion.Slerp(b.rotation,Quaternion.FromToRotation(c.position-b.position,a.position+dir*d-b.position)*b.rotation,blend);
        a.rotation=Quaternion.Slerp(upperStart,a.rotation,blend);
        c.rotation=Quaternion.Slerp(c.rotation,transform.rotation*Quaternion.Euler(5,i==1?59:-59,0),blend);
    }
    void OnDestroy(){ Destroy(fringeMesh);Destroy(material);Destroy(mesh); }
}
