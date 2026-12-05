using Verse;

namespace SRTS;

public class CompProperties_LaunchableSRTS : CompProperties
{
    public readonly float fuelPerTile = 2.25f;
    public readonly int maxPassengers = 2;
    public readonly int minPassengers = 1;

    public readonly float travelSpeed = 25f;
    public ThingDef eastSkyfaller;

    public ThingDef eastSkyfallerActive;

    public ThingDef eastSkyfallerIncoming;
    public bool hasSelfDestruct;

    public bool needsConfirmation;
    public bool shuttleBayLanding;

    /* SOS2 Compatibility */
    public bool spaceFaring;
    public ThingDef westSkyfaller;
    public ThingDef westSkyfallerActive;
    public ThingDef westSkyfallerIncoming;

    public CompProperties_LaunchableSRTS()
    {
        compClass = typeof(CompLaunchableSRTS);
    }
    /* ------------------ */
}