using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    enum SpiritPair { Separate, Glance, Play }
    SpiritPair pair;
    bool playNext=true, pairLeaving;
    int pairFrame=-1;
    float pairWait=2.7f,pairTime,pairFade,pairFacing;
    Vector3 pairOrigin;
    float foxAttention,deerAttention,foxToward,deerToward,foxInvite,foxBound,foxWag;
    float deerDip,deerPerk,deerTap,deerRecoil,foxStep,deerStep;
    bool Together=>pair!=SpiritPair.Separate;
    bool HoldSolo=>Together || pairWait<=0;

    // Both rigs sample this same clock before either companion is posed.
    // Use the player as the origin so they meet behind the skirt.
    void SyncSpiritPair()
    {
        if(!smokeTest && pairFrame==Time.frameCount)return;
        pairFrame=Time.frameCount;
        float dt=smokeTest?1f/30:Mathf.Min(.07f,Time.deltaTime);
        bool visible=page==Page.Play && !portrait && !inspectKeeper &&
            quests.HasSeolhwa && quests.HasFox && followingSnow &&
            fox && fox.gameObject.activeSelf && snowRoot && snowRoot.gameObject.activeSelf;
        if(!visible)
        {
            if(Together)FinishPair(2.7f);
            pairWait=2.7f;
            return;
        }
        Vector3 hero=World(motor.Position);
        float facing=motor.Facing*Mathf.Rad2Deg;
        bool safe=QuietForSpirits() && !(motor.Willow && OldPier.BeyondBank(motor.Position));
        if(!Together)
        {
            if(!safe || foxSpeed>.06f || snowPace>.06f || !RoomForPair(hero,facing))
            {
                pairWait=2.7f;
                return;
            }
            pairWait-=dt;
            if(pairWait>0 || foxRest!=FoxRest.None || snowRest!=DeerRest.None)return;
            pair=playNext?SpiritPair.Play:SpiritPair.Glance;
            pairOrigin=hero;pairFacing=facing;
            pairTime=pairFade=0;
            pairLeaving=false;
        }
        if((hero-pairOrigin).sqrMagnitude>25){FinishPair(2.7f);return;}
        if(!safe || (hero-pairOrigin).sqrMagnitude>.01f ||
            Mathf.Abs(Mathf.DeltaAngle(facing,pairFacing))>8)pairLeaving=true;
        if(pairLeaving)
        {
            // Keep the interrupted gesture's phase and release into the gait.
            pairFade+=dt/.32f;
            if(pairFade>=1){FinishPair(2.7f);return;}
        }
        else pairTime+=dt;

        bool play=pair==SpiritPair.Play;
        float t=pairTime,end=play?8.2f:4.9f;
        if(t>=end)
        {
            playNext=!play;
            FinishPair(12+3*(float)snowChoices.NextDouble());
            return;
        }
        float w=1-EaseFox(0,1,pairFade);
        foxAttention=w*FoxEnvelope(0,.51f,end-1.18f,end-.12f,t);
        deerAttention=w*FoxEnvelope(.43f,1.02f,end-1.02f,end-.08f,t);
        foxToward=w*FoxEnvelope(.12f,1.05f,end-1.31f,end-.14f,t);
        deerToward=w*FoxEnvelope(.62f,1.48f,end-1.36f,end-.22f,t);
        deerPerk=w*FoxEnvelope(.3f,.58f,1.17f,1.71f,t);
        if(!play)
        {
            deerDip=w*.13f*FoxEnvelope(1.44f,2.12f,2.26f,3.04f,t);
            return;
        }

        foxStep=w*FoxEnvelope(.78f,1.73f,6.48f,7.73f,t);
        deerStep=w*FoxEnvelope(1.24f,2.15f,6.55f,7.69f,t);
        foxInvite=w*(FoxEnvelope(2.06f,2.46f,2.94f,3.22f,t)
            +.65f*FoxEnvelope(4.57f,4.8f,5.04f,5.44f,t));
        foxWag=w*FoxEnvelope(1.62f,2.19f,5.72f,6.62f,t);
        float flight=Mathf.Clamp01((t-3.18f)/.34f);
        foxBound=w*4*flight*(1-flight);
        deerPerk+=w*FoxEnvelope(3.2f,3.44f,4.08f,4.64f,t);
        deerRecoil=w*FoxEnvelope(3.26f,3.62f,3.85f,4.41f,t);
        deerTap=w*FoxEnvelope(3.8f,4.12f,4.27f,4.55f,t);
        deerDip=w*(.19f*FoxEnvelope(2.33f,2.88f,3.02f,3.44f,t)
            +.31f*FoxEnvelope(4.42f,5.22f,5.83f,6.48f,t));
    }

    bool RoomForPair(Vector3 hero,float facing)
    {
        Quaternion yaw=Quaternion.Euler(0,facing,0);
        if((fox.position-hero-yaw*new Vector3(1.05f,0,-.48f)).sqrMagnitude>.025f ||
           (snowRoot.position-hero-yaw*new Vector3(-1.14f,0,-.8f)).sqrMagnitude>.025f)return false;
        if(!motor.Garden)return true;
        Vector3 meet=hero+yaw*new Vector3(0,0,-1.13f);
        return meet.z> -561.5f && meet.z< -509.5f && Mathf.Abs(meet.x)<DreamGarden.Edge(meet.z)-1.1f;
    }

    void FinishPair(float wait)
    {
        pair=SpiritPair.Separate;
        pairWait=wait;
        pairTime=foxAttention=deerAttention=foxToward=deerToward=foxInvite=foxBound=foxWag=0;
        deerDip=deerPerk=deerTap=deerRecoil=foxStep=deerStep=0;
    }

    // Let the heads lead the turn. Aim in each animal's own frame, including
    // the fox's spine pitch and Seolhwa's changing neck length.
    static Quaternion FaceSpirit(Transform head,Vector3 target,float tilt)
    {
        Vector3 d=head.parent.InverseTransformPoint(target)-head.localPosition;
        float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
        float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;
        return Quaternion.Euler(Mathf.Clamp(pitch,-47,36),Mathf.Clamp(yaw,-65,65),tilt);
    }
}
