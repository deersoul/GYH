using UnityEngine;
using System.Collections.Generic;

// The painted originals supply the silk pattern. Separate strips carry the silk
// and fine hair over clean plates, so neither the face nor the horizon bends.
sealed class OpeningBreeze
{
    readonly Texture2D title,story;
    readonly Mesh front,back;
    public OpeningBreeze()
    {
        title=Resources.Load<Texture2D>("Prologue/TitleBank");
        story=Resources.Load<Texture2D>("Prologue/CrossingBank");
        if(!title || !story)throw new System.Exception("Missing river bank");
        front=new Layers().Build(false);
        back=new Layers().Build(true);
    }
    public void Dispose()
    {
        Object.Destroy(front);
        Object.Destroy(back);
    }
    public void Bind(Material mat,bool crossing)
    {
        mat.SetTexture("_Clear",crossing?story:title);
    }
    public void Draw(Material mat,bool crossing)
    {
        var layers=crossing?back:front;
        mat.SetPass(2);
        Graphics.DrawMeshNow(layers,Matrix4x4.identity,0);
        mat.SetPass(3);
        Graphics.DrawMeshNow(layers,Matrix4x4.identity,1);
    }
    sealed class Layers
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector4> data=new List<Vector4>();
        readonly List<int> strips=new List<int>(),lights=new List<int>();

        void Join(List<int> dst)
        {
            int j=vertices.Count-4;
            dst.Add(j);dst.Add(j+1);dst.Add(j+2);
            dst.Add(j+2);dst.Add(j+1);dst.Add(j+3);
        }
        void Flame(float x,float y,float scale,float seed)
        {
            for(int i=0;i<4;i++)
            {
                vertices.Add(new Vector3(x,y,scale));
                data.Add(new Vector4((i<2?-102:102),(i%2==0?-124:84),seed,0));
            }
            Join(lights);
        }
        // Sections follow the folds. A third coordinate supplies half-width.
        void Silk(float lag,bool vertical,params Vector3[] rows)
        {
            for(int i=0;i<rows.Length;i++)
            {
                Vector3 c=rows[i];
                float u=i/(rows.Length-1f);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    float w=sign*c.z;
                    float depth=11*Mathf.Sin(5*u+lag)*u+w*.19f;
                    vertices.Add(new Vector3(c.x+(vertical?w:0),c.y+(vertical?0:w),depth));
                    data.Add(new Vector4(u,sign,vertical?2:1,lag));
                }
                if(i>0)Join(strips);
            }
        }
        void Hair(float width,float phase,params Vector2[] path)
        {
            const int steps=7;
            int end=path.Length-1;
            for(int k=0;k<=end*steps;k++)
            {
                int i=Mathf.Min(k/steps,end-1);
                float v=k/(float)steps-i,u=k/(float)(end*steps);
                Vector2 a=path[Mathf.Max(0,i-1)],b=path[i],c=path[i+1],d=path[Mathf.Min(i+2,end)];
                Vector2 e=2*a-5*b+4*c-d,f=-a+3*b-3*c+d;
                Vector2 p=b+.5f*v*((c-a)+v*(e+v*f));
                Vector2 tang=(c-a+v*(2*e+3*v*f)).normalized;
                Vector2 side=new Vector2(-tang.y,tang.x)*(width*(1-.74f*u)+.58f);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Vector2 q=p+side*sign;
                    vertices.Add(new Vector3(q.x,q.y,u*9*Mathf.Sin(phase+u*6)));
                    data.Add(new Vector4(u,sign,-width,phase));
                }
                if(k>0)Join(strips);
            }
        }
        public Mesh Build(bool crossing)
        {
            if(crossing)
            {
                Silk(.4f,false,new(1420,550,7),new(1440,552,11),new(1462,553,12),new(1483,555,14),
                    new(1502,573,20),new(1520,586,23),new(1542,605,19),new(1559,616,16),new(1580,615,25),
                    new(1600,615,27),new(1620,614,26),new(1640,615,11),new(1655,623,12),new(1667,637,8));
                Silk(.8f,false,new(1426,560,7),new(1442,570,14),new(1463,578,13),new(1482,587,10),
                    new(1500,593,12),new(1520,598,15),new(1540,606,13),new(1556,614,8));
                Silk(1.4f,true,new(1405,556,12),new(1410,578,15),new(1415,603,19),new(1422,621,23),
                    new(1451,644,35),new(1480,665,34),new(1498,679,35),new(1535,691,49),
                    new(1574,704,25),new(1592,719,23),new(1607,732,22),new(1616,747,13));
                Hair(1.6f,.3f,new(1346,317),new(1332,331),new(1321,356),new(1307,370),new(1284,373),new(1264,393),new(1269,416));
                Hair(1.15f,.68f,new(1338,327),new(1328,352),new(1314,378),new(1296,386),new(1271,382),new(1252,395));
                Hair(.65f,.98f,new(1343,325),new(1324,367),new(1310,390),new(1289,399),new(1276,415));
                Hair(.64f,1.33f,new(1336,341),new(1328,365),new(1318,372),new(1307,389),new(1307,406));
                Hair(.78f,2.3f,new(1336,353),new(1333,376),new(1337,388),new(1330,405),new(1336,420));
                Flame(313,554,.74f,3.4f);Flame(462,636,1.06f,.9f);
                Flame(668,483,.43f,6.1f);Flame(1069,469,.36f,8.2f);Flame(1582,546,.61f,4.8f);
            }
            else
            {
                Silk(0,false,new(1485,493,8),new(1503,483,14),new(1525,479,22),new(1549,478,23),
                    new(1572,466,19),new(1588,448,17),new(1601,425,23),new(1616,412,23),
                    new(1641,405,29),new(1662,397,31),new(1672,394,30));
                Silk(.7f,false,new(1489,505,9),new(1507,517,19),new(1531,527,17),new(1557,535,18),
                    new(1581,537,25),new(1604,550,34),new(1628,566,43),new(1650,575,37),new(1672,581,34));
                Silk(1.9f,true,new(1485,509,10),new(1490,534,13),new(1497,563,17),new(1503,589,19),
                    new(1514,616,28),new(1531,640,32),new(1552,661,31),new(1586,680,47),new(1627,698,27),new(1643,716,8));
                Hair(2,.1f,new(1316,151),new(1293,166),new(1272,195),new(1255,242),new(1223,265),
                    new(1193,258),new(1160,239),new(1128,246),new(1107,267),new(1119,281));
                Hair(.88f,.51f,new(1307,154),new(1273,179),new(1259,210),new(1238,227),new(1207,225),new(1182,234));
                Hair(.76f,1.26f,new(1303,157),new(1275,181),new(1244,195),new(1230,220),new(1204,232),new(1184,226));
                Hair(.99f,.88f,new(1298,168),new(1281,200),new(1272,242),new(1248,264),new(1212,271),new(1179,262),new(1147,278));
                Hair(.61f,1.48f,new(1303,159),new(1277,197),new(1271,236),new(1259,268),new(1223,292),new(1193,285));
                Hair(.73f,2.76f,new(1356,239),new(1350,267),new(1356,295),new(1341,324),new(1316,333));
                Flame(624,495,.95f,.3f);Flame(756,447,.67f,2.8f);Flame(654,439,.42f,5.1f);
            }
            var mesh=new Mesh{name=crossing?"River wind":"Pier wind",subMeshCount=2};
            mesh.SetVertices(vertices);mesh.SetUVs(0,data);
            mesh.SetTriangles(strips,0);mesh.SetTriangles(lights,1);
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
