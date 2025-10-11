namespace ResearchableStatUpgrades;

public class ResearchMod_Repeatable : ResearchMod_SetResearchToZero
{
    public override void Apply()
    {
        base.Apply();
        RSUUtil.RepeatableResearchManager.AddToDictionary(def);
    }
}