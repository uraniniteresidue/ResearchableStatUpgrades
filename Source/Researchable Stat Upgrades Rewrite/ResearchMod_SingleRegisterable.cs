using Verse;

namespace ResearchableStatUpgrades;

public abstract class ResearchMod_SingleRegisterable : ResearchMod, IRegisterable
{
    protected WorldComponent_DefEditingResearchManager WorldComp { get; set; }
    protected LogicFieldEditor Editor { get; set; }
    public abstract void Register(WorldComponent_DefEditingResearchManager comp);

    public override void Apply()
    {
        if (WorldComp != null && Editor != null)
        {
            WorldComp.SetEditorValue(Editor, true);
        }
    }
}