# Colony Leadership (Continued) GitHub Copilot Instructions

This mod, Colony Leadership (Continued), is an update to Nandonalts' original mod. It adds leadership, elections, and teaching systems to RimWorld. This document provides guidelines for using GitHub Copilot to assist with coding and XML integration in this mod project.

## Mod Overview and Purpose

**Purpose**: The mod allows players to elect specialized leaders with increased stats and the capacity to teach other colonists. It introduces different leadership types (e.g., Democracy and Dictatorship) and a teaching system where leaders can hold lessons.

## Key Features and Systems

### Leadership Types
- **Democracy**: Leaders are elected by vote.
- **Dictatorship**: Players select leaders and make rules without elections.

### Elections
- Players can manage leaders through a new "Leadership" main tab.
- Ballot boxes gather colonists for elections.
- Elections can be held on day 1, 7, or 15 of each season.

### Leaders
- Leaders have stat buffs, improved trading, gift impact, and chance to recruit prisoners.
- Leaders emit an aura of stat-buffs to nearby colonists.
- Leadership level is calculated based on colonist opinions and skill levels.

### Leader Types
- **Botanist**: Specialized in growing, medicine, and animals.
- **Warrior**: Specialized in shooting and melee.
- **Carpenter**: Specialized in crafting, mining, and art.
- **Scientist**: Specialized in research.

### Teaching and Lessons
- New buildable objects: teaching table, chalkboard, and globe.
- Leaders can hold lessons, teaching skills specialized in.

## Coding Patterns and Conventions

### C# Coding Patterns
- **Mod Classes**: Mod classes are typically structured to handle initialization, configuration, and save/load operations.
- **Building PlaceWorkers**: Custom place workers for buildings (e.g., `PlaceWorker_TeachingSpot`, `PlaceWorker_BallotBox`) handle placement logic.
- **Configuration Management**: Configuration classes (e.g., `ColonyLeadershipConfiguration`) manage mod settings.
- **Custom Duties and Designations**: Custom duty and designation definitions are created to extend RimWorld functionality.

### XML Conventions
- **Defs**: XML definitions for various game elements like needs, duties, designation categories, and room roles.
- **Main Buttons**: XML definitions for adding custom buttons to the game interface.
- **Designation Categories**: XML definitions for creating new categories for designations.

## XML Integration

### XML Files
- **DesignationDefs/DesignationCategories.xml**: Defines new designation categories.
- **Misc/MainButtons/MainButton.xml**: Defines new main buttons for the game interface.
- **Duties/Duties_Gatherings.xml**: Defines custom duties for gatherings.
- **NeedDefs/Needs.xml**: Defines new needs.
- **Rooms/RoomRoles.xml**: Defines new room roles.

### XML Integration Best Practices
- **Consistent Naming**: Use consistent naming conventions for XML elements to improve readability and maintainability.
- **Documentation**: Add comments and documentation within XML files to explain the purpose of each definition.
- **Validation**: Use XML validation tools to ensure that your XML files are well-formed and conform to the expected schema.

## Harmony Patching

### Harmony Patching Best Practices
- **Patch Naming**: Name your patches clearly and descriptively to understand their purpose.
- **Avoid Conflicts**: Ensure that your patches do not conflict with other mods by using unique identifiers.
- **Testing**: Thoroughly test your patches to ensure they work as expected without introducing bugs.

## Suggestions for Copilot

### General Tips
- **Code Completion**: Use Copilot to complete code snippets, especially when working on new features or fixing bugs.
- **Refactoring**: Leverage Copilot to refactor existing code to improve readability and maintainability.
- **Documentation**: Use Copilot to generate comments and documentation for new or updated code.

### Specific Use Cases
- **Adding New Features**: When adding new features, use Copilot to generate initial code structures and logic.
- **Fixing Bugs**: When fixing bugs, use Copilot to identify potential solutions and suggest code changes.
- **Mod Configuration**: Use Copilot to generate configuration management code for mod settings.

## Conclusion

The Colony Leadership (Continued) mod extends RimWorld with a rich set of leadership, election, and teaching systems. By following these coding patterns, conventions, and integration guidelines, you can effectively use GitHub Copilot to enhance your modding experience. Remember to always test your changes thoroughly and ensure compatibility with other mods.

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

