using Verse;

namespace ResearchableStatUpgrades;

public abstract class ModExtension_ResearchScaleable : DefModExtension
{
    public abstract void ResolveCost(ref ResearchProjectDef def, int factor);
}