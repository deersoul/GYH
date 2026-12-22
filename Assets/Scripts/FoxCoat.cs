using System.Collections.Generic;
using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    Mesh coatMesh;
    Material coatMaterial;
    Texture2D coatGrain;
    readonly Matrix4x4[] coatPose=new Matrix4x4[7];
    static readonly int CoatPoseId=Shader.PropertyToID("_CoatPose");

    // One repeatable, mip-filtered fibre texture. Red varies across individual
    // hairs, green across clumps, blue sets the length and alpha the coverage.
    static Texture2D FoxGrain()
    {
        const int size=256;
        var random=new System.Random(721);
        var pixels=new Color32[size*size];
        var roots=new float[size*8];
        var lengths=new float[size];
        for(int i=0;i<roots.Length;i++)
        {
            roots[i]=(float)random.NextDouble();
            if(i<size)lengths[i]=(float)random.NextDouble();
        }
        for(int y=0;y<size;y++)
        {
            float v=y*(2*Mathf.PI/size);
            int row=(y>>5)*size,other=(row+size)%roots.Length;
            float blend=Mathf.SmoothStep(0,1,(y&31)/32f);
            float drift=.72f*Mathf.Sin(v)+.29f*Mathf.Sin(2*v);
            for(int x=0;x<size;x++)
            {
                float s=x+drift+.51f*Mathf.Sin(v+roots[x/16]*5);
                int i=Mathf.FloorToInt(s);
                int a=i&255,b=(i+1)&255;
                float grain=Mathf.Lerp(Mathf.Lerp(roots[row+a],roots[row+b],s-i),
                    Mathf.Lerp(roots[other+a],roots[other+b],s-i),blend);
                float clumps=Mathf.Lerp(Mathf.Lerp(roots[row+a/8],roots[row+((a+8)&255)/8],(s-i+(i&7))*.125f),
                    Mathf.Lerp(roots[other+a/8],roots[other+((a+8)&255)/8],(s-i+(i&7))*.125f),blend);
                float len=Mathf.Lerp(lengths[i&255],lengths[(i+1)&255],s-i);
                pixels[y*size+x]=new Color32((byte)(grain*255),(byte)(clumps*255),(byte)(len*255),
                    (byte)(255*Mathf.SmoothStep(.04f,1,grain*1.45f)));
            }
        }
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true)
            {name="Fox fibres",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=2};
        tex.SetPixels32(pixels);
        tex.Apply(true,true);
        return tex;
    }

    // Each curved strip represents a small combed tuft. Build once in the
    // corresponding joint's local coordinates, then move all seven in one draw.
    sealed class FoxCoatBuilder
    {
        readonly List<Vector3> points=new List<Vector3>(19000);
        readonly List<Vector3> normals=new List<Vector3>(19000);
        readonly List<Vector4> uv=new List<Vector4>(19000);
        readonly List<Vector2> plume=new List<Vector2>(19000);
        readonly List<int> indices=new List<int>(38000);
        readonly System.Random random=new System.Random(9124);
        float Next(){return (float)random.NextDouble();}
        float Signed(){return 2*Next()-1;}

        void Tuft(int joint,Vector3 root,Vector3 delta,Vector3 normal,float width,float arch,float t=0,float span=0)
        {
            int start=points.Count;
            Vector3 dir=delta.normalized;
            Vector3 across=Vector3.Cross(normal,dir).normalized;
            if(across.sqrMagnitude<.5f)across=Vector3.Cross(dir,Vector3.right).normalized;
            float twist=Signed()*1.08f;
            Vector3 edge=(across*Mathf.Cos(twist)+Vector3.Cross(dir,across)*Mathf.Sin(twist))*width;
            float seed=Next();
            Vector3 bow=normal*arch+across*(Signed()*.27f*width);
            for(int k=0;k<3;k++)
            {
                float v=k*.5f;
                Vector3 p=root+v*delta+4*v*(1-v)*bow;
                for(int s=-1;s<=1;s+=2)
                {
                    points.Add(p+s*edge*(1-.64f*v*v));
                    normals.Add(normal);
                    uv.Add(new Vector4(s,v,joint,seed));
                    plume.Add(new Vector2(t+span*v,width));
                }
                if(k==2)break;
                int n=start+k*2;
                indices.Add(n);indices.Add(n+1);indices.Add(n+2);
                indices.Add(n+2);indices.Add(n+1);indices.Add(n+3);
            }
        }

        void Tails()
        {
            for(int j=0;j<3;j++)
            for(int i=0;i<580;i++)
            {
                float a=i*2.399963f+j*1.2f+.16f*Signed();
                float t=.075f+.82f*Next(),bend=.18f+1.65f*t;
                Vector3 normal=new Vector3(Mathf.Cos(a),Mathf.Sin(a)*Mathf.Cos(bend),Mathf.Sin(a)*Mathf.Sin(bend));
                float span=Mathf.Min(.97f-t,.092f+.128f*Next());
                Vector3 root=World(TuhoArt.Brush(t,a))-normal*.009f;
                Vector3 end=World(TuhoArt.Brush(t+span,a+.16f*Signed()+.09f));
                float length=(.038f+.047f*Next())*Mathf.Sin(Mathf.PI*t);
                end+=normal*length;
                Tuft(j+2,root,end-root,normal,.010f+.017f*Next(),.012f,t,span);
            }
        }

        void Head()
        {
            // The short nap on the crown gives way to long swept cheek ruffs.
            for(int i=0;i<600;i++)
            {
                float a=i*2.399963f,b=Mathf.Asin(Signed());
                Vector3 n=new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Cos(a)*Mathf.Cos(b));
                if(n.z>.3f && (n.y<.69f || n.z>.67f))continue;
                Vector3 p=World(TuhoArt.Skull(a,b));
                Vector3 flow=Vector3.ProjectOnPlane(new Vector3(.15f*Signed(),-.62f,-1),n).normalized;
                Tuft(1,p-n*.004f,flow*(.026f+.023f*Next())+n*(.009f+.007f*Next()),n,.006f+.009f*Next(),.003f);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<225;i++)
                {
                    float h=Signed(),front=Next();
                    Vector3 p=new Vector3(s*(.146f+.026f*Next()-.016f*h*h),-.024f+.091f*h,.114f-.173f*front);
                    Vector3 n=new Vector3(s,.52f*h,1.16f-2*front).normalized;
                    Vector3 d=new Vector3(s*(.055f+.053f*Next()-.017f*h*h),.044f*h-.018f+.012f*Signed(),-.039f-.057f*Next());
                    Tuft(1,p,d,n,.008f+.011f*Next(),.017f);
                }
                for(int i=0;i<85;i++)
                {
                    float x=Signed(),t=Next()*.66f;
                    if(i<45){x*=.78f;t*=.25f;}else x=Mathf.Sign(x)*(.68f+.32f*Mathf.Abs(x));
                    Vector3 root=World(TuhoArt.EarPoint(1,x,t,false));
                    Vector3 d=new Vector3(.012f+x*.013f,.04f+.034f*Next(),-.014f);
                    Tuft(s<0?5:6,root-Vector3.forward*.003f,d,Vector3.forward,.007f+.006f*Next(),.014f);
                }
            }
        }

        void Body()
        {
            for(int i=0;i<460;i++)
            {
                float a=i*2.399963f,z=Signed(),r=Mathf.Sqrt(1-z*z);
                Vector3 n=new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,z);
                Vector3 root=new Vector3(.14f*n.x,.252f+.16f*n.y,.28f*n.z);
                if(root.z>.08f && root.y>.285f)continue;
                Vector3 d=Vector3.ProjectOnPlane(new Vector3(.13f*Signed(),-.46f,-1),n).normalized;
                Tuft(0,root,d*(.056f+.064f*Next())+n*(.028f+.026f*Next()),n,.012f+.009f*Next(),.01f);
            }
            for(int i=0;i<205;i++)
            {
                float x=Signed(),y=Next();
                Vector3 root=new Vector3(x*.129f,.30f-.075f*y,.259f-.076f*x*x+.012f*Signed());
                Vector3 normal=new Vector3(x,-.38f,1).normalized;
                Tuft(0,root,new Vector3(x*.048f+.014f*Signed(),-.094f-.041f*Next()+.029f*x*x,.018f-.034f*y),
                    normal,.009f+.01f*Next(),.018f);
            }
        }

        // Keep the throat clear around the ribbon and bell.
        public Mesh BuildSnow()
        {
            for(int j=0;j<570;j++)
            {
                float a=j*2.399963f,z=Signed(),r=Mathf.Sqrt(1-z*z);
                Vector3 n=new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),z);
                Vector3 p=new Vector3(.164f*n.x,.661f+.164f*n.y,.443f*z-.018f);
                if(p.z>.13f || p.y<.68f)continue;
                Vector3 d=Vector3.ProjectOnPlane(new Vector3(.04f*Signed(),-.54f,-1),n).normalized;
                Tuft(0,p,d*(.045f+.039f*Next())+n*(.013f+.012f*Next()),n,.014f,.006f);
            }
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<90;j++)
            {
                float x=Signed(),u=Next()*.24f+.11f;
                Vector3 p=World(SeolhwaArt.Ear(s,u,x));
                Tuft(s<0?1:6,p,new Vector3(s*(.058f+.035f*Next()),.026f+.039f*x,-.016f),Vector3.forward,.009f,.013f);
            }
            // Slot 5 uses the untinted coat in the shared fur shader.
            for(int j=0;j<240;j++)
            {
                float a=j*2.399963f,u=.02f+.79f*Next();
                Vector3 n=new Vector3(Mathf.Sin(a),Mathf.Cos(a),0);
                Vector3 root=World(SeolhwaArt.Brush(u,a));
                Vector3 tip=World(SeolhwaArt.Brush(Mathf.Min(1,u+.23f+.18f*Next()),a));
                Tuft(5,root,tip-root+n*(.008f+.014f*Next())+Vector3.back*(.009f+.028f*Next()),n,.012f,.012f);
            }
            return FinishCoat("Seolhwa winter coat");
        }

        public Mesh Build()
        {
            Tails();Body();Head();
            return FinishCoat("Fox guard hairs");
        }
        Mesh FinishCoat(string label)
        {
            var mesh=new Mesh{name=label};
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,uv);
            mesh.SetUVs(1,plume);
            mesh.SetTriangles(indices,0);
            mesh.bounds=new Bounds(new Vector3(0,.53f,-.23f),new Vector3(2.9f,2.6f,2.8f));
            mesh.UploadMeshData(true);
            return mesh;
        }
    }

    void CreateFoxCoat()
    {
        coatGrain=FoxGrain();
        foxFur.SetTexture("_Grain",coatGrain);
        coatMaterial=new Material(Resources.Load<Shader>("FoxCoat"));
        coatMaterial.SetTexture("_Grain",coatGrain);
        coatMesh=new FoxCoatBuilder().Build();
        var node=new GameObject("Fox coat"){layer=2};
        node.transform.SetParent(fox,false);
        node.AddComponent<MeshFilter>().sharedMesh=coatMesh;
        var renderer=node.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=coatMaterial;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void PoseCoat(float t,float run)
    {
        Matrix4x4 local=fox.worldToLocalMatrix;
        coatPose[0]=local*foxBody.localToWorldMatrix;
        coatPose[1]=local*foxHead.localToWorldMatrix;
        for(int j=0;j<3;j++)coatPose[j+2]=local*tails[j].localToWorldMatrix;
        for(int j=0;j<2;j++)coatPose[j+5]=local*ears[j].localToWorldMatrix;
        coatMaterial.SetMatrixArray(CoatPoseId,coatPose);
        coatMaterial.SetFloat("_Clock",t);
        coatMaterial.SetFloat("_Run",run);
    }
}
