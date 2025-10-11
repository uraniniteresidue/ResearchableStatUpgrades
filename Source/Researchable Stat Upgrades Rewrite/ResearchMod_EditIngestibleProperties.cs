using RimWorld;
using Verse;

namespace ResearchableStatUpgrades;

public class ResearchMod_EditIngestibleProperties : ResearchMod_SingleRegisterable
{
    public ThingDef def;
    public string fieldName;
    public string value;

    public override void Register(WorldComponent_DefEditingResearchManager comp)
    {
        WorldComp = comp;
        var field = typeof(IngestibleProperties).GetField(fieldName, RSUUtil.universal);
        var editor = new LogicFieldEditor(field, field?.GetValue(def.ingestible), field.Parse(value), def.ingestible);
        Editor = editor;
        WorldComp.AddEditor(Editor, false);
    }
}