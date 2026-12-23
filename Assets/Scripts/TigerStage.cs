using UnityEngine;

public sealed partial class FerryGame
{
    void TigerShot()
    {
        bool roar=fight.Enraged;
        float u=fight.FilmAge/fight.BossCutLength;
        var face=tiger.Head;
        float angle=roar?-.55f+.46f*u:.66f-.55f*u;
        var ray=tiger.transform.forward*Mathf.Cos(angle)+tiger.transform.right*Mathf.Sin(angle);
        float distance=roar?Mathf.SmoothStep(2.6f,4.8f,u):Mathf.SmoothStep(5.8f,3.2f,u);
        cam.nearClipPlane=.06f;
        cam.fieldOfView=37;
        cam.transform.position=face+ray*distance+Vector3.up*(roar?.22f:.76f-.74f*u);
        cam.transform.LookAt(face+Vector3.Cross(Vector3.up,ray)*(roar?0:distance*.22f)-Vector3.up*.14f);
    }

    // 장 / 산 / 범. Each sample is x, y, brush pressure.
    static readonly float[][] tigerInk={
        new float[]{2,11,.2f,9,14,4,32,9,3,36,12,4,22,28,3,2,42,.2f},
        new float[]{20,26,.5f,26,28,3,36,35,4,39,39,.2f},
        new float[]{41,1,.3f,50,6,5,48,33,3,46,46,.4f},
        new float[]{48,22,2,58,19,4,66,22,.1f},
        new float[]{30,47,.3f,17,52,3,11,62,4,16,73,4,31,76,3,48,69,3,50,57,4,39,50,3,22,51,.4f},
        new float[]{94,6,.3f,100,11,5,91,28,3,74,45,.1f},
        new float[]{94,24,.5f,101,27,3,111,38,4,113,42,.3f},
        new float[]{116,0,.3f,125,6,5,123,34,3,120,56,.1f},
        new float[]{123,23,2,133,19,4,142,22,.1f},
        new float[]{84,48,.3f,93,53,4,91,71,4,96,74,4,124,69,3,137,72,.1f},
        new float[]{147,7,.2f,154,11,4,155,34,3,157,42,2},
        new float[]{174,5,.3f,181,9,4,179,34,3,177,42,.2f},
        new float[]{154,21,2,164,21,3,180,18,2},
        new float[]{156,38,3,165,37,3,180,35,2},
        new float[]{184,23,.1f,191,24,3,207,20,3},
        new float[]{201,0,.2f,210,5,5,208,32,3,206,45,.2f},
        new float[]{156,49,.1f,164,53,4,165,71,3,167,78,.2f},
        new float[]{162,53,2,177,52,3,203,49,3,207,52,4,202,74,2},
        new float[]{165,74,3,179,73,3,201,71,4,207,73,.3f}
    };
}
