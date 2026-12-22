using System.Collections.Generic;
using UnityEngine;

// The barrel, neck and four limbs share their boundary vertices. Subdivide
// the small control cage once at creation; the runtime poses the limbs and neck.
public sealed partial class FerryGame
{
    Mesh snowSkin;
    SkinnedMeshRenderer snowRenderer;
    Transform snowNeck;
    void FitSeolhwaSkin()
    {
        var bones=new Transform[10];
        snowNeck=bones[9]=new GameObject("Seolhwa gaze").transform;
        snowNeck.SetParent(snowBody,false);
        snowNeck.localPosition=new Vector3(0,.764f,.296f);
        bones[0]=snowBody;
        for(int i=0;i<4;i++)
        {
            bones[1+i]=snowLegs[i];
            bones[5+i]=snowFeet[i];
        }
        if(!snowSkin)snowSkin=new DeerCage().Build(bones);
        var skin=snowBody.gameObject.AddComponent<SkinnedMeshRenderer>();
        snowRenderer=skin;
        skin.sharedMesh=snowSkin;
        skin.bones=bones;
        skin.rootBone=snowBody;
        skin.sharedMaterial=snowInk;
        skin.quality=SkinQuality.Bone2;
        skin.localBounds=new Bounds(new Vector3(0,.52f,0),new Vector3(.92f,1.36f,1.95f));
    }

    sealed class DeerCage
    {
        readonly List<Vector3> points=new List<Vector3>();
        List<int> faces=new List<int>();
        int Add(Vector3 p){points.Add(p);return points.Count-1;}
        void Quad(int a,int b,int c,int d)
        {
            faces.Add(a);faces.Add(b);faces.Add(c);faces.Add(d);
        }
        // Cross-sections from the rump to the jaw. The last sections tilt
        // into the neck. Vertices 4..7 on each half turn into the leg roots.
        const int N=16;
        int Ring(float z,float y,float w,float height,float tilt=0,float napeZ=0,float napeY=0)
        {
            int first=points.Count;
            for(int k=0;k<N;k++)
            {
                float a=k*2*Mathf.PI/N,h=height*Mathf.Cos(a);
                float top=Mathf.Max(0,Mathf.Cos(a));
                Add(new Vector3(w*Mathf.Sin(a),y+h*Mathf.Cos(tilt)+top*napeY,
                    z-h*Mathf.Sin(tilt)+top*napeZ));
            }
            return first;
        }
        void Torso(int reach=0)
        {
            Ring(-.484f,.687f,.035f,.052f);
            Ring(-.465f,.678f,.097f,.115f);
            int hip=Ring(-.401f,.667f,.148f,.164f);
            Ring(-.335f,.653f,.177f,.192f);
            Ring(-.244f,.65f,.178f,.19f);
            Ring(-.158f,.656f,.158f,.157f);
            Ring(-.085f,.661f,.151f,.154f);
            Ring(.004f,.657f,.166f,.171f);
            int shoulder=Ring(.081f,.653f,.179f,.187f);
            Ring(.15f,.656f,.184f,.198f);
            Ring(.226f,.664f,.176f,.199f,.08f,-.032f,-.006f);
            int last;
            if(reach==0)
            {
                Ring(.296f,.69f,.15f,.176f,.26f,-.05f,.011f);
                Ring(.329f,.755f,.139f,.141f,.71f,-.022f,.03f);
                Ring(.334f,.823f,.121f,.121f,1.03f,-.005f,.041f);
                Ring(.335f,.921f,.103f,.106f,1.12f);
                Ring(.369f,1.001f,.091f,.095f,1.13f);
                last=Ring(.403f,1.078f,.086f,.088f,1.1f);
            }
            else if(reach==1)
            {
                // A horizontal intermediate pose keeps the throat round as it bends.
                Ring(.303f,.674f,.15f,.17f,.12f);
                Ring(.385f,.686f,.136f,.143f,.11f);
                Ring(.478f,.692f,.118f,.119f,.06f);
                Ring(.573f,.699f,.103f,.106f,.05f);
                Ring(.658f,.708f,.094f,.095f,.13f);
                last=Ring(.742f,.715f,.086f,.088f,.14f);
            }
            else
            {
                Ring(.314f,.648f,.15f,.17f,-.17f);
                Ring(.403f,.601f,.137f,.143f,-.48f);
                Ring(.489f,.533f,.12f,.123f,-.75f);
                Ring(.548f,.449f,.103f,.106f,-1.03f);
                Ring(.588f,.371f,.095f,.095f,-1.1f);
                last=Ring(.623f,.302f,.086f,.088f,-1.12f);
            }
            for(int i=0;i<last;i+=N)
            for(int k=0;k<N;k++)
            {
                bool opening=(i>=hip && i<hip+3*N) || (i>=shoulder && i<shoulder+3*N);
                if(opening && ((k>=4 && k<7) || (k>=9 && k<12)))continue;
                int a=i+k,b=i+(k+1)%N;
                Quad(a,a+N,b+N,b);
            }
            Cap(0,false);Cap(last,true);
            for(int s=-1;s<=1;s+=2)
            {
                Leg(hip,s,true);
                Leg(shoulder,s,false);
            }
        }
        void Cap(int ring,bool forward)
        {
            int mid=Add((points[ring]+points[ring+N/2])*.5f);
            for(int k=0;k<N;k+=2)
            {
                int a=ring+k,b=ring+k+1,c=ring+(k+2)%N;
                if(forward)Quad(c,b,a,mid);else Quad(a,b,c,mid);
            }
        }

