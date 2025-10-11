using System.Collections.Generic;

namespace ResearchableStatUpgrades;

public static class RSUCache
{
    public const string DefEditingResearchManagerSaveString = "WC_DERM_Dictionary";
    public static readonly Dictionary<string, object> cache = new();

    public static void TryChangeOrAddValue(string str, object val1)
    {
        cache[str] = val1;
    }
}