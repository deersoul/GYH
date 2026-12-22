using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    struct MapSite
    {
        public string name;
        public V position;
        public MapSite(string title,V world){name=title;position=world;}
    }

    enum Region { Bank, Willow, Vale, Road, Temple, Beyond, Tribunal, WolhaTown, Garden }
    // The road and temple overlap in world space. Select the active area before projecting.
    Region CurrentRegion=>motor.Garden?Region.Garden:motor.WolhaVillage?Region.WolhaTown:motor.TribunalHall?Region.Tribunal:motor.Beyond?Region.Beyond:motor.Temple?Region.Temple:
        motor.Road?Region.Road:motor.Vale?Region.Vale:motor.Willow?Region.Willow:Region.Bank;

    sealed class Chart
    {
        public readonly string name;
        public readonly V center;
        public readonly float scale;
        public readonly MapSite[] sites;
        public readonly V[][] paths;
        public Chart(string name,float x,float z,float scale,MapSite[] sites,params V[][] paths)
        {
            this.name=name;
            this.center=new V(x,0,z);
            this.scale=scale;
            this.sites=sites;
            this.paths=paths;
        }
        public Vector2 Point(V world)=>MapPaper.center+new Vector2(world.x-center.x,center.z-world.z)*scale;
    }
    static V XZ(float x,float z)=>new V(x,0,z);
    static readonly Chart[] Charts={
        new Chart("나루터와 솔재 숲",13,-44,4.46f,new[]{
            new MapSite("나루터",FerryQuests.Pier),new MapSite("투호장",Tuho.Center),
            new MapSite("주막",FerryQuests.Inn),new MapSite("수련장",Riverbank.PracticeSpot),
            new MapSite("갈대벌",Encounter.Lairs[1]),new MapSite("솔재마을",FerryQuests.Yeoni),
            new MapSite("안개골 입구",MistVale.Gate),new MapSite("낚시터",Angling.Spot)},
            new[]{XZ(0,9),XZ(0,-17),XZ(-2,-28),XZ(0,-40),FerryQuests.Pass,XZ(1,-62),XZ(0,-74),MistVale.Gate},
            new[]{Tuho.Center,FerryQuests.Arrival,XZ(-1,-21),Riverbank.PracticeSpot},
            new[]{XZ(-18,-33),XZ(-2,-36),Encounter.Gate,XZ(38,-36),XZ(58,-40)},
            new[]{XZ(-12,-65),XZ(0,-63),FerryQuests.Yeoni}),
        new Chart("버들마을",0,68,5.38f,new[]{
            new MapSite("산속 사당",Hill.Door),new MapSite("산길",Hill.Boat),
            new MapSite("마을 입구",FerryQuests.Healer),new MapSite("선착장",WillowBank.Landing),
            new MapSite("버들 윗마을",FerryQuests.Survivor),new MapSite("옛 나루터",OldPier.Child)},
            new[]{WillowBank.Landing,XZ(1.8f,47),XZ(0,53),XZ(0,63),XZ(.5f,71),Hill.Door}),
        new Chart("안개골",-6,-164,12,new[]{
            new MapSite("솔재 숲 입구",MistVale.Exit),new MapSite("마을 어귀",MistVale.Elder),
            new MapSite("강가",MistVale.River),new MapSite("서낭당",MistVale.Shrine),
            new MapSite("빈집",Hollow.House),new MapSite("유천역 가는 길",Yucheon.Pass),
            new MapSite("폐사찰 가는 길",Ruins.Trail),new MapSite("월하마을 길",Wolha.Pass)},
            new[]{XZ(-23,-163),Wolha.Pass},
            new[]{MistVale.Exit,XZ(-1,-155),XZ(0,-165),MistVale.Court,MistVale.Shrine},
            new[]{Yucheon.Pass,XZ(-10,-151),XZ(0,-151),XZ(11,-151),XZ(14,-157),MistVale.River},
            new[]{Ruins.Trail,XZ(-15,-151),XZ(-10,-151),MistVale.Elder,XZ(-1,-155)},
            new[]{Ruins.Trail,XZ(-21,-159),XZ(-23,-171),XZ(-22,-176)}),
        new Chart("유천역",0,-255,12.2f,new[]{
            new MapSite("안개골 입구",Yucheon.Exit),new MapSite("동쪽 장승",Yucheon.Totems[1]),
            new MapSite("서쪽 장승",Yucheon.Totems[0]),new MapSite("역참 앞 장승",Yucheon.Totems[2]),
            new MapSite("역참 입구",Yucheon.Gate),
            new MapSite("역참 마당",Yucheon.Ring)},
            new[]{Yucheon.Exit,XZ(1,-248),Yucheon.Gate,Yucheon.Ring,Yucheon.Father},
            new[]{Yucheon.Totems[0],XZ(1,-248),Yucheon.Totems[1]},new[]{Yucheon.Totems[2],Yucheon.Gate}),
        new Chart("폐사찰과 황천 강가",0,-261,9.55f,new[]{
            new MapSite("안개골 입구",Ruins.Exit),new MapSite("제단",Ruins.Altar),
            new MapSite("사찰 마당",Ruins.Court),new MapSite("저승문",Ruins.Door),
            new MapSite("황천 나루",SpiritShore.Mujin)},
            new[]{Ruins.Exit,XZ(.72f,-248),Ruins.Altar,Ruins.Court,Ruins.Door,SpiritShore.Mujin},
            new[]{XZ(-14,-281),XZ(0,-282),XZ(14,-281)}),
        new Chart("이름 없는 마을",0,-348,10.2f,new[]{
            new MapSite("저승 나루",NightRiver.Landing),new MapSite("마을 입구",StillTown.Seoyul),
            new MapSite("장독대",StillTown.Plates[0]),new MapSite("우물가",StillTown.Plates[1]),
            new MapSite("버드나무",StillTown.Plates[2]),new MapSite("마을 끝",StillTown.Square),new MapSite("재판소 문",Tribunal.Gate)},
            new[]{NightRiver.Landing,XZ(0,-342),XZ(.35f,-350),XZ(.22f,-362),StillTown.Square},
            new[]{StillTown.Plates[0],XZ(0,-351),StillTown.Plates[1]}),
        new Chart("저승 재판소",0,-409,16,new[]{
            new MapSite("마을로 가는 문",Tribunal.Exit),new MapSite("기록고 봉인",Tribunal.Seal),
            new MapSite("형벌지기",Tribunal.Arena),new MapSite("판결문",Tribunal.Desk)},
            new[]{Tribunal.Exit,Tribunal.Seal,Tribunal.Arena,Tribunal.Desk}),
        new Chart("월하마을",0,-453,8.6f,new[]{
            new MapSite("안개골 입구",Wolha.Exit),new MapSite("빨랫줄",Wolha.Clues[0]),new MapSite("그네",Wolha.Clues[1]),
            new MapSite("우물",Wolha.Clues[2]),new MapSite("당산나무",Wolha.Tree),new MapSite("옛집 가는 길",DreamGarden.Path)},
            new[]{Wolha.Exit,XZ(0,-456),XZ(0,-462),XZ(0,-466),Wolha.Court,Wolha.Tree},
            new[]{Wolha.Clues[0],XZ(0,-456)},new[]{Wolha.Clues[1],XZ(0,-462)},new[]{Wolha.Clues[2],XZ(0,-466)}),
        new Chart("월하마을 옛집",0,-536,9,new[]{
            new MapSite("월하마을",DreamGarden.Exit),new MapSite("대문",DreamGarden.Memories[0]),
            new MapSite("연못",DreamGarden.Memories[1]),new MapSite("아이의 방",DreamGarden.Memories[2]),new MapSite("매화나무",DreamGarden.Plum),new MapSite("설화의 돌담길",FerryQuests.SnowPath[4])},
            new[]{DreamGarden.Exit,XZ(0,-541),DreamGarden.Court,DreamGarden.Plum},
            new[]{DreamGarden.Memories[1],DreamGarden.Court,DreamGarden.Memories[2]})
    };
    static readonly Rect MapPaper=new Rect(76,106,772,552),MapClose=new Rect(1116,44,88,48);
    static Rect PlaceRow(int i)=>new Rect(882,184+i*51,300,46);
    Rect ChartButton(StoryCanvas s)
    {
        float x=(Screen.safeArea.xMin-s.x0)/s.scale+40;
        float y=(Screen.height-Screen.safeArea.yMax-s.y0)/s.scale+147;
        return new Rect(x+130+Mathf.Max(0,(quests.Coins+"개").Length-3)*13+(quests.Patrolling?137:0),y-23,94,46);
    }
    void ChartIcon(StoryCanvas s)
    {
        Rect area=ChartButton(s);
        area.height-=8;area.y+=4;
        s.Round(area,18,brass);
        s.Round(Inset(area,1),17,new Color32(31,52,60,252),new Color32(7,21,30,255));
        float x=area.x+15,y=area.center.y;
        s.StartBrush();
        for(int i=0;i<3;i++)
        {
            float a=i%2==0?2:-2;
            Vector2 p=new Vector2(x+i*7,y-8+a),q=p+new Vector2(6,-2*a);
            s.Dab(p,q,q+Vector2.up*16,p+Vector2.up*16,i==1?new Color32(184,136,75,255):amber);
        }
        s.EndBrush();
        s.Text(x+42,y,17,"지도",paper,true);
    }

    Rect[] siteCaptions=System.Array.Empty<Rect>();
    bool mapOpen;
    int mapSelection=-1;
    Texture2D terrainInk;
    Region inkRegion;
    bool ChartInput()
    {
        if(!mapOpen && (page!=Page.Play || fight.Finished || portrait || inspectKeeper || ResultOpen || !canvas))return false;
        bool key=Input.GetKeyDown(KeyCode.Tab);
        if(!mapOpen && !key && Input.touchCount==0 && !Input.GetMouseButtonDown(0))return false;
        canvas.Layout(Screen.width,Screen.height);
        if(!mapOpen)
        {
            if(!key && !Pressed(ChartButton(canvas)))return false;
            SetChart(true);
        }
        else if(key || Input.GetKeyDown(KeyCode.Escape) || Pressed(MapClose))
            SetChart(false);
        else
        {
            for(int i=0;i<VisibleSites;i++)
                if(Pressed(PlaceRow(i)))mapSelection=mapSelection==i?-1:i;
            if(Pressed(MapPaper))mapSelection=-1;
        }
        return true;
    }
    int VisibleSites=>CurrentRegion==Region.Garden && !(quests.SilverPin && quests.Snow>=SnowStep.Feed)?5:
        CurrentRegion==Region.Willow && !motor.PaperPath && !motor.BasinFight?5:Charts[(int)CurrentRegion].sites.Length;
    void CaptureChart(Region expected,string file,int selection=-1)
    {
        SetChart(true);
        try
        {
            var chart=Charts[(int)expected];
            if(inkRegion!=expected || !MapPaper.Contains(chart.Point(motor.Position)) || selection>=VisibleSites)
                throw new System.InvalidOperationException("Invalid map for "+expected);
            for(int i=0;i<VisibleSites;i++)
                if(!MapPaper.Contains(chart.Point(chart.sites[i].position)))
                    throw new System.InvalidOperationException("Map site out of bounds "+chart.sites[i].name);
            mapSelection=selection;
            CaptureScene("region-"+file);
            Debug.Log("GYH map: "+expected+" sites="+VisibleSites);
        }
        finally{SetChart(false);}
    }

    void SetChart(bool show)
    {
        OnApplicationFocus(true);
        blockMouse=true;
        mapSelection=-1;
        mapOpen=show;
        if(!show)return;
        if(siteCaptions.Length<VisibleSites)siteCaptions=new Rect[VisibleSites];
        if(terrainInk && inkRegion==CurrentRegion)return;
        if(terrainInk)Destroy(terrainInk);
        inkRegion=CurrentRegion;
        terrainInk=PaintTerrain(inkRegion,Charts[(int)inkRegion]);
    }

    // Atlas pixels are centred on the same X/Z origin as the marker, north at the top.
    static int TerrainType(Region region,float x,float z)
    {
        float d=Mathf.Abs(x);
        switch(region)
        {
            case Region.Bank:
                if(Riverbank.OnGround(x,z))return 1;
                return z>Riverbank.Bank(x)?0:2;
            case Region.Willow:
                if(z<44.5f)return Mathf.Abs(x-WillowBank.Landing.x)<1.65f && z>39.45f?1:0;
                if(z<=59)return d<14.5f?1:0;
                z-=Hill.RoadLength;
                if(z<59.2f)return d<(z<54?3.38f:5.2f)?1:0;
                return z<78.6f && d<(z<62.5f?1.93f:z<72?3.46f:5.52f)?1:2;
            case Region.Vale:
                if(x>16)return 0;
                return x>=-29 && z>=(x< -16?-181:-182.6f) && z<=(x< -16?-148:-145.5f)?1:2;
            case Region.Road:
                return d<14 && z>=-273 && z<=-236?1:2;
            case Region.Garden:return d<DreamGarden.Edge(z) && z>=-562 && z<=-509?1:2;
            case Region.WolhaTown:return d<Wolha.Edge(z) && z>=-481 && z<=-423?1:2;
            case Region.Tribunal:
                return z>=-421 && z<=-395.6f && d<(z> -403?2.88f:8.2f)?1:2;
            case Region.Temple:
                if(z< -284.12f)return 0;
                return z<=-236 && d<(z< -277?17.4f:z< -273?1.92f:12)?1:2;
            default:
                if(z> -330)return z< -324.8f && d<=1.32f?1:0;
                return z>=-371 && d<(z> -341?9.7f:z> -344?2.76f:7.08f)?1:2;
        }
    }
    static Texture2D PaintTerrain(Region area,Chart chart)
    {
        const int w=386,h=276;
        var ink=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        var rows=new Color32[w*h];
        var random=new System.Random(41);
        for(int j=0;j<h;j++)
        for(int i=0;i<w;i++)
        {
            float x=chart.center.x+(2*i+1-w)/chart.scale,z=chart.center.z+(2*j+1-h)/chart.scale;
            int land=TerrainType(area,x,z);
            float n=Mathf.PerlinNoise(i*.023f+13,j*.036f);
            float fleck=Mathf.PerlinNoise(i*.164f,j*.235f)*.19f+(float)random.NextDouble()*.104f;
            Color32 tone;
            if(land==1)
            {
                tone=Color32.Lerp(new Color32(34,62,62,255),new Color32(119,132,101,255),n*.72f+fleck);
                float off=2/ chart.scale;
                if(TerrainType(area,x-off,z)!=1 || TerrainType(area,x+off,z)!=1 ||
                   TerrainType(area,x,z-off)!=1 || TerrainType(area,x,z+off)!=1)
                    tone=new Color32(167,166,120,255);
            }
            else if(land==0)
            {
                float wave=Mathf.Pow(Mathf.PerlinNoise(i*.079f,j*.62f),4);
                tone=Color32.Lerp(new Color32(7,29,47,255),new Color32(58,124,142,255),n*.34f+wave+fleck*.62f);
            }
            else
            {
                float ridge=Mathf.Abs(Mathf.Repeat(n*7,1)-.5f);
                tone=Color32.Lerp(new Color32(9,25,32,255),new Color32(54,93,88,255),
                    n*n+fleck*.78f+(ridge<.047f?.17f:0));
            }
            float fade=Mathf.Min(Mathf.Min(i,w-1-i),Mathf.Min(j,h-1-j));
            rows[j*w+i]=Color32.Lerp(new Color32(6,20,27,255),tone,.38f+.62f*Mathf.Clamp01(fade*.052f));
        }
        ink.SetPixels32(rows);ink.Apply(false,true);
        return ink;
    }

    static void MapPen(StoryCanvas s,Vector2 a,Vector2 b,float width,Color color)
    {
        Vector2 edge=Vector2.Perpendicular(b-a).normalized*(width*.5f);
        s.Dab(a-edge,b-edge,b+edge,a+edge,color);
    }
    static void MapHouse(StoryCanvas s,Vector2 p,float size)
    {
        Vector2 x=Vector2.right*size,y=Vector2.up*size;
        s.Dab(p-x-y*.72f,p+x-y*.72f,p+x+y*.72f,p-x+y*.72f,new Color32(22,31,33,237));
        s.Dab(p-x-y*.72f,p+x-y*.72f,p+x*.73f-y*.076f,p-x*.73f-y*.076f,new Color32(117,125,106,255));
        MapPen(s,p-x*.75f,p+x*.75f,1.35f,new Color32(212,181,122,255));
    }
    static void MapGrove(StoryCanvas s,Vector2 pos,float size)
    {
        var width=Vector2.right*size;
        var basePoint=pos+Vector2.up*size*.71f;
        var top=pos-Vector2.up*size;
        s.Dab(basePoint-width*.67f,top,top,basePoint+width*.67f,new Color32(12,42,40,196));
        s.Dab(basePoint-width*.67f,top,top,basePoint,new Color32(80,124,97,220));
    }
    static void MapHills(StoryCanvas s,Chart chart,Region region)
    {
        for(int i=1;i<236;i++)
        {
            float u=Mathf.Repeat(.61803f*i,1),v=Mathf.Repeat(.31712f*i,1);
            Vector2 p=MapPaper.center+new Vector2((u-.5f)*713,(v-.5f)*491);
            float x=chart.center.x+(p.x-MapPaper.center.x)/chart.scale;
            float z=chart.center.z-(p.y-MapPaper.center.y)/chart.scale;
            if(TerrainType(region,x,z)!=2 || p.x<210 && (p.y<203 || p.y>575))continue;
            float tall=8+Mathf.Repeat(i*3.71f,13);
            Vector2 crest=p-Vector2.up*tall,edge=Vector2.right*tall*1.12f;
            var mist=new Color32(85,134,120,86);
            s.Dab(p-edge,crest,crest,p+edge,new Color32(7,33,34,70));
            MapPen(s,p-edge,crest,1.25f,mist);
            MapPen(s,crest,p+edge,.85f,mist);
            MapPen(s,crest+Vector2.up*4,p-edge*.41f,.7f,mist);
        }
    }
    void DrawAtlas(StoryCanvas s)
    {
        var chart=Charts[(int)inkRegion];
        Color border=new Color32(161,132,82,255),muted=new Color32(173,196,193,255);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.008f,.019f,.035f,.68f));
        Rect frame=new Rect(57,29,1166,650);
        s.Round(frame,21,border);
        s.Round(Inset(frame,1.5f),20,new Color32(17,35,43,255),new Color32(7,18,26,255));
        Diamond(s,92,69,9,amber);
        s.Text(118,67,28,chart.name,paper,false,true);
        if(!Application.isMobilePlatform)s.Text(900,68,16,"Tab   지도 열기 / 닫기",muted);
        s.Round(MapClose,12,brass);s.Round(Inset(MapClose,1),11,inkBlue);
        s.Text(MapClose.center.x,MapClose.center.y,19,"닫기",amber,true);
        s.Box(Inset(MapPaper,-1),border);
        s.Image(terrainInk,MapPaper,Color.white,Color.white);
        s.StartBrush();
        MapHills(s,chart,inkRegion);
        for(int pass=0;pass<2;pass++)
        foreach(var path in chart.paths)
        for(int j=1;j<path.Length;j++)
            MapPen(s,chart.Point(path[j-1]),chart.Point(path[j]),pass==0?7:3,
                pass==0?new Color32(55,50,43,165):new Color32(219,176,107,217));
        if(inkRegion==Region.Bank)
        {
            foreach(V pine in Riverbank.Pines)MapGrove(s,chart.Point(pine),6);
            foreach(V home in Riverbank.Houses)MapHouse(s,chart.Point(home+XZ(home.x<0?-2:2,0)),12);
            MapHouse(s,chart.Point(FerryQuests.RedShrine),8);
            MapHouse(s,chart.Point(FerryQuests.BlueShrine),8);
        }
        if(inkRegion==Region.Willow)
        {
            foreach(V pine in WillowBank.Trees)MapGrove(s,chart.Point(pine),10);
            MapHouse(s,chart.Point(Hill.Door),18);
            foreach(V home in WillowBank.Houses)MapHouse(s,chart.Point(home),16);
            if(VisibleSites>4)
            {
                for(int z=29;z<45;z++)
                    MapPen(s,chart.Point(XZ(OldPier.Center(z),z)),chart.Point(XZ(OldPier.Center(z+1),z+1)),6,amber);
                MapHouse(s,chart.Point(OldPier.Child),22);
            }
        }
        if(inkRegion==Region.Vale)
        {
            for(int i=0;i<37;i++)
            {
                float z=-156-i*.68f;
                MapGrove(s,chart.Point(XZ(-15.4f+1.06f*Mathf.Sin(i*4.41f),z)),8+i%5);
                if(i%2==0)MapGrove(s,chart.Point(XZ(6+.231f*i,-166+.65f*Mathf.Sin(i))),7);
            }
            MapHouse(s,chart.Point(Hollow.House),25);
            MapHouse(s,chart.Point(XZ(5,-154.6f)),23);
            MapHouse(s,chart.Point(XZ(-8,-159.6f)),23);
            MapHouse(s,chart.Point(XZ(10,-160.6f)),23);
        }
        if(inkRegion==Region.Road || inkRegion==Region.Temple)
        {
            for(int sign=-1;sign<=1;sign+=2)
            for(int i=0;i<25;i++)MapGrove(s,chart.Point(XZ(sign*(10+1.01f*Mathf.Sin(i*2.2f)),-237-i*1.36f)),9);
            MapHouse(s,chart.Point(inkRegion==Region.Road?Yucheon.Gate:Ruins.Door),24);
        }
        if(inkRegion==Region.WolhaTown)
        {
            for(int i=0;i<3;i++)for(int sign=-1;sign<=1;sign+=2)
                MapHouse(s,chart.Point(XZ(sign*(i==2?13:10),-456-i*10)),21);
            MapGrove(s,chart.Point(Wolha.Tree),32);
        }
        if(inkRegion==Region.Beyond)
            for(int j=0;j<3;j++)
            for(int sign=-1;sign<=1;sign+=2)
                MapHouse(s,chart.Point(XZ(sign*(j==2?14.68f:11.92f),-349.35f-j*9.36f)),20);
        s.EndBrush();
        // Compass and scale bar in world metres.
        s.Text(121,138,17,"북",paper,true);
        s.Triangle(new Vector2(121,155),new Vector2(108,189),new Vector2(121,181),amber);
        s.Triangle(new Vector2(121,155),new Vector2(134,189),new Vector2(121,181),brass);
        int metres=chart.scale<6?20:10;
        float bar=metres*chart.scale;
        s.Box(new Rect(102,626,bar,2),paper);
        s.Box(new Rect(102,621,2,7),paper);s.Box(new Rect(100+bar,621,2,7),paper);
        s.Text(102+bar*.5f,606,15,metres+" m",paper,true);
        s.Text(888,135,23,"주요 장소",amber,false,true);
        s.Text(1179-s.TextWidth(15,"직선거리"),136,15,"직선거리",muted);
        s.Box(new Rect(883,174,300,1),brass);
        var player=chart.Point(motor.Position);
        float pulse=.5f+.5f*Mathf.Sin(Time.unscaledTime*3.6f);
        for(int j=0;j<VisibleSites;j++)
        {
            MapSite site=chart.sites[j];
            var pt=chart.Point(site.position);
            Rect row=PlaceRow(j);
            bool focus=mapSelection==j;
            Color tone=focus?jade:amber;
            float dy=site.position.z-motor.Position.z,dx=site.position.x-motor.Position.x;
            string distance=Mathf.Sqrt(dx*dx+dy*dy).ToString("0.0")+" m";
            s.Round(row,9,focus?new Color32(37,80,78,255):new Color32(24,43,52,215));
            if(focus)s.Box(new Rect(row.x+1,row.y+8,3,row.height-16),jade);
            s.Text(911,row.center.y,17,(j+1).ToString("00"),tone,true);
            s.Text(940,row.center.y,19,site.name,paper);
            s.Text(1166-s.TextWidth(16,distance),row.center.y,16,distance,focus?jade:muted);
            // Offset the name away from the centre path, keeping its anchor at the real site.
            int side=site.position.x<chart.center.x?-1:1;
            if(inkRegion==Region.Bank)side=(j==0 || j==3 || j==4 || j==5)?1:-1;
            if(inkRegion==Region.Vale)side=j==0 || j==2 || j==3?1:-1;
            if(inkRegion==Region.Beyond)side=j%2==0?-1:1;
            if(inkRegion==Region.Willow)side=j%2==0?1:-1;
            float textWidth=s.TextWidth(17,site.name)+24;
            float reach=inkRegion==Region.Bank && j==1?83:40;
            float mx=pt.x+side*(reach+textWidth*.5f);
            if(mx+textWidth*.5f>MapPaper.xMax-6 || mx-textWidth*.5f<MapPaper.xMin+6)
            {side=-side;mx=pt.x+side*(reach+textWidth*.5f);}
            float my=pt.y+(inkRegion==Region.Bank && j==1?-15:inkRegion==Region.Bank && j==2?10:0);
            // Move only the caption if it covers Soha or the previous labels.
            for(int trial=0;trial<9;trial++)
            {
                float shift=((trial+1)/2)*37*(trial%2==0?1:-1);
                float cy=Mathf.Clamp(my+shift,MapPaper.y+17,MapPaper.yMax-17);
                Rect box=new Rect(mx-textWidth*.5f,cy-15,textWidth,30);
                if(Inset(box,-21).Contains(player))continue;
                bool overlap=false;
                for(int k=0;k<j;k++)if(Inset(box,-4).Overlaps(siteCaptions[k]))overlap=true;
                for(int k=0;k<VisibleSites;k++)if(Inset(box,-9).Contains(chart.Point(chart.sites[k].position)))overlap=true;
                if(!overlap){my=cy;break;}
            }
            s.StartBrush();
            MapPen(s,pt,new Vector2(mx-side*textWidth*.5f,my),1.3f,tone);
            s.EndBrush();
            var caption=siteCaptions[j]=new Rect(mx-textWidth*.5f,my-15,textWidth,30);
            if(focus)s.Round(Inset(caption,-1),9,jade);
            s.Round(caption,8,inkBlue);
            s.Text(mx,my,17,site.name,focus?jade:paper,true);
            Diamond(s,pt.x,pt.y,focus?12+3*pulse:8,inkBlue);
            Diamond(s,pt.x,pt.y,focus?9+3*pulse:5,tone);
        }
        var heading=new Vector2(Mathf.Sin(motor.Facing),-Mathf.Cos(motor.Facing));
        Vector2 normal=Vector2.Perpendicular(heading);
        float r=16+6*pulse;
        s.Round(new Rect(player.x-r,player.y-r,r*2,r*2),r,new Color(.42f,1,.83f,.21f));
        s.Triangle(player+heading*23,player-heading*10+normal*12,player-heading*10-normal*12,inkBlue);
        s.Triangle(player+heading*19,player-heading*7+normal*9,player-heading*7-normal*9,jade);
        s.Round(new Rect(player.x-4,player.y-4,8,8),4,Color.white);
        s.Box(new Rect(883,594,300,1),brass);
        s.Triangle(new Vector2(898,611),new Vector2(889,633),new Vector2(907,633),jade);
        s.Text(919,622,17,"내 위치",jade);
        Diamond(s,1044,623,6,amber);s.Text(1061,622,17,"주요 장소",amber);
    }
}
