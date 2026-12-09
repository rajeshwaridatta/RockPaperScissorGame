# Scoring

Generic named integer scores with change events and replaceable persistence.

**Status: version 0.1.0, package skeleton only.** The runtime code is not implemented yet, so there is nothing to use.

## Planned layout
- `Runtime/Core` (`Scoring.Core`): pure C#, no Unity references. Score service, storage interface, in-memory storage.
- `Runtime/Unity` (`Scoring.Unity`): Unity adapter, a PlayerPrefs storage.

## Planned documentation
This file will describe the API, initialization, the difference between `Save` and `Flush`, non-atomic multi-score updates, event subscriber exceptions, single-service ownership, main-thread use and key-mapping responsibility.
