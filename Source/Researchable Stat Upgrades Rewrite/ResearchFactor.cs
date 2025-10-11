using Verse;

namespace ResearchableStatUpgrades;

public class ResearchFactor
{
    public readonly bool applyToNonColonistFaction = false;
    public readonly bool applyToNonHumanlike = false;
    public readonly bool applyToSlave = true;
    public readonly float factor = 1f;
    public ResearchProjectDef def;
}