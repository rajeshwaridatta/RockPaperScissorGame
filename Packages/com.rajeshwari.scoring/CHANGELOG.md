# Changelog

## [0.1.0] - Unreleased
### Added
- `IScoreService` and `ScoreService`: generic named integer scores with `Get`, `Set`, `Add`, `Reset` and `Flush`, lazy loading, caching and overflow clamping.
- `Changed` event with `ScoreChanged` data.
- `IScoreStorage` persistence interface and `ScoreStorageException`.
- `InMemoryScoreStorage`.
- `PlayerPrefsScoreStorage` with optional key mapping and session-level key collision protection.
- `Scoring.Core` (no engine references) and `Scoring.Unity` assembly definitions.
- Edit Mode tests and documentation.
