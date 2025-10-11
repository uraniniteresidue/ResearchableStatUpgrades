using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ResearchableStatUpgrades;

public class StatModifierDef : Def
{
    public StatDef def;
    public List<ResearchFactor> factors;

    public override void ResolveReferences()
    {
        base.ResolveReferences();
        def.parts ??= [];

        var enumerable = def.parts.OfType<StatPart_ResearchDependent>();
        enumerable.TryRandomElement(out var statPart_ResearchDependent);

        if (statPart_ResearchDependent != null)
        {
            return;
        }

        statPart_ResearchDependent = new StatPart_ResearchDependent();
        foreach (var researchFactor in factors)
        {
            statPart_ResearchDependent.AddFactor(researchFactor);
        }

        def.parts.Add(statPart_ResearchDependent);
    }
}