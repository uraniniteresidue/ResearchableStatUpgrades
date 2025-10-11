using Verse;

namespace ResearchableStatUpgrades;

public class ModExtension_BaseBonus : ModExtension_ResearchScaleable
{
    private readonly float bonus = 0f;

    private float originalBaseCost;

    public override void ResolveCost(ref ResearchProjectDef def, int factor)
    {
        if (originalBaseCost < 0f)
        {
            originalBaseCost = def.baseCost;
        }

        def.baseCost = originalBaseCost + (factor * bonus);
    }
}