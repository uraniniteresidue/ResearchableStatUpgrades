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

    extension(Type t)
    {
        private bool IsInst(Type a)
        {
            return t.IsSubclassOf(a) || t == a;
        }

        public bool IsInst(params Type[] types)
        {
            return t != null && types.Any(t.IsInst);
        }
    }

    extension(ResearchProjectDef def)
    {
        private ResearchMod GetResearchMod(Type type)
        {
            var list = (List<ResearchMod>)researchModsField.GetValue(def);
            return list?.Find(m => m.GetType().IsInst(type));
        }

        private T GetResearchMod<T>() where T : ResearchMod
        {
            return (T)def.GetResearchMod(typeof(T));
        }

        public bool IsRepeatableResearch()
        {
            return def.GetResearchMod<ResearchMod_Repeatable>() != null;
        }
    }

    extension(FieldInfo fieldInfo)
    {
        public void LoadAndEditField(string value, object instance)
        {
            var value2 = fieldInfo.Parse(value);
            fieldInfo.SetValue(instance, value2);
        }

        public object Parse(string value)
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
}