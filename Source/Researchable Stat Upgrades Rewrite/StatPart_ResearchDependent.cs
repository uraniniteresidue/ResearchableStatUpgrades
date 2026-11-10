using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ResearchableStatUpgrades;

public class StatPart_ResearchDependent : StatPart
{
    private readonly List<ResearchFactor> repeatables = [];

    private readonly List<ResearchFactor> researchFactors = [];

    internal void AddFactor(ResearchFactor researchFactor)
    {
        researchFactors.Add(researchFactor);
    }

    public override string ExplanationPart(StatRequest req)
    {
        var num = 1f;
        TransformValue(req, ref num);
        var text = num.ToStringPercent();
        return text == "100%" ? new TaggedString(string.Empty) : "RSU_FactorFromResearch".Translate() + text;
    }

    private static bool ValidBuilding(StatRequest req)
    {
        if (!req.HasThing)
        {
            return false;
        }

        var def = req.Thing.def;
        if (def == null)
        {
            return false;
        }

        var isBuilding = def.building != null;
        if (!isBuilding)
        {
            return false;
        }

        var isClaimable = def.building is { claimable: true };
        var isPlayerAcquireable = def.PlayerAcquirable;
        var isTerrain = def.building?.naturalTerrain != null || def.building?.mineableThing != null;
        var isPlant = def.IsPlant;

        return (isClaimable || isPlayerAcquireable) && !(isTerrain || isPlant);
    }

    private static bool ValidPawn(StatRequest req, ResearchFactor researchFactor)
    {
        var hasRace = req.Thing.def.race != null;
        if (!hasRace)
        {
            return false;
        }

        var applyingToNonHumanlike = researchFactor.applyToNonHumanlike;
        var isHumanlike = req.Thing.def.race is { Humanlike: true };

        return applyingToNonHumanlike || isHumanlike;
    }

    public override void TransformValue(StatRequest req, ref float val)
    {
        if (!req.HasThing)
        {
            return;
        }

        var hasRace = req.Thing.def.race != null;
        if (!(ValidBuilding(req) || hasRace))
        {
            return;
        }

        foreach (var researchFactor in researchFactors)
        {
            if (!ValidPawn(req, researchFactor) && hasRace)
            {
                continue;
            }

            if (ShouldApplyFactorToRequest(req, researchFactor))
            {
                val *= researchFactor.factor;
            }
        }

        for (var j = 0; j < repeatables.Count; j++)
        {
            var researchFactor2 = repeatables[j];
            if (!ValidPawn(req, researchFactor2) && hasRace)
            {
                continue;
            }

            if (!ShouldApplyFactorToRequest(req, researchFactor2))
            {
                continue;
            }

            var factorFor = RSUUtil.RepeatableResearchManager.GetFactorFor(researchFactor2.def);
            for (j = 0; j < factorFor; j++)
            {
                val *= researchFactor2.factor;
            }
        }
    }

    private static bool ShouldApplyFactorToRequest(StatRequest req, ResearchFactor factor)
    {
        if (ValidPawn(req, factor))
        {
            return ShouldApplyFactorToPawn(req, factor);
        }

        return ValidBuilding(req) && ShouldApplyFactorToBuilding(req, factor);
    }

    private static bool ShouldApplyFactorToPawn(StatRequest req, ResearchFactor factor)
    {
        if (!((factor.def.IsFinished || factor.def.IsRepeatableResearch()) && req.HasThing && req.Thing.Spawned))
        {
            return false;
        }

        var thingIDNumber = req.Thing.thingIDNumber;
        var predicate = new Predicate<Pawn>(comparison => comparison.thingIDNumber == thingIDNumber);
        var foundPawn = req.Thing.Map.mapPawns.AllPawns.Find(predicate);

        if (foundPawn == null)
        {
            return false;
        }

        if (!foundPawn.def.race.Humanlike && !factor.applyToNonHumanlike)
        {
            return false;
        }

        return req.Thing.Faction == Faction.OfPlayer || factor.applyToSlave && foundPawn.IsSlave ||
               factor.applyToNonColonistFaction;
    }

    private static Building FindBuilding(StatRequest req, ResearchFactor factor)
    {
        if (!((factor.def.IsFinished || factor.def.IsRepeatableResearch()) && req.HasThing && req.Thing.Spawned))
        {
            return null;
        }

        var thingID = req.Thing.GetUniqueLoadID();
        var predicate = new Predicate<Building>(comparison => comparison.GetUniqueLoadID() == thingID);

        //Check player-owned buildings
        var foundBuilding = req.Thing.Map.listerBuildings.allBuildingsColonist.Find(predicate);

        if (foundBuilding == null)
        {
            return null;
        }

        return !factor.applyToNonColonistFaction
            ? foundBuilding
            :
            //Check non-player-owned buildings
            req.Thing.Map.listerBuildings.allBuildingsNonColonist.Find(predicate);
    }

    private static bool ShouldApplyFactorToBuilding(StatRequest req, ResearchFactor factor)
    {
        if (!((factor.def.IsFinished || factor.def.IsRepeatableResearch()) && req.HasThing && req.Thing.Spawned))
        {
            return false;
        }

        var foundBuilding = FindBuilding(req, factor);

        return foundBuilding != null;
    }
}