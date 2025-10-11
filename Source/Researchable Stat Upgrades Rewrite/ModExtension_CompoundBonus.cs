using System;
using Verse;
using XmlExtensions;

namespace ResearchableStatUpgrades;

public class ModExtension_CompoundBonus : ModExtension_ResearchScaleable
{
    private readonly float factor = 1f;
    private float originalBaseCost = -1f;

    public override void ResolveCost(ref ResearchProjectDef def, int localFactor)
    {
        if (SettingsManager.GetSetting("SSResearchableStatUpgrades", "repeatables_are_repeatable") != "True")
        {
            return;
        }

        if (originalBaseCost < 0f)
        {
            originalBaseCost = def.baseCost;
        }

        def.baseCost = originalBaseCost * (float)Math.Pow(factor, (float)localFactor);
    }
}