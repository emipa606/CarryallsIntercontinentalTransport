.github/copilot-instructions.md

# Carryalls | Intercontinental Transport (Continued) GitHub Copilot Instructions

## Mod Overview and Purpose

Carryalls | Intercontinental Transport (Continued) is a RimWorld mod that introduces several types of VTOL aircrafts designed for intercontinental transport. This mod serves as an update to the original Carryalls mod and adds new features while working with the Transport Shuttle Standalone mod.

## Key Features and Systems

- **Standard Carryall**: A minor replica model of the standard space shuttle from the stellar empire, with no orbital navigation capabilities.
- **Ox Carryall**: A rare model used by ancient civilizations for mass transportation, equipped with a small turret.
- **Vertigo Carryall**: A rare model optimized for assault operations, equipped with a minigun turret.
- **Kirov Airship**: An airship model used by ancient civilizations that can cross sea and mountains unaffected by terrain.

The mod also includes features such as turrets, drop zones, and various art assets inspired by Command and Conquer.

## Coding Patterns and Conventions

- **C# Files**: The mod uses C# to define various components, properties, and behaviors for the carryall aircrafts. Key files include:
  - `CompProperties_Carryall.cs`
  - `CarryallArrivalAction_LandInSpecificCell.cs`
  - `BomberSkyfallerMaker.cs`
  - `BomberSkyfaller.cs`
  - `BombingType.cs`

- **XML Integration**: The mod uses XML to define various game elements such as damage definitions, research projects, sound definitions, and thing definitions. Key files include:
  - `Damages_Carryall.xml`
  - `Research.xml`
  - `World_Oneshots_Misc.xml`
  - `Buildings_Carryalls.xml`
  - `Things_Carryalls.xml`

- **Harmony Patching**: The mod uses Harmony, a popular patching library for RimWorld mods, to integrate with vanilla game mechanics and other mods. This ensures compatibility and allows for custom behavior modifications.

## XML Integration

- **DamageDefs**: Define damage types and fleck effects for the carryall aircrafts.
- **Research**: Define research projects required to unlock the carryall aircrafts.
- **SoundDefs**: Define sound effects for various carryall actions.
- **ThingDefs**: Define the properties and behaviors of the carryall aircrafts, including turrets and drop zones.

## Harmony Patching

Harmony is used extensively in the mod to patch vanilla game methods and other mods. This allows the mod to:

- Integrate with the Transport Shuttle Standalone mod.
- Modify game mechanics such as item recognition and turreted behavior.
- Ensure compatibility with recommended mods like Better Explosions and Set Up Camp.

## Suggestions for Copilot

When using GitHub Copilot to assist with Carryalls | Intercontinental Transport, consider the following:

- **Focus on C# Files**: When generating code snippets, prioritize C# files as they contain the core logic for the carryall aircrafts.
- **Utilize XML Templates**: When generating XML files, use templates that follow the mod's XML structure and conventions.
- **Integrate Harmony Patches**: When generating Harmony patches, ensure they are compatible with the mod's existing patches and do not conflict with other mods.
- **Follow Coding Conventions**: Adhere to the mod's coding patterns and conventions to maintain consistency and readability.
- **Test and Validate**: After generating code snippets, thoroughly test and validate them within the RimWorld game environment to ensure they function as intended.

By following these guidelines, you can effectively use GitHub Copilot to enhance and maintain the Carryalls | Intercontinental Transport mod.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