        void Leg(int start,int side,bool rear)
        {
            int[] loop=new int[12];
            for(int j=0;j<3;j++)
            {
                loop[j]=start+(3-j)*N+N/2-side*4;
                loop[3+j]=start+N/2-side*(4-j);
                loop[6+j]=start+j*N+N/2-side;
                loop[9+j]=start+3*N+N/2-side*(1+j);
            }
            // The outside rises over the shoulder blade or hip. The inside
            // blends into the belly before narrowing towards the knee.
            if(rear)
            {
                Section(loop,side,.493f,-.271f,.078f,.113f,.055f);
                Section(loop,side,.437f,-.258f,.063f,.085f,.014f);
                Section(loop,side,.393f,-.275f,.045f,.062f);
                Section(loop,side,.329f,-.325f,.028f,.038f);
                Section(loop,side,.304f,-.339f,.029f,.036f);
                Section(loop,side,.28f,-.337f,.025f,.029f);
            }
            else
            {
                Section(loop,side,.491f,.183f,.063f,.085f,.055f);
                Section(loop,side,.445f,.168f,.047f,.058f,.012f);
                Section(loop,side,.383f,.185f,.029f,.038f);
                Section(loop,side,.336f,.198f,.025f,.029f);
                Section(loop,side,.304f,.201f,.03f,.034f);
                Section(loop,side,.278f,.201f,.026f,.028f);
            }
            float z=rear?-.333f:.201f;
            Section(loop,side,.247f,z+.003f,.021f,.023f);
            Section(loop,side,.148f,z+.011f,.0175f,.019f);
            Section(loop,side,.083f,z+.015f,.019f,.02f);
            Section(loop,side,.065f,z+.017f,.023f,.026f);
            Section(loop,side,.049f,z+.025f,.021f,.023f);
            Section(loop,side,.023f,z+.043f,.027f,.028f);
            int sole=Add(new Vector3(side*.101f,.018f,z+.043f));
            for(int j=0;j<12;j+=2)
            {
                int a=loop[j],b=loop[j+1],c=loop[(j+2)%12];
                if(side>0)Quad(c,b,a,sole);else Quad(a,b,c,sole);
            }
        }
        void Section(int[] loop,int side,float y,float z,float w,float depth,float rise=0)
        {
            int first=points.Count;
            for(int j=0;j<12;j++)
            {
                float a=(j+1.5f)*Mathf.PI/6,x=Mathf.Sin(a);
                Add(new Vector3(side*(.101f+w*x),y+rise*x,z+depth*Mathf.Cos(a)));
            }
            for(int j=0;j<12;j++)
            {
                int k=(j+1)%12;
                if(side>0)Quad(loop[j],first+j,first+k,loop[k]);
                else Quad(loop[k],first+k,first+j,loop[j]);
            }
            for(int j=0;j<12;j++)loop[j]=first+j;
        }

