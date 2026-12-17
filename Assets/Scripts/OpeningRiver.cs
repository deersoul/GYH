using System.Collections.Generic;
using UnityEngine;

// All registration points are in the original 1672 x 941 painted view.
sealed class OpeningRiver
{
    readonly Material river;
    readonly Mesh ferry;
    readonly OpeningBreeze breeze;
    readonly Texture2D title,bank;
    public OpeningRiver()
    {
        title=Resources.Load<Texture2D>("Prologue/Soha");
        bank=Resources.Load<Texture2D>("Prologue/StillWater");
        var paint=Resources.Load<Texture2D>("Prologue/Crossing");
        if(!title || !bank || !paint)throw new System.Exception("Missing opening illustration");
        river=new Material(Resources.Load<Shader>("OpeningRiver"));
        river.SetTexture("_Paint",paint);
        ferry=MakeFerry();
        breeze=new OpeningBreeze();
    }
    public void Dispose()
    {
        breeze.Dispose();
        Object.Destroy(ferry);
        Object.Destroy(river);
    }

    // A displacement hull with two curved gunwales, open rails, thatch and a
    // suspended lantern. Project the original brushwork onto the visible faces.
    static Mesh MakeFerry()
    {
        var vertices=new List<Vector3>();
        var uv=new List<Vector2>();
        var triangles=new List<int>();
        void Add(float x,float y,float depth)
        {
            vertices.Add(new Vector3(x-830,y-592-depth*.12f,depth));
            uv.Add(new Vector2(x/1672,1-y/941));
        }
        void Join()
        {
            int j=vertices.Count-4;
            triangles.Add(j);triangles.Add(j+1);triangles.Add(j+2);
            triangles.Add(j+2);triangles.Add(j+1);triangles.Add(j+3);
        }
        void Panel(float x,float y,float right,float bottom,float depth)
        {
            Add(x,y,depth);Add(x,bottom,depth);
            Add(right,y,depth);Add(right,bottom,depth);Join();
        }
        Panel(751,527,966,532,-35);
        Panel(762,468,768,548,-35);
        Panel(916,466,922,550,-35);
        for(int i=0;i<4;i++)Panel(791+34*i,530,795+34*i,550,-35);
        // Visible inner deck and curved near side, from stern to prow.
        float[,] sections={
            {584,517,518,519,0},{599,517,532,544,6},{608,528,534,562,14},
            {622,531,537,578,22},{644,533,542,588,32},{681,538,548,592,40},
            {742,544,554,594,45},{815,545,559,594,49},{885,544,559,592,48},
            {959,543,557,589,44},{1003,539,551,585,35},{1042,533,545,578,21},
            {1051,534,542,568,13},{1066,534,539,545,5},{1072,528,531,535,1},{1077,527,528,528,0}};
        for(int band=0;band<2;band++)
        for(int i=0;i<sections.GetLength(0);i++)
        {
            float x=sections[i,0],z=sections[i,4];
            Add(x,sections[i,1+band],band==0?-z:z);
            Add(x,sections[i,2+band],band==0?z:.75f*z);
            if(i>0)Join();
        }
        Panel(815,466,822,559,42);
        Panel(961,460,968,556,39);
        Panel(818,544,962,549,41);
        for(int i=0;i<4;i++)Panel(850+39*i,533,854+39*i,558,42);
        Panel(956,455,1010,460,23);
        Panel(999,458,1004,471,23);
        Panel(999,500,1004,521,23);
        for(int j=0;j<=10;j++)
        {
            float a=(j-5)*.099f*Mathf.PI;
            float h=16*Mathf.Cos(a*.55f);
            Add(1001+11*Mathf.Sin(a),486-h,23+8*Mathf.Cos(a));
            Add(1001+11*Mathf.Sin(a),486+h,23+8*Mathf.Cos(a));
            if(j>0)Join();
        }
        // Roof ridge, eaves and the fringe at the front.
        float[,] roof={{736,473,475},{754,456,472},{775,443,471},{799,445,473},
            {848,446,472},{906,446,471},{955,445,470},{981,469,471}};
        for(int i=0;i<roof.GetLength(0);i++)
        {
            Add(roof[i,0],roof[i,1],-12);
            Add(roof[i,0],roof[i,2],54);
            if(i>0)Join();
        }
        for(int j=0;j<18;j++)
        {
            float x=751+j*12;
            Add(x,469,54);Add(x-3,475+(j*7)%10,55);
            Add(x+4,469,54);Add(x-2,475+(j*7)%10,55);Join();
        }
        var mesh=new Mesh {name="Night ferry"};
        mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
        mesh.UploadMeshData(true);
        return mesh;
    }

    public static Vector4 Passage(float time)
    {
        // Slow as the boat approaches the pier. Never wrap back while reading.
        float approach=1-Mathf.Exp(-time*.063f);
        return new Vector4(471+478*approach,566+29*approach+1.45f*Mathf.Sin(time*2.21f)
            +.65f*Mathf.Sin(time*3.34f),.81f+.17f*approach,1-approach);
    }
    public void Draw(Rect r,bool story,float time)
    {
        river.mainTexture=story?bank:title;
        river.SetVector("_Frame",new Vector4(r.x,r.y,r.width,r.height));
        river.SetVector("_Boat",Passage(time));
        river.SetFloat("_Seconds",time);
        river.SetFloat("_Crossing",story?1:0);
        breeze.Bind(river,story);
        river.SetPass(0);
        GL.Begin(GL.QUADS);
        GL.TexCoord2(0,1);GL.Vertex3(r.xMin,r.yMin,0);
        GL.TexCoord2(0,0);GL.Vertex3(r.xMin,r.yMax,0);
        GL.TexCoord2(1,0);GL.Vertex3(r.xMax,r.yMax,0);
        GL.TexCoord2(1,1);GL.Vertex3(r.xMax,r.yMin,0);
        GL.End();
        breeze.Draw(river,story);
        if(!story)return;
        river.SetPass(1);
        Graphics.DrawMeshNow(ferry,Matrix4x4.identity);
    }
}
