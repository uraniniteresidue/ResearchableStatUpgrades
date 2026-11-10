using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchableStatUpgrades;

[HarmonyPatch(typeof(Thing), nameof(Thing.SpawnSetup))]
[StaticConstructorOnStartup]
internal static class Thing_SpawnSetup
{
    private static readonly Harmony inst = new("com.kd8lvt.rsu.fixes");

    static Thing_SpawnSetup()
    {
        inst.Patch(typeof(Thing).GetMethod(nameof(Thing.SpawnSetup)), null, null, HarMetCtor(nameof(Transpiler1)));
        inst.Patch(typeof(CompUseEffect_Artifact).GetMethod(nameof(CompUseEffect_Artifact.DoEffect)), null, null,
            HarMetCtor(nameof(Transpiler2)));
        inst.Patch(typeof(CompUseEffect_LearnSkill).GetMethod(nameof(CompUseEffect_LearnSkill.DoEffect)), null, null,
            HarMetCtor(nameof(Transpiler2)));
        Log.Message(
            "ResearchableStatUpgrades :: Fix(es) initialized. (Abolished spawn stack truncation entirely, fixed bug where using neurotrainers/artifacts once cause the stack to deplete entirely)");
    }

    private static HarmonyMethod HarMetCtor(MethodInfo method)
    {
        return new HarmonyMethod(method);
    }

    private static HarmonyMethod HarMetCtor(string method, Type type = null, Type[] args = null)
    {
        return new HarmonyMethod(type ?? typeof(Thing_SpawnSetup), method, args);
    }

    private static MethodInfo GetLocalMethod(string method, Type[] parameters = null)
    {
        return AccessTools.Method(typeof(Thing_SpawnSetup), method, parameters);
    }

    //kd8lvt here: I don't understand half of what's going on here or in Transpiler2, so it's being copy/pasted directly from the old Assembly.
    //If someone would like to suggest a better, more understandable, way of doing this (without reflection), please do.
    private static IEnumerable<CodeInstruction> Transpiler1(IEnumerable<CodeInstruction> instructions, ILGenerator gen)
    {
        var label = gen.DefineLabel();
        var next = false;
        foreach (var ins in instructions)
        {
            if (ins.opcode == OpCodes.Ldc_I4_7)
            {
                yield return new CodeInstruction(OpCodes.Br, label);
            }
            else
            {
                if (ins.opcode == OpCodes.Stfld && ins.operand == typeof(Thing).GetField("stackCount"))
                {
                    next = true;
                }
                else
                {
                    if (next)
                    {
                        ins.labels.Add(label);
                        next = false;
                    }
                }
            }

            yield return ins;
        }
    }

    private static IEnumerable<CodeInstruction> Transpiler2(IEnumerable<CodeInstruction> original, ILGenerator gen)
    {
        var label = gen.DefineLabel();
        var label2 = gen.DefineLabel();
        var addlabel = false;
        foreach (var cur in original)
        {
            if (cur.operand == typeof(ThingWithComps).GetMethod(nameof(ThingWithComps.Destroy)))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Call, GetLocalMethod(nameof(TranspilerUtility)));
                yield return new CodeInstruction(OpCodes.Brfalse, label);
                yield return cur;
                yield return new CodeInstruction(OpCodes.Br, label2);
                yield return new CodeInstruction(OpCodes.Call, GetLocalMethod(nameof(Absorb))).AddLabel(label);
                addlabel = true;
            }
            else
            {
                if (addlabel)
                {
                    yield return cur.AddLabel(label2);
                    addlabel = false;
                }
                else
                {
                    yield return cur;
                }
            }
        }
    }

    private static CodeInstruction AddLabel(this CodeInstruction instr, params Label[] ls)
    {
        instr.labels.AddRange(ls);
        return instr;
    }

    public static void Absorb(ThingComp comp, DestroyMode mode)
    {
    }

    public static bool TranspilerUtility(ThingComp tc)
    {
        var parent = tc.parent;
        bool result;
        if (parent.stackCount > 1)
        {
            parent.SplitOff(1);
            result = false;
        }
        else
        {
            result = true;
        }

        return result;
    }
}