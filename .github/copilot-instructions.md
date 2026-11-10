# GitHub Copilot Instructions for Researchable Stat Upgrades (Continued) Mod

## Mod Overview and Purpose
The Researchable Stat Upgrades (Continued) mod is an update and continuation of the original Researchable Stat Upgrades mod, which adds stat upgrades that can be researched in the game RimWorld. The mod is designed to enhance player experience by allowing them to research and improve various stats that affect their colony's performance.

## Key Features and Systems
### Researchable Stat Upgrades
- **TIERED**: Stats such as mining, growing, building, animals, productivity, combat, and medical research can be researched to improve related abilities.
- **SINGLE**: Individual stat upgrades like nutrient resynthesis, gun turret cooldown, nutrient flavoring, psychology, scanner efficiency, and meat cut charts are available for research.

### Mod Configuration
- The mod includes a configuration menu to allow players to customize certain aspects of the mod.

### Compatibility
- The mod is compatible with the Better Ground Penetrating Scanners mod and has improved performance in version 1.4.

## Coding Patterns and Conventions
### General Guidelines
- Use meaningful variable and method names to improve code readability.
- Follow the RimWorld coding conventions, which include proper use of namespaces, classes, and methods.
- Ensure that all code adheres to the SOLID principles for better maintainability and scalability.

### XML Integration
- XML files are used to define various aspects of the mod, such as research projects, history events, and mod settings.
- Ensure that XML files are well-structured and adhere to the RimWorld XML schema.

### Harmony Patching
- Use Harmony patching to modify the behavior of existing RimWorld methods without directly altering the game's source code.
- Follow best practices for Harmony patching, such as using prefixes, postfixes, and transpilers to inject code at specific points in the method execution.

## Suggestions for Copilot
### XML Integration
- When working with XML files, ensure that the generated code adheres to the RimWorld XML schema.
- Provide examples of XML files for different types of definitions, such as research projects, history events, and mod settings.

### Harmony Patching
- Provide examples of Harmony patches that modify existing RimWorld methods.
- Ensure that the generated code is well-documented and follows best practices for Harmony patching.

### C# Code Generation
- Provide examples of C# code for different aspects of the mod, such as registering research projects, editing ingestible properties, and modifying verb properties.
- Ensure that the generated code adheres to the RimWorld coding conventions and follows best practices for maintainability and scalability.

### Mod Configuration
- Provide examples of code for creating and managing the mod configuration menu.
- Ensure that the generated code allows players to customize various aspects of the mod.

By following these guidelines and suggestions, developers can effectively utilize GitHub Copilot to enhance the development of the Researchable Stat Upgrades (Continued) mod for RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

