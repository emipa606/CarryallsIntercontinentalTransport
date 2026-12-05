using UnityEngine;

namespace SRTS;

public static class SkyfallerDrawPosUtilityExtended
{
    public static Vector3 DrawPos_TakeoffUpward(Vector3 center, int ticksTillTakeoff)
    {
        var pos = new Vector3(center.x, center.y, center.z + (0.03f * ticksTillTakeoff));
        return pos;
    }
}