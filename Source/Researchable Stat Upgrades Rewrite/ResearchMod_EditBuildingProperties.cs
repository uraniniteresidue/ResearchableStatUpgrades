using RimWorld;
using Verse;

namespace ResearchableStatUpgrades;

public class ResearchMod_EditBuildingProperties : ResearchMod_SingleRegisterable
{
    public ThingDef def;
    public string fieldName;
    public string value;

    public override void Register(WorldComponent_DefEditingResearchManager comp)
    {
        WorldComp = comp;
        var field = typeof(BuildingProperties).GetField(fieldName, RSUUtil.universal);
        var editor = new LogicFieldEditor(field, field?.GetValue(def.building), field.Parse(value), def.building);
        Editor = editor;
        WorldComp.AddEditor(Editor, false);
    }
}