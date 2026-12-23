using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    // Cached landscape. The walkable footprint uses the same unit scale as the live markers.
    static Texture2D PaintTerrain(Region area,Chart chart)
    {
        const int w=772,h=552;
        var ink=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[w*h];
        var random=new System.Random(91+(int)area);
        var mask=new byte[w*h];
        for(int j=0;j<h;j++)
        for(int i=0;i<w;i++)
            mask[j*w+i]=(byte)TerrainType(area,chart.center.x+(i+.5f-w*.5f)/chart.scale,
                chart.center.z+(j+.5f-h*.5f)/chart.scale);

        // Irregular overlapping ridges. Stamp the profile once per column, then wash in mist.
        var ranges=new float[w*8];
        for(int k=0;k<8;k++)
        for(int i=0;i<w;i++)
        {
            float v=41.4f*k+7;
            ranges[k*w+i]=k*84-43+Mathf.PerlinNoise(i*.009f,v)*102+
                Mathf.PerlinNoise(i*.041f,v)*28+Mathf.PerlinNoise(i*.14f,v)*8;
        }
        Color32 shade=new Color32(10,30,40,255), stone=new Color32(121,159,145,255);
        Color32 moss=new Color32(44,74,63,255),sand=new Color32(196,178,127,255);
        Color32 sea=new Color32(11,43,60,255),foam=new Color32(114,194,190,255);
        for(int j=0;j<h;j++)
        for(int i=0;i<w;i++)
        {
            int n=j*w+i,kind=mask[n];
            float grain=(float)random.NextDouble()-.5f;
            float wash=Mathf.PerlinNoise(i*.019f+7,j*.026f);
            float fine=Mathf.PerlinNoise(i*.117f,j*.123f);
            Color32 c;
            if(kind==0)
            {
                float ripple=Mathf.PerlinNoise(i*.057f+wash*.26f,j*.55f);
                float wake=Mathf.PerlinNoise(i*.021f,j*.102f);
                float glint=Mathf.Max(0,ripple-.59f)*Mathf.Max(0,wake-.37f)*5;
                c=Color32.Lerp(sea,foam,.018f+wash*.19f+glint+grain*.09f);
                if(Mathf.Abs(i-558+14*wash)<17+52*wake && ripple>.68f)
                    c=Color32.Lerp(c,sand,Mathf.Clamp01((ripple-.68f)*4));
            }
            else if(kind==1)
            {
                float bloom=Mathf.PerlinNoise(i*.049f,j*.052f);
                float speck=bloom>.63f && fine>.61f?.19f:0;
                c=Color32.Lerp(moss,sand,.19f+wash*.34f+fine*.16f+grain*.19f+speck);
            }
            else
            {
                int k=0;
                while(k<7 && ranges[k*w+i]<j)k++;
                int at=k*w+i;
                float down=Mathf.Max(0,ranges[at]-j);
                float lit=(ranges[at-i+Mathf.Min(i+3,w-1)]-ranges[at-i+Mathf.Max(i-3,0)])*.032f;
                float crag=Mathf.PerlinNoise((i+down*.42f)*.078f,j*.026f);
                float fog=Mathf.PerlinNoise(i*.007f,j*.045f)*Mathf.Clamp01(down*.018f);
                float brush=Mathf.Max(0,1-down*.019f);
                float strength=.052f+fog*.45f+brush*(lit+.065f+crag*.37f)+grain*.08f;
                if(down<1.6f)strength+=.30f;
                else if(crag>.61f && fine>.42f)strength+=brush*.13f;
                c=Color32.Lerp(shade,stone,strength);
            }
            if(i>=9 && j>=9 && i<w-9 && j<h-9)
            {
                for(int d=1;d<=9;d+=d<3?1:3)
                {
                    if(mask[n-d]==kind && mask[n+d]==kind && mask[n+d*w]==kind && mask[n-d*w]==kind)continue;
                    if(kind==1)c=Color32.Lerp(c,d==1?sand:shade,d==1?.76f:.32f-d*.025f);
                    else if(kind==0)c=Color32.Lerp(c,foam,(d==1?.75f:d==6?.32f:.12f)*(.6f+fine));
                    else c=Color32.Lerp(c,shade,.61f-d*.05f);
                    break;
                }
            }
            int edge=Mathf.Min(Mathf.Min(i,w-1-i),Mathf.Min(j,h-1-j));
            pixels[n]=Color32.Lerp(shade,c,.27f+.73f*Mathf.Clamp01(edge*.023f));
        }
        ink.SetPixels32(pixels);ink.Apply(false,true);
        return ink;
    }

    static void MapHouse(StoryCanvas s,Vector2 p,float size)
    {
        Vector2 x=Vector2.right*size,y=Vector2.up*size;
        var roof=new Color32(19,35,46,255);
        var tile=new Color32(91,125,128,255);
        var eaves=new Color32(215,184,125,255);
        s.Dab(p-x*.83f,p+x*.83f,p+x*.83f+y*.57f,p-x*.83f+y*.57f,new Color32(54,34,30,255));
        for(int i=-2;i<=2;i++)
            MapPen(s,p+x*(i*.302f)+y*.17f,p+x*(i*.302f)+y*.43f,size*.19f,new Color32(255,188,88,255));
        for(int k=-1;k<=1;k+=2)
        {
            Vector2 a=p-y*.62f,b=a+x*(k*.66f)-y*.12f,c=p+x*(k*1.1f)-y*.14f;
            s.Dab(a,b,c,p+y*.09f,roof);
            for(int i=1;i<=5;i++)MapPen(s,Vector2.Lerp(a,b,i*.16f),Vector2.Lerp(p,c,i*.17f),.86f,tile);
            MapPen(s,a,b,1.6f,eaves);
            MapPen(s,p+y*.09f,c,1.4f,eaves);
            MapPen(s,c,c+new Vector2(k*1.7f,-2),1.2f,eaves);
        }
        MapPen(s,p-x*.91f+y*.55f,p+x*.91f+y*.55f,1.67f,tile);
    }
    static void MapGrove(StoryCanvas s,Vector2 pos,float size)
    {
        var bark=new Color32(22,46,42,255);
        MapPen(s,pos-Vector2.up*size,pos+Vector2.up*size*.21f,1.5f,bark);
        for(int k=0;k<3;k++)
        {
            Vector2 apex=pos-Vector2.up*(size*(1.32f-k*.32f));
            Vector2 end=apex+Vector2.up*size*.61f;
            Vector2 side=Vector2.right*size*(.31f+k*.084f);
            s.Dab(end-side,apex,apex,end+side,bark);
            s.Dab(end-side,apex,apex,end-Vector2.up*size*.15f,new Color32(77,136,103,255));
            MapPen(s,end-side,apex,.76f,new Color32(163,178,126,213));
        }
    }
    static void MapHills(StoryCanvas s,Chart chart,Region region)
    {
        for(int i=1;i<192;i++)
        {
            Vector2 p=MapPaper.center+new Vector2((Mathf.Repeat(.61803f*i,1)-.5f)*722,(Mathf.Repeat(.31712f*i,1)-.5f)*493);
            float x=chart.center.x+(p.x-MapPaper.center.x)/chart.scale;
            float z=chart.center.z-(p.y-MapPaper.center.y)/chart.scale;
            int type=TerrainType(region,x,z);
            if(type==2 && Mathf.PerlinNoise(p.x*.021f,p.y*.019f)>.52f)
            {
                MapGrove(s,p,6+i%7);
                MapGrove(s,p+new Vector2(6,3),4+i%4);
            }
            else if(type==0)
            {
                var tint=new Color32(150,220,205,120);
                for(int j=0;j<3;j++)
                {
                    var q=p+Vector2.right*j*5;
                    MapPen(s,q,q+new Vector2(2,-1.76f),.81f,tint);
                    MapPen(s,q+new Vector2(2,-1.76f),q+Vector2.right*5,.81f,tint);
                }
            }
        }
    }

    static void WindRose(StoryCanvas s)
    {
        var p=new Vector2(137,175);
        s.Round(new Rect(96,134,82,82),41,brass);
        s.Round(new Rect(97,135,80,80),40,new Color32(9,30,40,243));
        s.StartBrush();
        for(int j=0;j<32;j++)
        {
            float a=j*Mathf.PI/16;
            Vector2 d=new Vector2(Mathf.Sin(a),-Mathf.Cos(a));
            MapPen(s,p+d*34,p+d*(j%4==0?28:31.5f),1,brass);
            if(j%4!=0)continue;
            var wing=Vector2.Perpendicular(d)*(j%8==0?7:3);
            var end=p+d*(j==0?38:j%8==0?29:19);
            s.Dab(p,p+wing,end,end,j==0?new Color32(249,106,71,255):amber);
            s.Dab(p,p-wing,end,end,j==0?new Color32(154,52,34,255):brass);
        }
        s.EndBrush();
        Diamond(s,p.x,p.y,6,inkBlue);Diamond(s,p.x,p.y,3,amber);
        s.Text(137,121,16,"북",paper,true);
    }
    // Only pinpoint clues the player is allowed to see. The text still gives the next step.
    V? AtlasObjective()
    {
        bool lit=fight.LanternLit;
        if(!village || quests.HasSeolhwa)return null;
        switch(inkRegion)
        {
            case Region.Bank:
                if(quests.WolhaOpen)return MistVale.Gate;
                if(quests.AnswerOpen)return FerryQuests.AnswerPier;
                if(quests.WitnessOpen)return quests.Witness==QuestStage.Accepted?FerryQuests.WetBoards:FerryQuests.Inn;
                if(quests.LedgerOpen)return LedgerOffer?FerryQuests.Inn:MistVale.Gate;
                if(quests.LightsUnlocked)return quests.Lights==CrossingStep.Offer?FerryQuests.Yeoni:
                    quests.Lights==CrossingStep.AskHost?FerryQuests.Inn:FerryQuests.Pier;
                if(quests.SeekingBell)return lit?FerryQuests.Bell:FerryQuests.Pass;
                if(quests.SeekingVoice)return lit?souls[FerryQuests.GuestSoul]:FerryQuests.Rope;
                if(quests.Hunting)return lit?FerryQuests.Tracks:XZ(0,-73);
                if(quests.HasMedicine || quests.HuntUnlocked)return FerryQuests.Yeoni;
                return quests.Main==QuestStage.Accepted || quests.Main==QuestStage.Investigated?FerryQuests.Rope:FerryQuests.Inn;
            case Region.Willow:
                if(quests.LedgerOpen)return WillowBank.Landing;
                if(quests.SendOpen)
                {
                    if(quests.Send>=SendStep.Dock && !OldPier.BeyondBank(motor.Position))return OldPier.Launch;
                    if(!lit && quests.SendLight)return null;
                    return quests.SendTarget;
                }
                if(quests.PaperOpen)
                {
                    if(quests.Paper==PaperStep.Offer || quests.Paper==PaperStep.Report)return OldPier.San;
                    if(!OldPier.BeyondBank(motor.Position) || quests.Paper==PaperStep.Launch)return OldPier.Launch;
                    return quests.Paper==PaperStep.Tag?OldPier.Tag:OldPier.Child;
                }
                if(quests.EchoOpen)
                {
                    if(quests.Echo==EchoStep.Offer || quests.Echo==EchoStep.Report)return FerryQuests.Survivor;
                    if(!lit || quests.Echo==EchoStep.Choose)return Hill.Door;
                    if(quests.Echo==EchoStep.Listen)return quests.HeardWest?Hill.East:Hill.West;
                    return quests.Echo==EchoStep.Battle?Hill.West:Hill.Door;
                }
                if(quests.ShrineOpen)return quests.Shrine==ShrineStep.Offer || quests.Shrine==ShrineStep.Report?
                    FerryQuests.Survivor:quests.Shrine==ShrineStep.Trail?Hill.Boat:Hill.Door;
                switch(quests.Flood)
                {
                    case FloodStep.Bowl:return FerryQuests.Bowl;
                    case FloodStep.Ribbon:return lit?(V?)FerryQuests.Ribbon:null;
                    case FloodStep.Find:return FerryQuests.Survivor;
                    case FloodStep.Fight:return null;
                    default:return FerryQuests.Healer;
                }
            case Region.Vale:
                if(quests.WolhaOpen)return quests.Moon<=WolhaStep.Scribe?Yucheon.Pass:Wolha.Pass;
                if(quests.WitnessOpen)return MistVale.Exit;
                if(quests.TempleOpen)return quests.TempleTarget(fight);
                if(quests.StationOpen)return quests.StationTarget(fight);
                if(quests.MissingOpen)return lit?(V?)quests.MissingTarget(motor.Position):null;
                return lit?(V?)quests.LedgerTarget:null;
            case Region.Road:
                if(quests.WolhaOpen && quests.Moon>WolhaStep.Scribe || quests.TempleOpen && !quests.AnswerOpen)return Yucheon.Exit;
                return quests.WolhaOpen?quests.MoonTarget(fight):quests.AnswerOpen?quests.AnswerTarget(fight):quests.StationTarget(fight);
            case Region.Temple:
                if(quests.WitnessOpen)return Ruins.Exit;
                if(quests.FareOpen)
                {
                    if(quests.Fare==QuestStage.Accepted && fight.FareHunt)
                    {
                        foreach(var mob in fight.Mobs)if(mob.Hp>0)return mob.Position;
                    }
                    return SpiritShore.Mujin;
                }
                return lit || quests.Temple!=TempleStep.Stones?(V?)quests.TempleTarget(fight):null;
            case Region.Beyond:
                if(quests.AnswerOpen)return quests.AnswerTarget(fight);
                if(quests.WitnessOpen)return NightRiver.Landing;
                if(quests.VerdictOpen)return quests.VerdictTarget(fight);
                if(quests.ForgottenOpen)return quests.ForgottenTarget;
                return quests.NamesOpen?(V?)quests.NameTarget(fight):null;
            case Region.Tribunal:
                if(quests.AnswerOpen)return quests.AnswerTarget(fight);
                if(quests.WitnessOpen)return Tribunal.Exit;
                return quests.VerdictTarget(fight);
            case Region.WolhaTown:
                if(quests.HasJadeRing)return quests.DreamTarget(fight);
                return lit || quests.Moon!=WolhaStep.Memories?(V?)quests.MoonTarget(fight):null;
            default:
                if(quests.SilverPin)return lit || !quests.ReadingTracks?(V?)quests.SnowTarget:null;
                return quests.DreamTarget(fight);
        }
    }

    void AtlasTrail(StoryCanvas s,Chart chart,Vector2 player,float pulse)
    {
        bool selected=mapSelection>=0;
        V? where=selected?chart.sites[mapSelection].position:AtlasObjective();
        Color seal=new Color32(255,118,73,255);
        Color tone=selected?jade:seal;
        string task=selected?chart.sites[mapSelection].name+"   ·   직선거리 "+
            ((chart.Point(where.Value)-player).magnitude/chart.scale).ToString("0.0")+" m":
            !village && fight.Tiger?"장산범 처치":!village && fight.KeeperDuel?"나루지기 제압":Goal(true);
        s.Round(new Rect(394,49,91,38),8,new Color(tone.r,tone.g,tone.b,.15f));
        Diamond(s,410,68,5,tone);
        s.Text(445,68,17,selected?"선택":"메인",tone,true,true);
        s.Text(500,68,s.TextWidth(18,task)>532?15:18,task,paper);
        if(!where.HasValue)return;
        Vector2 pt=chart.Point(where.Value);
        if(!MapPaper.Contains(pt))return;
        Vector2 span=pt-player;
        if(span.magnitude>44)
        {
            Vector2 dir=span.normalized;
            s.StartBrush();
            for(float d=24;d<span.magnitude-15;d+=12)
            {
                var a=player+dir*d;
                MapPen(s,a,a+dir*6,4,inkBlue);
                MapPen(s,a,a+dir*6,2,tone);
            }
            s.EndBrush();
        }
        if(!selected)
        {
            float r=14+4*pulse;
            Diamond(s,pt.x,pt.y,r,inkBlue);
            Diamond(s,pt.x,pt.y,r-2,seal);
            Diamond(s,pt.x,pt.y,r-5,inkBlue);
            Diamond(s,pt.x,pt.y,5,amber);
        }
    }
}
