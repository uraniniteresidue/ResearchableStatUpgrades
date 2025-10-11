# Researchable Stat Upgrades (Continued)

## Mod Overview and Purpose

The "Researchable Stat Upgrades (Continued)" mod is an update and reupload of the original "Researchable Stat Upgrades" by various authors. This mod introduces a system in RimWorld where players can unlock stat upgrades through research. Not only does this enhance the base game’s research mechanic, but it also provides a more in-depth and strategic layering to gameplay, allowing players to tailor their colony's development through research choices. It is compatible with RimWorld version 1.4 and integrates XML extensions for functionality.

## Key Features and Systems

- **Tiered Researchable Stats:** 
  - **Mining:** Enhanced mining speed with nostalgia from Alpha 12 Pneumatic Picks research.
  - **Growing:** Increases harvest speed and success rate.
  - **Building:** Boosts construction speed and success rate.
  - **Animals:** Improves animal gathering speed and chance.
  - **Productivity:** Enhances movement speed and global work speed with repeatable configurations.
  - **Combat:** Upgraded combat stats courtesy of Swenzi.
  - **Medical:** Improved medical operation speed, quality, and success rate, contributed by KingSihv.

- **Single Researchable Stats:**
  - **Nutrient Resynthesis:** Reduces resource consumption by nutrient paste dispenser.
  - **Gun Turret Cooldown:** Increases burst shots for gun turrets from 3 to 4.
  - **Nutrient Flavoring:** Lowers mood debuff from nutrient paste meals.
  - **Psychology:** Enhances prisoner recruitment chance.
  - **Scanner Efficiency:** Reduces time for long-range mineral scanner actions.
  - **Meat Cut Charts:** Increases meat yield per animal.

## Coding Patterns and Conventions

- **Naming Conventions:** Classes and methods follow PascalCase. Interface implementations use the `IRegisterable` naming convention. Internal/private methods and variables follow camelCase.
- **Code Structure:** Modular class structure, where shared functionality is encapsulated in base classes and modules.
- **Documentation:** Inline comments and summaries for class methods and properties are encouraged but not always present.
- **Exception Management:** Basic try/catch/finally patterns should be used to manage exceptions within performance-sensitive areas.

## XML Integration

- **DefModExtensions:** The mod utilizes `ModExtension_ResearchScaleable` and its derivatives like `ModExtension_BaseBonus`, and `ModExtension_CompoundBonus` to define data extensibility for XML files.
- **Stat Definitions and Research Dependencies:** The mod integrates with RimWorld's XML stat definitions and dependencies, enabling modifications of building properties, comp properties, ingestible properties, and verb properties through a research-dependent mechanism.

## Harmony Patching

- **Harmony Patching:** The mod uses Harmony as its detouring API to alter base game methods. The `Patch.cs` file likely contains centralized patching for altering game mechanics in response to the new researchable stat upgrades.
- **Considerations:** Ensure harmony patches target methods responsibly and cleanly, enabling compatibility with other mods and updates to RimWorld.

## Suggestions for GitHub Copilot

1. **Class Decomposition:** As Copilot recognizes frequently accessed classes like `ResearchMod_Repeatable`, suggest method overrides for easy expansion.
2. **Harmony Patch Suggestions:** Provide intelligent pattern matches for common patching patterns or frequently used detour tasks.
3. **XML Configuration Recommendations:** Offer templates for integrating new XML elements corresponding to potential research upgrades.
4. **Debugging Utility Code:** Enhance debugging capacities, such as methods to load or verify XML definitions at runtime.
5. **Performance Improvements:** Suggest refactoring locations for optimization like loop unrolling for performance-sensitive logic in Harmony patches.

### Contributor Tips

- For bug reports, please include comprehensive details via HugsLib or Player.log.
- Suggestions for feature enhancements or ideas are welcome. Consider the research tree's layout and balance implications.
- Join discussions on GitHub or the associated Discord channel to share insights or request guidance on code complexities.


This `.github/copilot-instructions.md` file provides a comprehensive overview, useful for understanding the mod structure and facilitating contribution through coding patterns, XML integration, and Harmony patching insights.
