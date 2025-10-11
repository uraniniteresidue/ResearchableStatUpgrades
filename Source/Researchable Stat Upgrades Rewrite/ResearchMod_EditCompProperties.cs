using System;
using Verse;

namespace ResearchableStatUpgrades;

public class ResearchMod_EditCompProperties : ResearchMod_SingleRegisterable
{
    public ThingDef def;
    public string fieldName;
    public Type type;
    public string value;

    public override void Register(WorldComponent_DefEditingResearchManager comp)
    {
        WorldComp = comp;
        var field = type.GetField(fieldName, RSUUtil.universal);
        var compProperties = def.comps.Find(c => c.GetType() == type || c.GetType().IsSubclassOf(type));
        if (compProperties == null)
        {
            Log.Error("CompProperties type " + type.FullName + " was not found.");
        }
        else
        {
            var editor =
                new LogicFieldEditor(field, field?.GetValue(compProperties), field.Parse(value), compProperties);
            Editor = editor;
            WorldComp.AddEditor(Editor, false);
        }
    }
}