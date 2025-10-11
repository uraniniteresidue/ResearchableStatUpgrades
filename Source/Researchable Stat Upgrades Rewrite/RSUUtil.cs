using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Verse;

namespace ResearchableStatUpgrades;

public static class RSUUtil
{
    public static readonly BindingFlags universal = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                                                    BindingFlags.NonPublic | BindingFlags.GetField |
                                                    BindingFlags.SetField | BindingFlags.GetProperty |
                                                    BindingFlags.SetProperty;

    private static readonly FieldInfo
        researchModsField = typeof(ResearchProjectDef).GetField("researchMods", universal);

    public static WorldComponent_DefEditingResearchManager DefEditingResearchManager =>
        Find.World.GetComponent<WorldComponent_DefEditingResearchManager>();

    public static WorldComponent_RepeatableResearchManager RepeatableResearchManager =>
        Find.World.GetComponent<WorldComponent_RepeatableResearchManager>();

    private static bool IsInst(this Type t, Type a)
    {
        return t.IsSubclassOf(a) || t == a;
    }

    public static bool IsInst(this Type t, params Type[] types)
    {
        return t != null && types.Any(t.IsInst);
    }

    private static ResearchMod GetResearchMod(this ResearchProjectDef def, Type type)
    {
        var list = (List<ResearchMod>)researchModsField.GetValue(def);
        return list?.Find(m => m.GetType().IsInst(type));
    }

    private static T GetResearchMod<T>(this ResearchProjectDef def) where T : ResearchMod
    {
        return (T)def.GetResearchMod(typeof(T));
    }

    public static bool IsRepeatableResearch(this ResearchProjectDef def)
    {
        return def.GetResearchMod<ResearchMod_Repeatable>() != null;
    }

    public static void LoadAndEditField(this FieldInfo fieldInfo, string value, object instance)
    {
        var value2 = fieldInfo.Parse(value);
        fieldInfo.SetValue(instance, value2);
    }

    public static object Parse(this FieldInfo fieldInfo, string value)
    {
        object result;
        try
        {
            var obj = fieldInfo.FieldType.IsSubclassOf(typeof(Def))
                ? GenDefDatabase.GetDef(fieldInfo.FieldType, value)
                : ParseHelper.FromString(value, fieldInfo.FieldType);

            result = obj;
        }
        catch (Exception ex)
        {
            var str = "Researchable Stat Upgrades :: Exception parsing string: ";
            throw new Exception(str + ex);
        }

        return result;
    }
}