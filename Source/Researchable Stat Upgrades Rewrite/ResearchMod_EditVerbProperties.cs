using Verse;

namespace ResearchableStatUpgrades;

public class ResearchMod_EditVerbProperties : ResearchMod_SingleRegisterable
{
    public ThingDef def;
    public string fieldName;
    public int index;
    public string value;

    public override void Register(WorldComponent_DefEditingResearchManager comp)
    {
        WorldComp = comp;
        var field = typeof(VerbProperties).GetField(fieldName, RSUUtil.universal);
        var editor =
            new LogicFieldEditor(field, field?.GetValue(def.Verbs[index]), field.Parse(value), def.Verbs[index]);
        Editor = editor;
        WorldComp.AddEditor(Editor, false);
    }
}