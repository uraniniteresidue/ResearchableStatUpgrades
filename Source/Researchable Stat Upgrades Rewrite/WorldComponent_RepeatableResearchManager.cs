using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using Verse;

namespace ResearchableStatUpgrades;

public class WorldComponent_RepeatableResearchManager : WorldComponent
{
    private Dictionary<ResearchProjectDef, int> researchedFactor = new();

    public WorldComponent_RepeatableResearchManager(World world) : base(world)
    {
    }

    ~WorldComponent_RepeatableResearchManager()
    {
        ResetResearchedFactor();
    }

    private void ResetResearchedFactor()
    {
        foreach (var researchProjectDef in DefDatabase<ResearchProjectDef>.AllDefs)
        {
            if (researchProjectDef.IsRepeatableResearch())
            {
                researchedFactor.Add(researchProjectDef, 0);
            }
        }
    }

    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        for (var i = 0; i < researchedFactor.Keys.Count; i++)
        {
            var def = researchedFactor.Keys.ElementAt(i);
            ModifyNewDef(def);
        }
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref researchedFactor, "researchedTimes", LookMode.Def, LookMode.Value);
    }

    private void ModifyNewDef(ResearchProjectDef def)
    {
        int i;
        for (i = def.description.Length; i >= 0; i--)
        {
            if (!int.TryParse(def.description[i - 1].ToString(), out _))
            {
                break;
            }
        }

        if (i != def.description.Length)
        {
            def.description = def.description.Remove(i);
        }

        var researchProjectDef = def;
        researchProjectDef.description += researchedFactor[def].ToString();
        def.GetModExtension<ModExtension_ResearchScaleable>().ResolveCost(ref def, researchedFactor[def]);
    }

    public void AddToDictionary(ResearchProjectDef def, int factor = 1)
    {
        if (!researchedFactor.TryAdd(def, factor))
        {
            var dictionary = researchedFactor;
            dictionary[def] += factor;
        }

        ModifyNewDef(def);
    }

    public int GetFactorFor(ResearchProjectDef def)
    {
        int result;
        if (def == null || !researchedFactor.TryGetValue(def, out var value))
        {
            result = 0;
        }
        else
        {
            result = value;
        }

        return result;
    }
}