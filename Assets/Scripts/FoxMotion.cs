using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Matrix4x4[] foxJoints=new Matrix4x4[12];
    readonly Vector3[] pawContacts=new Vector3[4];
    readonly bool[] pawPlanted=new bool[4];
    Vector3 foxVelocity;
    float foxYaw,foxSpeed,foxCycle,foxTurn,spiritTime;
    float blinkStart=1.68f,blinkLength=.204f;
    int blinkCount;
    static readonly int LegPoseId=Shader.PropertyToID("_LegPose");
    static readonly int GazeId=Shader.PropertyToID("_Gaze");

    static float EaseFox(float min,float max,float value)
    {
        float x=Mathf.InverseLerp(min,max,value);
        return x*x*(3-2*x);
    }

    enum FoxRest { None, Sit, Stretch, Wash }
    FoxRest foxRest, lastFoxRest;
    float foxWait, restTime, restBlend, washSide=-1;
    float sit, stretch, groom, pawLift, stroke;
    bool rising;

    static float FoxEnvelope(float a,float b,float c,float d,float t)
    {
        return EaseFox(a,b,t)*(1-EaseFox(c,d,t));
    }

    // Vary the pause and action without drawing from the minigame's RNG.
    // Freeze the gesture on interruption and blend out from that exact pose.
    void RestFox(float dt,bool reset,bool still)
    {
        if(reset)
        {
            foxRest=FoxRest.None;
            foxWait=4.8f;
            restBlend=0;
        }
        if(!still)
        {
            foxWait=4.8f;
            rising=true;
        }
        if(foxRest==FoxRest.None && still && !HoldSolo && (foxWait-=dt)<=0)
        {
            int choice=1+Mathf.FloorToInt(Mathf.Repeat(spiritTime*1.618f,3));
            if(choice==(int)lastFoxRest)choice=choice%3+1;
            lastFoxRest=foxRest=(FoxRest)choice;
            if(foxRest==FoxRest.Wash)washSide=-washSide;
            restTime=0;
            restBlend=1;
            rising=false;
        }
        if(foxRest!=FoxRest.None)
        {
            if(rising)restBlend=Mathf.MoveTowards(restBlend,0,dt/.19f);
            else restTime+=dt;
            float duration=foxRest==FoxRest.Sit?4.6f:foxRest==FoxRest.Stretch?3.2f:3.95f;
            if(restBlend<=0 || restTime>=duration)
            {
                foxRest=FoxRest.None;
                if(!rising)foxWait=6.8f+2.2f*Mathf.Sin(spiritTime*1.73f);
            }
        }
        float t=restTime,w=EaseFox(0,1,restBlend);
        sit=stretch=groom=pawLift=stroke=0;
        if(foxRest==FoxRest.Sit)sit=w*FoxEnvelope(0,.74f,3.9f,4.6f,t);
        if(foxRest==FoxRest.Stretch)stretch=w*FoxEnvelope(0,.89f,2.33f,3.2f,t);
        if(foxRest==FoxRest.Wash)
        {
            sit=.6f*w*FoxEnvelope(0,.6f,3.34f,3.95f,t);
            groom=w*FoxEnvelope(.37f,.96f,3,3.55f,t);
            pawLift=w*FoxEnvelope(.64f,1.18f,2.82f,3.26f,t);
            stroke=FoxEnvelope(1.19f,1.69f,1.71f,2.07f,t)+FoxEnvelope(2.07f,2.64f,2.82f,3.28f,t);
        }
    }

    // Aim in head space so the pads sweep the cheek even as the muzzle dips.
    Vector3 WashTarget(float side)
    {
        Vector3 cheek=new Vector3(side*(.083f+.059f*stroke),-.014f-.042f*stroke,.228f-.047f*stroke);
        Vector3 p=foxHead.localPosition+foxHead.localRotation*cheek;
        return foxBody.localPosition+foxBody.localRotation*p;
    }

    void MoveFox(float dt,bool reset)
    {
        float facing=motor.Facing*Mathf.Rad2Deg;
        foxYaw=reset?facing:Mathf.LerpAngle(foxYaw,facing,1-Mathf.Exp(-6*dt));
        Vector3 goal=World(motor.Position)+Quaternion.Euler(0,foxYaw,0)*new Vector3(1.05f,0,-.48f);
        if(Together)
        {
            float dash=FoxEnvelope(3.09f,3.39f,3.62f,4.33f,pairTime);
            goal+=Quaternion.Euler(0,foxYaw,0)*new Vector3(-.34f-.175f*dash,0,-.61f)*foxStep;
        }
        if(motor.Willow && OldPier.BeyondBank(motor.Position) && !OldPier.OnDeck(motor.Position))
        {
            goal.z=Mathf.Clamp(goal.z,28.84f,44.42f);
            goal.x=OldPier.Center(goal.z)+.42f;
        }
        if(InCourt)goal=court.position+new Vector3(1.733f,0,-1.012f);
        Vector3 start=fox.position;
        start.y=goal.y;
        bool snap=reset || (goal-start).sqrMagnitude>25;
        bool still=!InCourt && !motor.Rolling && motor.Speed<.04f && foxSpeed<.05f && (goal-start).sqrMagnitude<.0016f;
        RestFox(dt,snap,still);
        if(Together)
        {
            foxWait=4.8f;
            stretch=.81f*foxInvite;
        }
        float speed=0,turn=0;
        if(snap || InCourt)
        {
            fox.SetPositionAndRotation(goal,Quaternion.Euler(0,InCourt?205:facing,0));
            foxVelocity=Vector3.zero;
            foxSpeed=foxTurn=foxCycle=0;
            for(int j=0;j<4;j++)pawPlanted[j]=false;
        }
        else if(dt>0 && !(rising && (pawLift>.38f || sit>.66f || stretch>.66f)))
        {
            Vector3 pos=Vector3.SmoothDamp(start,goal,ref foxVelocity,.17f,7.2f,dt);
            Vector3 travel=pos-start;
            speed=travel.magnitude/dt;
            fox.position=pos;
            if(Together && !pairLeaving)
            {
                Quaternion target=Quaternion.Euler(0,foxYaw-foxToward*(98-7*foxStep),0);
                float turnSpeed=Quaternion.Angle(fox.rotation,target)/dt;
                fox.rotation=Quaternion.RotateTowards(fox.rotation,target,dt*205);
                speed=Mathf.Max(speed,Mathf.Min(.55f,turnSpeed*.003f));
            }
            else if(speed>.105f)
            {
                float angle=Vector3.SignedAngle(fox.forward,travel,Vector3.up);
                turn=Mathf.Clamp(angle/52,-1,1);
                fox.rotation=Quaternion.AngleAxis(Mathf.Clamp(angle,-595*dt,595*dt),Vector3.up)*fox.rotation;
            }
        }
        if(foxBound>0)fox.position+=Vector3.up*(.146f*foxBound);
        fox.localScale=Vector3.one*(InCourt?1.105f:1);
        foxTurn=Mathf.Lerp(foxTurn,turn,1-Mathf.Exp(-9*dt));
        foxSpeed=Mathf.Lerp(foxSpeed,speed,1-Mathf.Exp(-16*dt));
        spiritTime+=dt;
        float t=spiritTime;
        float weight=EaseFox(.045f,.66f,foxSpeed);
        float trot=EaseFox(.91f,2.18f,foxSpeed);
        float run=EaseFox(2.58f,4.17f,foxSpeed);
        float stride=Mathf.Clamp(.322f+.202f*foxSpeed,.36f,1.52f);
        foxCycle=Mathf.Repeat(foxCycle+speed*dt/stride,1);
        float a=foxCycle*Mathf.PI*2;
        float breath=Mathf.Sin(t*2.48f+.24f*Mathf.Sin(t*1.19f));
        float bounce=Mathf.Lerp(-.011f*Mathf.Cos(2*a-1.45f),.028f*Mathf.Cos(2*a+.89f)+.011f,run);
        float pitch=weight*Mathf.Lerp(2.2f*Mathf.Sin(a),-9*Mathf.Cos(a-.43f),run);
        float roll=weight*(3.1f*(1-run)*Mathf.Sin(a+.46f)-7*foxTurn);
        float bow=stretch*(18+1.4f*breath);
        var spine=Quaternion.Euler(pitch-29*sit+bow,0,roll+5*washSide*groom);
        Vector3 pivot=Vector3.up*.255f;
        foxBody.localRotation=spine;
        foxBody.localPosition=pivot-spine*pivot+new Vector3(.014f*weight*(1-run)*Mathf.Sin(a),.005f*breath+weight*bounce,0);
        foxBody.localPosition+=new Vector3(-.019f*washSide*groom,-.032f*sit-.012f*stretch,-.052f*sit+.023f*stretch);
        PoseFoxSpirit(t,breath,weight,run,pitch,roll);
        for(int i=0;i<4;i++)PoseFoxLeg(i,stride,weight,trot,run);
        foxFur.SetMatrixArray(LegPoseId,foxJoints);
    }

    // Four-beat walk, diagonal trot, then a bounding run with offset pairs.
    // Stance positions are stored in the world so the toes stay on the ground
    // while the shoulder moves past them. Limit reach when rounding a corner.
    void PoseFoxLeg(int i,float stride,float weight,float trot,float run)
    {
        bool rear=i>=2;
        float side=i%2==0?-1:1;
        float offset=rear?Mathf.Lerp(.27f,.5f,trot):0;
        if(side>0)offset+=Mathf.Lerp(.5f,.135f,run);
        float phase=Mathf.Repeat(foxCycle-offset,1);
        float stance=Mathf.Lerp(Mathf.Lerp(.62f,.42f,trot),.249f,run);
        float sweep=Mathf.Min(.177f,stride*stance*.5f)*weight;
        float swing=Mathf.Clamp01((phase-stance)/(1-stance));
        float reach=phase<stance?1-2*phase/stance:-Mathf.Cos(swing*Mathf.PI);
        float lift=Mathf.Sin(swing*Mathf.PI);
        float z=rear?-.151f:.154f;
        Vector3 rest=new Vector3(side*(rear?.104f+.024f*run:.079f-.016f*run),.044f,z);
        Vector3 foot=rest+new Vector3(side*.014f*lift*weight,weight*lift*lift*(.061f+.051f*run),sweep*reach);
        if(phase<stance && weight>.09f)
        {
            if(!pawPlanted[i])pawContacts[i]=fox.TransformPoint(foot);
            Vector3 pinned=fox.InverseTransformPoint(pawContacts[i]);
            pinned.x=rest.x+Mathf.Clamp(pinned.x-rest.x,-.055f,.055f);
            pinned.z=z+Mathf.Clamp(pinned.z-z,-.189f,.189f);
            foot=Vector3.Lerp(foot,pinned,weight);
            foot.y=.044f;
        }
        pawPlanted[i]=phase<stance && weight>.09f;

        // Two-bone solve with opposing elbows and stifles. The anklet belongs
        // to the shin, while the paw can tip back independently on lift-off.
        Vector3 root=foxBody.localPosition+foxBody.localRotation*
            new Vector3(side*(rear?.093f:.082f),.259f,rear?-.137f:.137f);
        float wipe=!rear && side==washSide?pawLift:0;
        if(rear)
            foot+=new Vector3(side*.033f*sit,0,.084f*sit-.018f*stretch);
        else
        {
            float reachOut=stretch*(1+side*.055f*(1-stretch));
            foot+=new Vector3(side*(.019f*stretch+.014f*groom),.036f*stretch*(1-stretch),.228f*reachOut-.038f*sit);
            if(wipe>0)
            {
                foot=Vector3.Lerp(foot,WashTarget(side),wipe);
                foot+=new Vector3(side*.102f,0,.095f)*Mathf.Sin(wipe*Mathf.PI);
            }
        }
        foot+=new Vector3(0,.039f,(rear?-.038f:.054f))*foxBound;
        Vector3 axis=foot-root;
        float length=axis.magnitude;
        axis/=Mathf.Max(.0001f,length);
        Vector3 pole=Vector3.ProjectOnPlane(rear?Vector3.forward:Vector3.back,axis).normalized;
        float bend=Mathf.Sqrt(Mathf.Max(.0002f,.140f*.140f-.25f*length*length));
        // A standing fox keeps the forelegs nearly straight. During the
        // recovery phase fold the elbow and bring the hind knee forward.
        bend=Mathf.Min(bend,(rear?.061f:.025f)+weight*(.014f+.036f*lift));
        Vector3 knee=(root+foot)*.5f+pole*bend;
        if(rear)
            knee=Vector3.Lerp(knee,root+new Vector3(side*.044f,-.042f,.085f),sit);
        if(wipe>0)
        {
            Vector3 elbow=(root+foot)*.5f+new Vector3(side*.052f,-.088f,.056f);
            knee=Vector3.Lerp(knee,elbow,wipe);
        }
        foxJoints[3*i]=LegSegment(root,knee);
        foxJoints[3*i+1]=LegSegment(knee,foot);
        float toe=weight*lift*lift*(16+run*19)*Mathf.Cos(swing*Mathf.PI);
        foxJoints[3*i+2]=Matrix4x4.TRS(foot,Quaternion.Euler(toe-84*wipe,-side*wipe*13,side*wipe*28),Vector3.one);
    }

    static Matrix4x4 LegSegment(Vector3 a,Vector3 b)
    {
        Vector3 delta=b-a;
        return Matrix4x4.TRS(a,Quaternion.FromToRotation(Vector3.down,delta),
            new Vector3(1,delta.magnitude/.15f,1));
    }

    static float Listen(float t,float interval)
    {
        float age=Mathf.Repeat(t,interval);
        return EaseFox(0,.09f,age)*(1-EaseFox(.115f,.41f,age))
            -.22f*EaseFox(.25f,.39f,age)*(1-EaseFox(.39f,.62f,age));
    }

    void PoseFoxSpirit(float t,float breath,float weight,float run,float pitch,float roll)
    {
        float idle=1-weight;
        float look=idle*Mathf.Sin(t*1.36f+.73f*Mathf.Sin(t*.87f));
        float listen=Listen(t+2.31f,3.26f);
        float yaw=look*9+foxTurn*14;
        if(!InCourt)
        {
            Vector3 toward=fox.InverseTransformPoint(World(motor.Position));
            yaw+=idle*Mathf.Clamp(Mathf.Atan2(toward.x,toward.z)*Mathf.Rad2Deg,-26,26)*EaseFox(-.77f,.13f,Mathf.Sin(t*.93f));
        }
        foxHead.localPosition=new Vector3(0,.505f-.058f*groom-.017f*stretch,.198f+.060f*groom);
        float nod=(InCourt?-19:-6)+breath*1.6f-2.1f*idle*listen-.64f*pitch;
        nod+=22*sit+(44+5*stroke)*groom+8*stretch;
        float tilt=look*4-.57f*roll;
        foxHead.localRotation=Quaternion.Euler(nod,Mathf.Lerp(yaw*(1-.85f*stretch),-washSide*4,groom),
            Mathf.Lerp(tilt,-washSide*(11+6*stroke),groom));
        if(foxAttention>0)
        {
            float tiltToDeer=-13*FoxEnvelope(1.24f,1.68f,1.92f,2.54f,pairTime)
                +10*FoxEnvelope(5.22f,5.62f,5.94f,6.51f,pairTime);
            Quaternion gaze=FaceSpirit(foxHead,snowHead.position,tiltToDeer);
            foxHead.localRotation=Quaternion.Slerp(foxHead.localRotation,gaze,foxAttention);
        }
        // Rotate the whole pinna, including its pendant, about its base.
        for(int i=0;i<2;i++)
        {
            float side=i==0?-1:1;
            float flick=i==0?listen:Listen(t+2.94f,4.68f);
            Vector3 basePoint=new Vector3(.134f*side,.106f,.008f);
            var bend=Quaternion.Euler(-23*run-14*stretch-18*groom+flick*16+1.9f*Mathf.Sin(t*2.2f+i),
                -side*(14*flick+look*6),-side*(2+14*flick+run*6+2*breath));
            ears[i].localPosition=basePoint-bend*basePoint;
            ears[i].localRotation=bend;
        }
        // A quick close, short hold and slower reopening. Stagger intervals
        // deterministically without consuming random values from the throw.
        if(t>blinkStart+blinkLength)
        {
            blinkCount++;
            blinkStart=t+(blinkCount%6==4?.19f:2.52f+.94f*Mathf.Sin(blinkCount*2.37f));
            blinkLength=.201f+.034f*Mathf.Sin(blinkCount*1.23f);
        }
        float age=(t-blinkStart)/blinkLength;
        float closed=EaseFox(0,.31f,age)*(1-EaseFox(.39f,1,age));
        closed=Mathf.Max(closed,Mathf.Max(EaseFox(.39f,.89f,pawLift),EaseFox(.63f,.98f,stretch)));
        float glance=.15f*look+.21f*foxTurn+.034f*Mathf.Sin(3.21f*t);
        glance=Mathf.Lerp(glance,0,foxAttention);
        foxFur.SetVector(GazeId,new Vector4(glance,idle*(.052f*breath+.091f*listen),closed,0));
        foxFur.SetFloat("_Clock",t);
        foxFur.SetFloat("_Run",run);
        for(int j=0;j<3;j++)
        {
            int side=j==0?0:j==1?-1:1;
            float delay=t-.36f*j;
            float sweep=8*Mathf.Sin(delay*1.34f)+4*Mathf.Sin(delay*2.32f+j);
            sweep+=foxWag*14*Mathf.Sin(pairTime*10.7f-.37f*j);
            float fan=(j==0?12:-8)+breath*2+4*Mathf.Sin(delay*1.73f+j*.81f);
            tails[j].localRotation=Quaternion.Euler(fan-.38f*pitch-run*13+sit*14-stretch*10,
                side*(53-run*12+sit*13-stretch*11)+sweep*(1-.5f*run)-16*foxTurn,side*(11+3*Mathf.Sin(delay*1.41f)));
            tailTips[j]=tails[j].TransformPoint(new Vector3(0,.598f-run*.112f,-.57f));
        }
        PoseCoat(t,run);
        foxLight.SetVectorArray("_Tips",tailTips);
        foxLight.SetFloat("_Clock",t);
    }
}
