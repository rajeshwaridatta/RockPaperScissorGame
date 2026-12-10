# Scoring

Generic named integer scores with change events and replaceable persistence, for Unity.

- A score is an `int` identified by a string your game chooses. New score types need no package changes.
- `Scoring.Core` is pure C#. `Scoring.Unity` adds a PlayerPrefs storage.
- No MonoBehaviour, singleton or static state. No dependencies.

Version 0.1.0. Developed with Unity 6000.5.

## Installation
Copy the `com.rajeshwari.scoring` folder into your project's `Packages/` folder. Unity picks it up as an embedded package. Both assemblies are auto-referenced.

## Quick start
```csharp
using Rajeshwari.Scoring;
using Rajeshwari.Scoring.UnityIntegration;
using TMPro;
using UnityEngine;

// GameScores.cs: your composition root
public class GameScores : MonoBehaviour
{
    private IScoreService scores;
    public IScoreService Scores => scores ??= new ScoreService(new PlayerPrefsScoreStorage());

    public void EnemyDestroyed()
    {
        Scores.Add("enemies_destroyed", 1);
        Scores.Flush(); // a real game might flush only at the end of a run
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Scores.Flush();
    }
}

// KillCountLabel.cs
public class KillCountLabel : MonoBehaviour
{
    [SerializeField] private GameScores game;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        game.Scores.Changed += OnChanged;
        Show(game.Scores.Get("enemies_destroyed"));
    }

    private void OnDisable() => game.Scores.Changed -= OnChanged;

    private void OnChanged(ScoreChanged change)
    {
        if (change.Id == "enemies_destroyed") Show(change.Current);
    }

    private void Show(int value) => label.text = value.ToString();
}
```
Error handling is omitted for brevity.

## API
| Member | Behavior |
|---|---|
| `Get(id)` | The score; 0 if never saved. |
| `Set(id, value)` | Sets the score. |
| `Add(id, amount)` | Adds (amount may be negative) and returns the new value. Clamps at `int.MinValue` / `int.MaxValue`. |
| `Reset(id)` | Same as `Set(id, 0)`. |
| `Flush()` | Makes saved values durable. |
| `Changed` | Raised with `Id`, `Previous`, `Current` after a real change. |

Ids are case-sensitive and not trimmed. A null, empty or whitespace id throws `ArgumentException`. Negative scores are allowed; limits such as "never below zero" are game rules. If a value would not change, nothing is saved and no event is raised.

**Initialization:** there is no `Initialize` call. Each score loads on first use and is then cached.

**Storages:** `PlayerPrefsScoreStorage`, `InMemoryScoreStorage` (nothing persisted), or your own `IScoreStorage`. `TryLoad` must return `false` only when nothing is stored, and must throw on failure.

## Save vs Flush
Every change calls the storage's `Save` at once. With PlayerPrefs this only stages the value in memory: it is **not** guaranteed to be on disk and can be lost if the app is killed. `Flush()` writes it. Nothing flushes automatically, so call it after a batch of changes and in `OnApplicationPause(true)`.

`Flush()` calls `PlayerPrefs.Save()`, which writes **all** staged PlayerPrefs changes, including ones made by unrelated code in your game.

## Errors
Storage problems throw `ScoreStorageException`, with the original error as `InnerException`.

| Failure | Result |
|---|---|
| Load | Nothing cached or written, so saved data is not overwritten. The next call retries. |
| Save | Value unchanged, no event. |
| Flush | Values stay as they are. Call `Flush()` again to retry. |

## PlayerPrefs keys
The default key is `"score." + id`. To keep keys that exist in saved games, pass a mapping:

```csharp
var storage = new PlayerPrefsScoreStorage(id => id == "coins" ? "OldCoinKey" : "score." + id);
```

- **Keep the mapping deterministic across sessions and app updates.** The same id must always give the same key, otherwise the saved score appears to be lost. The adapter calls the mapping once per id and keeps that result, but cannot check it against earlier sessions.
- Two ids mapped to one key are rejected with `ScoreStorageException`, but only for ids used during that adapter's lifetime.
- Collisions with keys written by other code, or with ids not yet used, are your responsibility.
- A key holding a non-integer value cannot be detected and reads as 0.

## Limitations
- **Main thread only;** not thread-safe.
- **One `ScoreService` per storage.** Values are cached, so a second service, or other code writing the same keys, leads to stale values.
- **Multi-score updates are not atomic.** Each score is saved separately; a failure part-way leaves earlier updates applied.
- **Subscriber exceptions:** the change is already stored when `Changed` fires. A throwing handler leaves the score correct, but the exception reaches the caller and later handlers are skipped.
- **Nested changes:** a handler that changes a score raises a nested event, so later handlers can receive the outer, older values after the newer ones.

## Tests
Open **Window > General > Test Runner > EditMode** and run `Scoring.Tests`. If the tests are not listed, add `"testables": ["com.rajeshwari.scoring"]` to your project's `Packages/manifest.json`.

The PlayerPrefs tests use the real store with unique keys and delete only those keys. They call `PlayerPrefs.Save()`, and they do not prove that data survives an app restart.
