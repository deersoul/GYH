using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Transform[,] pierArms=new Transform[2,2];
    readonly GameObject[] pierClothes=new GameObject[2];
    readonly Renderer[] foldedArms=new Renderer[2];
    bool FamilyShot {get{return SendTalk && sceneStep==SendStep.Dock;}}
    float SiblingLook {get{return FamilyShot && line>=12 && line<=14?Mathf.SmoothStep(0,1,line==12?pageTime*1.8f:line==14?1-pageTime:1):0;}}
    float Kneel {get{return !FamilyShot || Departing?0:line==0?Mathf.SmoothStep(0,1,pageTime/1.25f):line==16?Mathf.SmoothStep(1,0,(pageTime-.78f)/1.19f):1;}}
    Vector3 ChildOnPier(int i)
    {
        float close=FamilyShot && line>=13?Mathf.SmoothStep(0,1,line==13?pageTime*1.52f:1):0;
        return familyOrigin+new Vector3((i==0?-1:1)*(.326f-.085f*close),.038f,.26f+.105f*close);
    }
    Quaternion PierGaze(int i,float t)
    {
        float down=line==5 || line==9 || line==12 || line==15?Mathf.Sin(Mathf.PI*Mathf.Clamp01(pageTime/2.3f)):0;
        float pitch=(i==0?0:-12)-13*(1-Kneel)+down*16+(i==0?11:0)*SiblingLook;
        return Quaternion.Euler(pitch+1.8f*Mathf.Sin(t*2.4f),(i==0?-1:1)*SiblingLook*25,3*Mathf.Cos(t));
    }
    void PosePierSleeves(int i,float t)
    {
        if(FamilyShot && !pierClothes[i])
        {
            var root=children[i].transform;
            foldedArms[i]=root.GetComponent<Renderer>();
            var dress=pierClothes[i]=HillPiece(i==0?ShrineProps.Piece.Yeoul:ShrineProps.Piece.San,new V());
            dress.transform.SetParent(root,false);
            for(int k=0;k<2;k++)
            {
                var part=HillPiece(ShrineProps.Piece.YeoulL+i*2+k,new V()).transform;
                part.SetParent(dress.transform,false);
                pierArms[i,k]=part;
            }
        }
        if(!pierClothes[i])return;
        DisplayHill(pierClothes[i],FamilyShot);
        foldedArms[i].enabled=!FamilyShot;
        if(!FamilyShot)return;
        float stretch=line==9 || line==10?Mathf.SmoothStep(0,1,line==9?pageTime*1.46f:1-pageTime*.74f):0;
        for(int k=0;k<2;k++)
        {
            float s=k==0?-1:1;
            float wave=Departing && !LastLine && k!=i?Mathf.SmoothStep(0,1,(pageTime-.22f-i*.23f)*1.58f):0;
            float reach=i==1 && k==1?stretch:0;
            var pivot=new Vector3(.117f*s,.834f,.004f);
            var turn=Quaternion.Euler(-28*reach-96*wave,42*s*reach+wave*(s*42+17*Mathf.Sin(pageTime*5)),s*(26*wave+7*reach));
            pierArms[i,k].localRotation=turn;
            pierArms[i,k].localPosition=pivot-turn*pivot;
        }
    }
}
