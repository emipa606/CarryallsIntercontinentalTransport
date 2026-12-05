using Verse;

namespace SRTS;

public class CompProperties_BombsAway : CompProperties
{
    public readonly float distanceBetweenDrops = 5f;

    public readonly int numberBombs = 3;
    public readonly int precisionBombingNumBombs = 1;
    public readonly int radiusOfDrop = 10;
    public readonly float speed = 0.8f;

    public ThingDef eastSkyfaller;
    public SoundDef soundFlyBy;
    public ThingDef westSkyfaller;

    public CompProperties_BombsAway()
    {
        compClass = typeof(CompBombFlyer);
    }
}