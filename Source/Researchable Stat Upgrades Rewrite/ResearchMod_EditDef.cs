using System.Linq;
using Verse;

namespace ResearchableStatUpgrades;

public class ResearchMod_EditDef : ResearchMod_SingleRegisterable
{
    public Def def;
    public string fieldName;
    public string value;

    public override void Register(WorldComponent_DefEditingResearchManager comp)
    {
        WorldComp = comp;
        var fieldInfo = def.GetType().GetFields(RSUUtil.universal).ToList().Find(field => field.Name == fieldName);
        if (fieldInfo == null)
        {
            Log.Error($"Cannot find field {fieldName} in Def {def.defName}");
        }

        var editor = new LogicFieldEditor(fieldInfo, fieldInfo?.GetValue(def), fieldInfo.Parse(value), def);
        Editor = editor;
        WorldComp.AddEditor(Editor, false);
    }
}