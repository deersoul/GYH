using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    enum DeerRest { None, Graze, Listen, Look }
    DeerRest snowRest;
    readonly System.Random snowChoices=new System.Random();
    int snowNext=-1,snowOrder=1;
    float snowWait,snowRestAge,snowRelease,snowSide;
    bool snowReturning;
    readonly Transform[] snowEars=new Transform[2];
    readonly Transform[] snowDrops=new Transform[2];
    Transform snowGrass,snowPendant;
    static readonly int SnowBiteId=Shader.PropertyToID("_Bite");
    static readonly Vector3 SnowAtlas=new Vector3(0,1.079f,.403f);
    static readonly Vector3 SnowCollar=new Vector3(0,.927f,.327f);

    bool DeerAtRest()=>QuietForSpirits() && snowPace<.06f;

    bool QuietForSpirits()
    {
        return !motor.Rolling && !motor.Riding && motor.Speed<.04f &&
            !fight.Finished && fight.BannerTarget==Encounter.NoEnemy &&
            fight.CastDelay<=0 && fight.SkillAge>1.1f && fight.Hurt<=0;
    }

    void StartSnowRest(DeerRest action)
    {
        snowRest=action;
        snowRestAge=snowRelease=0;
        snowReturning=false;
        snowSide=snowChoices.Next(2)==0?-1:1;
    }

    void RestSeolhwa(bool pet,bool snap,float dt)
    {
        if(snap || !pet)
        {
            snowRest=DeerRest.None;
            snowWait=3.4f;
            snowRelease=snowRestAge=0;
            return;
        }
        if(Together){snowWait=3.4f;return;}
        if(!DeerAtRest())
        {
            snowWait=3.4f;
            if(snowRest!=DeerRest.None)snowReturning=true;
        }
        else if(snowRest==DeerRest.None && !HoldSolo && (snowWait-=dt)<=0)
        {
            if(snowNext<0)
            {
                snowNext=snowChoices.Next(3);
                snowOrder=snowChoices.Next(2)==0?1:2;
            }
            // Only graze on land. Keep the three gestures in rotation even
            // when the player takes short walks between pauses.
            bool land=!motor.Willow && !motor.TribunalHall && !motor.BasinFight &&
                !(motor.OpenField && motor.Position.z>0 && !motor.Garden && !motor.WolhaVillage);
            if(!land && snowNext==0)snowNext=snowOrder;
            StartSnowRest((DeerRest)(snowNext+1));
            snowNext=(snowNext+snowOrder)%3;
        }
        if(snowRest==DeerRest.None)return;
        if(snowReturning)
        {
            snowRelease+=dt/(snowRest==DeerRest.Graze?.44f:.27f);
            if(snowRelease>=1)snowRest=DeerRest.None;
            return;
        }
        snowRestAge+=dt;
        float duration=snowRest==DeerRest.Graze?5.8f:snowRest==DeerRest.Listen?2.45f:3.85f;
        if(snowRestAge>=duration)
        {
            snowRest=DeerRest.None;
            snowWait=4.3f+3.5f*(float)snowChoices.NextDouble();
        }
    }

    // Follow the same two stages as the shoulder-to-neck blend shapes.
    static Vector3 ReachSnow(Vector3 high,Vector3 middle,Vector3 low,float reach)
    {
        return reach<.5f?Vector3.Lerp(high,middle,2*reach):Vector3.Lerp(middle,low,2*reach-1);
    }

    void PoseSnowRest(Vector3 hero)
    {
        float t=snowRestAge,w=1-EaseFox(0,1,snowRelease);
        float look=snowRest==DeerRest.Look?w*FoxEnvelope(.12f,1.03f,2.87f,3.85f,t):0;
        float hear=snowRest==DeerRest.Listen?w*FoxEnvelope(.17f,.53f,1.65f,2.4f,t):0;
        float nibble=snowRest==DeerRest.Graze?w*FoxEnvelope(1.55f,1.83f,4.14f,4.48f,t):0;
        float bite=.5f+.5f*Mathf.Cos(t*10.4f);
        float graze=snowRest==DeerRest.Graze?w*FoxEnvelope(.24f,1.63f,4.36f,5.65f,t)*(1-.03f*bite):0;
        graze+=deerDip;
        snowRenderer.SetBlendShapeWeight(0,graze*100);
        snowInk.SetFloat(SnowBiteId,nibble*bite);

        float yaw=0,pitch=0;
        if(look>0)
        {
            Vector3 toFace=snowBody.InverseTransformPoint(hero+Vector3.up*1.42f)-SnowAtlas;
            yaw=Mathf.Clamp(Mathf.Atan2(toFace.x,toFace.z)*Mathf.Rad2Deg,-86,86);
            pitch=Mathf.Clamp(Mathf.Atan2(toFace.y,new Vector2(toFace.x,toFace.z).magnitude)*Mathf.Rad2Deg,0,38);
        }
        Quaternion neck=Quaternion.Euler(-pitch*.32f*look,(yaw*.41f*look+7*snowSide*hear),0);
        snowNeck.localRotation=neck;
        Vector3 pivot=snowNeck.localPosition;
        snowHead.localPosition=pivot+neck*(ReachSnow(SnowAtlas,new Vector3(0,.715f,.742f),
            new Vector3(0,.302f,.623f),graze)-pivot);
        snowBell.localPosition=pivot+neck*(ReachSnow(SnowCollar,new Vector3(0,.699f,.573f),
            new Vector3(0,.449f,.548f),graze)-pivot);
        snowBell.localRotation=neck*Quaternion.Euler(graze*124,0,0)*snowBell.localRotation;

        // The knot rides the neck, while the ribbon ends and the weight
        // beneath it remain suspended. Leave a small trailing swing.
        float swing=graze*(5+3*Mathf.Sin(t*5))+nibble*3*Mathf.Sin(t*10);
        snowPendant.localRotation=Quaternion.Euler(-124*graze+swing,0,2*Mathf.Sin(snowTime*4));

        Quaternion rest=snowHead.localRotation;
        rest=Quaternion.Slerp(rest,Quaternion.Euler(58+6*(1-bite),Mathf.Sin(t*3.2f)*10,
            3*Mathf.Sin(t*5.2f)),graze);
        rest=Quaternion.Slerp(rest,Quaternion.Euler(-6,18*snowSide,6*snowSide),hear);
        rest=Quaternion.Slerp(rest,Quaternion.Euler(-pitch+6+2*Mathf.Sin(4*t),yaw,8*snowSide*Mathf.Sin(t)),look);
        if(deerAttention>0)
        {
            float tilt=11*FoxEnvelope(1.78f,2.24f,2.42f,3.06f,pairTime)-7*deerPerk;
            var gaze=FaceSpirit(snowHead,foxHead.position,tilt)*Quaternion.Euler(-16*deerRecoil,0,0);
            rest=Quaternion.Slerp(rest,gaze,deerAttention);
        }
        snowHead.localRotation=rest;

        // The shoots stay rooted at the bite point. Grow once, then shorten
        // on successive bites and recede when the deer leaves.
        float shoots=snowRest==DeerRest.Graze?w*FoxEnvelope(0,.83f,4.21f,5.06f,t):0;
        if(shoots>.001f && !snowGrass)
        {
            snowGrass=SnowPiece(SeolhwaArt.Piece.Grass,transform);
            snowGrass.gameObject.SetActive(false);
        }
        if(snowGrass)
        {
            if(shoots>.001f && !snowGrass.gameObject.activeSelf)
                snowGrass.position=snowRoot.TransformPoint(new Vector3(0,.006f,.667f));
            snowGrass.gameObject.SetActive(shoots>.001f);
            snowGrass.localScale=snowRoot.localScale.x*new Vector3(1,shoots*(1.3f-.56f*EaseFox(1.7f,4.27f,t)-.16f*nibble*(1-bite)),1);
        }

        // The two pinnae respond a little apart. Drive their fur from the
        // exact same pivots as the ear meshes and jade ornaments.
        Matrix4x4 head=Matrix4x4.TRS(snowHead.localPosition,rest,Vector3.one);
        for(int i=0;i<2;i++)
        {
            int side=i==0?-1:1;
            float delay=side==snowSide?0:.19f;
            float perk=snowRest==DeerRest.Listen?w*(FoxEnvelope(.04f,.24f,.57f,1.11f,t-delay)
                +.72f*FoxEnvelope(1.1f,1.25f,1.48f,1.96f,t-delay)):0;
            float turn=perk+deerPerk*(side<0?.88f:.65f)+.28f*look+.11f*nibble*bite;
            Quaternion twitch=Quaternion.Euler(0,-side*turn*19,side*(turn*24+1.6f*Mathf.Sin(snowTime*2.6f+i)));
            Vector3 basePoint=World(SeolhwaArt.Ear(side,0,0));
            Vector3 offset=basePoint-twitch*basePoint;
            snowEars[i].SetLocalPositionAndRotation(offset,twitch);
            Vector3 down=Quaternion.Inverse(rest*twitch)*Vector3.down;
            snowDrops[i].localRotation=Quaternion.FromToRotation(Vector3.down,down)
                *Quaternion.Euler(3*Mathf.Sin(snowTime*5),0,side*perk*7);
            snowPose[i==0?1:6]=head*Matrix4x4.TRS(offset,twitch,Vector3.one);
        }
    }
}
