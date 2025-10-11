using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld.Planet;
using Verse;

namespace ResearchableStatUpgrades;

public class WorldComponent_DefEditingResearchManager : WorldComponent
{
    private readonly Dictionary<LogicFieldEditor, bool> editors = new();

    private bool initialized;

    public WorldComponent_DefEditingResearchManager(World world) : base(world)
    {
        World = world;
        var fieldInfo = typeof(ResearchProjectDef).GetField("researchMods", RSUUtil.universal);
        ResearchModField = fieldInfo;
        var cache = RSUCache.cache;
        if (cache != null && cache.ContainsKey("WC_DERM_Dictionary"))
        {
            editors = (Dictionary<LogicFieldEditor, bool>)RSUCache.cache["WC_DERM_Dictionary"];
        }
        else
        {
            var enumerable = DefDatabase<ResearchProjectDef>.AllDefs.SelectMany(d =>
                (List<ResearchMod>)fieldInfo?.GetValue(d) ?? []);
            foreach (var researchMod in enumerable)
            {
                if (researchMod is IRegisterable registerable)
                {
                    registerable.Register(this);
                }
            }
        }
    }

    public FieldInfo ResearchModField { get; }
    public World World { get; }

    ~WorldComponent_DefEditingResearchManager()
    {
        RSUCache.TryChangeOrAddValue("WC_DERM_Dictionary", editors);
    }

    public void AddEditor(LogicFieldEditor a, bool b)
    {
        editors.Add(a, b);
    }

    public void SetEditorValue(LogicFieldEditor a, bool b)
    {
        if (!editors.ContainsKey(a))
        {
            Log.Error("LogicFieldEditor was not found in the dictionary.");
        }
        else
        {
            editors[a] = b;
            if (initialized)
            {
                a.Resolve(b);
            }
        }
    }

    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        ResearchFinalizeInit();
    }

    private void ResearchFinalizeInit()
    {
        foreach (var keyValuePair in editors)
        {
            keyValuePair.Key.Resolve(keyValuePair.Value);
        }

        initialized = true;
    }
}