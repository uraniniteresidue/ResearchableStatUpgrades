using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;
using XmlExtensions;

namespace ResearchableStatUpgrades;

public class ResearchMod_SetResearchToZero : ResearchMod
{
    protected ResearchProjectDef def;

    public override void Apply()
    {
        var dictionary = (Dictionary<ResearchProjectDef, float>)typeof(ResearchManager)
            .GetField("progress", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.GetValue(Find.ResearchManager);
        def ??= Find.ResearchManager.GetProject();

        if (SettingsManager.GetSetting("SSResearchableStatUpgrades", "repeatables_are_repeatable") != "True")
        {
            return;
        }

        if (dictionary != null)
        {
            dictionary[def] = 0f;
        }
    }
}