        // Catmull-Clark refinement on closed quads. Share each edge point
        // between both faces, including the underside between the legs.
        void Refine()
        {
            int count=points.Count;
            var old=faces;
            faces=new List<int>(old.Count*4);
            var edges=new Dictionary<int,int>(old.Count/2);
            var sum=new Vector3[count];
            var degree=new int[count];
            int[] split=new int[4];
            for(int f=0;f<old.Count;f+=4)
            {
                Vector3 center=(points[old[f]]+points[old[f+1]]+points[old[f+2]]+points[old[f+3]])*.25f;
                int mid=Add(center);
                for(int j=0;j<4;j++)
                {
                    int a=old[f+j],b=old[f+(j+1)%4];
                    int key=Mathf.Min(a,b)*count+Mathf.Max(a,b);
                    if(!edges.TryGetValue(key,out int e))
                    {
                        e=Add((points[a]+points[b]+center)*.25f);
                        edges.Add(key,e);
                    }
                    else points[e]+=center*.25f;
                    split[j]=e;
                    degree[a]++;
                    sum[a]+=points[b]+center;
                }
                for(int j=0;j<4;j++)Quad(old[f+j],split[j],mid,split[(j+3)%4]);
            }
            for(int i=0;i<count;i++)
            {
                int n=degree[i];
                if(n>0)points[i]=points[i]*(1-2f/n)+sum[i]/(n*n);
            }
        }

        static BoneWeight Weight(Vector3 p)
        {
            float neck=EaseFox(.742f,.988f,p.y)*EaseFox(.141f,.248f,p.z);
            if(neck>0)return new BoneWeight{boneIndex0=neck>.5f?9:0,boneIndex1=neck>.5f?0:9,
                weight0=Mathf.Max(neck,1-neck),weight1=Mathf.Min(neck,1-neck)};
            bool rear=p.z<-.04f;
            int upper=1+(rear?2:0)+(p.x>0?1:0);
            bool low=p.y<.39f;
            float flank=EaseFox(.008f,.079f,Mathf.Abs(p.x))
                *(1-EaseFox(.076f,.186f,Mathf.Abs(p.z-(rear?-.278f:.193f))));
            float t=low?1-EaseFox(.251f,.349f,p.y):
                (1-EaseFox(.39f,.687f,p.y))*Mathf.Lerp(1,flank,EaseFox(.39f,.49f,p.y));
            int a=low?upper:0,b=low?upper+4:upper;
            return new BoneWeight{boneIndex0=t>.5f?b:a,boneIndex1=t>.5f?a:b,
                weight0=Mathf.Max(t,1-t),weight1=Mathf.Min(t,1-t)};
        }
        public Mesh Build(Transform[] bones)
        {
            Torso();
            Refine();Refine();
            var indices=new List<int>(faces.Count*3/2);
            for(int f=0;f<faces.Count;f+=4)
            {
                indices.Add(faces[f]);indices.Add(faces[f+1]);indices.Add(faces[f+2]);
                indices.Add(faces[f]);indices.Add(faces[f+2]);indices.Add(faces[f+3]);
            }
            var bind=new Matrix4x4[bones.Length];
            for(int j=0;j<bones.Length;j++)bind[j]=bones[j].worldToLocalMatrix*bones[0].localToWorldMatrix;
            var weights=new BoneWeight[points.Count];
            var uv=new List<Vector3>(points.Count);
            var tint=new Color32[points.Count];
            for(int i=0;i<points.Count;i++)
            {
                weights[i]=Weight(points[i]);
                uv.Add(new Vector3(0,0,7));
                tint[i]=new Color32(255,247,236,255);
            }
            var mesh=new Mesh{name="Seolhwa seamless coat"};
            mesh.SetVertices(points);mesh.SetTriangles(indices,0);
            mesh.SetUVs(0,uv);mesh.SetUVs(1,points);mesh.colors32=tint;
            mesh.RecalculateNormals();
            mesh.bindposes=bind;mesh.boneWeights=weights;
            // Corresponding rings share indices across poses. Bake deltas once.
            var restNormals=mesh.normals;
            for(int pose=1;pose<=2;pose++)
            {
                var reach=new DeerCage();
                reach.Torso(pose);
                reach.Refine();reach.Refine();
                var delta=reach.points.ToArray();
                var normals=new Vector3[delta.Length];
                for(int f=0;f<indices.Count;f+=3)
                {
                    int a=indices[f],b=indices[f+1],c=indices[f+2];
                    var n=Vector3.Cross(delta[b]-delta[a],delta[c]-delta[a]);
                    normals[a]+=n;normals[b]+=n;normals[c]+=n;
                }
                for(int i=0;i<delta.Length;i++)
                {
                    delta[i]-=points[i];
                    normals[i]=normals[i].normalized-restNormals[i];
                }
                mesh.AddBlendShapeFrame("Graze",pose*50,delta,normals,null);
            }
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
