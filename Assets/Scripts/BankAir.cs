using UnityEngine;
using GYH;
using System.Collections.Generic;

public sealed partial class FerryGame
{
    Texture2D pineSpray;
    // A single mipmapped coverage map for all the small shoots in a pine fan.
    // Bake it once so the fragment shader only has to sample it.
    static Texture2D PineCoverage()
    {
        const int size=192;
        var pixels=new Color32[size*size];
        var seed=new System.Random(725);
        float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)seed.NextDouble());
        void Stroke(Vector2 start,Vector2 end,float width,byte value)
        {
            int steps=Mathf.CeilToInt((end-start).magnitude*1.4f);
            for(int step=0;step<=steps;step++)
            {
                float t=step/(float)Mathf.Max(1,steps);
                Vector2 p=Vector2.Lerp(start,end,t);
                float radius=width*(1-t*.7f);
                int x=Mathf.RoundToInt(p.x),y=Mathf.RoundToInt(p.y);
                int r=Mathf.FloorToInt(radius);
                for(int v=y-r;v<=y+r;v++)for(int u=x-r;u<=x+r;u++)
                {
                    if(u<0 || v<0 || u>=size || v>=size)continue;
                    pixels[v*size+u]=new Color32(value,value,value,255);
                }
            }
        }
        for(int j=-5;j<=5;j++)
        {
            Vector2 root=new Vector2(96,2);
            Vector2 end=new Vector2(96+14*j,151-2.2f*j*j+Rand(-12,12));
            Vector2 axis=(end-root).normalized;
            Vector2 side=new Vector2(axis.y,-axis.x);
            Stroke(root,end,2.8f,71);
            for(int k=0;k<13;k++)
            {
                Vector2 a=Vector2.Lerp(root,end,.13f+k*.072f);
                Vector2 b=a+axis*Rand(8,18)+side*(k%2==0?1:-1)*Rand(3,16);
                Stroke(a,b,1.43f,96);
                for(int i=0;i<27;i++)
                {
                    float angle=Rand(-1.3f,1.3f);
                    Vector2 needle=axis*Mathf.Cos(angle)+side*Mathf.Sin(angle);
                    Stroke(b,b+needle*Rand(7,23),1.1f,(byte)Rand(85,251));
                }
            }
        }
        var spray=new Texture2D(size,size,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        spray.SetPixels32(pixels);spray.Apply(true,true);
        return spray;
    }
    Mesh riverAir;
    Material airLight;
    GameObject bankAir;
    // One transparent batch for depth-tested lantern halos, drifting mist and fireflies.
    void PrepareBankAir()
    {
        pineSpray=PineCoverage();
        ink.SetTexture("_Needles",pineSpray);
        var pos=new List<Vector3>();
        var cards=new List<Vector4>();
        var keys=new List<Vector2>();
        var faces=new List<int>();
        var random=new System.Random(3361);
        float Range(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)random.NextDouble());
        void Add(float x,float y,float z,float w,float h,int type)
        {
            int first=pos.Count;
            float phase=Range(0,56);
            for(int i=0;i<4;i++)
            {
                pos.Add(new Vector3(x,y,z));
                cards.Add(new Vector4(i%2==0?-1:1,i<2?-1:1,w,h));
                keys.Add(new Vector2(type,phase));
            }
            faces.Add(first);faces.Add(first+1);faces.Add(first+2);
            faces.Add(first+1);faces.Add(first+2);faces.Add(first+3);
        }
        foreach(V lamp in Riverbank.Lamps)
            if(lamp.z> -51)Add(lamp.x-.35f,2.07f,lamp.z,1.12f,1.26f,0);
        for(int side=-1;side<=1;side+=2)
        for(int j=-1;j<=1;j++)Add(side*6.92f,1.33f,j*8,.91f,1.08f,0);
        void Windows(float x,float z,int sign)
        {
            for(int i=0;i<4;i++)
            {
                float at=z-3.66f+i*1.83f;
                if(i%2==0)Add(x+sign*(z>=-22?.837f:.64f),1.93f,at+(z>=-22?.282f:.1f),1.15f,1.23f,0);
                if(i!=1 || z< -22)Add(x+sign*.22f,1.38f,at+.91f,1.72f,1.64f,1);
            }
        }
        Windows(-7.61f,4.85f,1);Windows(9.1f,-8.3f,-1);
        foreach(V h in Riverbank.Houses)if(h.z> -50)Windows(h.x,h.z,h.x<0?1:-1);
        for(int i=0;i<40;i++)
        {
            float z=Range(-10,29);
            float x=(i%2==0?1:-1)*Range(z<13?12:2,35);
            Add(x,Range(-.55f,.16f),z,Range(5,11),Range(.56f,1.72f),2);
        }
        for(int i=0;i<15;i++)Add(Range(-25,25),.41f,Range(-49,-27),Range(4,9),Range(.6f,1.3f),2);
        for(int i=0;i<188;i++)
        {
            float z=Range(-34,11);
            float x=(i%2==0?-1:1)*Range(z< -10?2.8f:5.8f,z< -10?16:11);
            float r=Range(.042f,.103f);
            Add(x,Range(.39f,3.95f),z,r,r,3);
        }
        riverAir=new Mesh{name="강안개와 반딧불"};
        riverAir.SetVertices(pos);riverAir.SetUVs(0,cards);riverAir.SetUVs(1,keys);riverAir.SetTriangles(faces,0);
        riverAir.bounds=new Bounds(new Vector3(0,1,-10),new Vector3(106,16,100));
        riverAir.UploadMeshData(true);
        airLight=new Material(Resources.Load<Shader>("BankAir"));
        bankAir=new GameObject("Moonlit air"){layer=2};
        bankAir.transform.SetParent(transform,false);
        bankAir.AddComponent<MeshFilter>().sharedMesh=riverAir;
        bankAir.AddComponent<MeshRenderer>().sharedMaterial=airLight;
    }
    void SyncBankAir()
    {
        bool visible=!motor.Vale && !motor.Willow && motor.Position.z> -62 && motor.Position.z<33 && !AtFishery;
        if(bankAir.activeSelf!=visible)bankAir.SetActive(visible);
        if(visible)airLight.SetFloat("_Breeze",smokeTest?previewClock:Time.time);
    }
}
