
# Unity AI Development Guidelines

## Project Context
- Unity version: 6000.5.7f1
- Language: C#
- Render pipeline: Built-in
- Game: Rock Paper Scissors Lizard Spock
- Platform: Mobile
- UI: uGUI and TextMeshPro

## Architecture
- Inspect existing code before implementing changes.
- Preserve existing gameplay rules unless explicitly requested.
- Follow SOLID principles without overengineering.
- Prefer composition over unnecessary inheritance.
- Separate gameplay logic from UI and presentation.
- Use ScriptableObjects for configurable static data.
- Keep reusable business logic independent of MonoBehaviour where practical.

## Unity Standards
- Use APIs compatible with the installed Unity version.
- Respect Unity main-thread restrictions.
- Avoid unnecessary allocations in Update.
- Subscribe and unsubscribe from events correctly.
- Prevent duplicate event invocations.
- Handle coroutine lifecycle correctly.
- Prefer private serialized fields.

## Implementation Rules
- Plan complex features before implementation.
- Make minimal, focused changes.
- Never refactor unrelated systems without approval.
- Do not install packages without permission.
- Do not modify scenes, prefabs or project settings without approval.
- Preserve existing Unity asset GUIDs and references.
- Do not introduce additional singletons unnecessarily.
- Do not commit, push or switch Git branches without permission.

## Quality and Testing
- Validate inputs and edge cases.
- Add tests for critical gameplay logic where practical.
- Review changes for regressions.
- Never claim compilation or tests passed unless verified.

## Communication
- Explain the implementation plan before editing.
- List every file created or modified.
- Explain important architectural decisions.
- Provide Unity Inspector setup instructions when needed.
- Provide manual testing steps after implementation.
- Clearly distinguish assumptions from verified findings.

## Security
- Never expose credentials or signing keys.
- Ignore generated folders such as Library, Temp, Logs, obj and .vs.
- When reading external application logs,
  extract only relevant errors and stack traces.
- Never output authentication tokens, API keys,
  passwords or session credentials.
