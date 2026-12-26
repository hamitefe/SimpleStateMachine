# Hamido.StateMachine

A small, generic, enum-based state machine for Unity. Each state is its own `MonoBehaviour`, and only the active one is enabled.

## Requirements

Unity 6.6 or newer, for built-in `Dictionary` serialization.

## Setup

**1. Define your states**

```csharp
public enum PlayerState { Idle, Run }
```

**2. Create the machine** (`PlayerMachine.cs`)

```csharp
using Hamido.StateMachine;

public class PlayerMachine : StateMachine<PlayerState, PlayerMachine> { }
```

**3. Create each state** (one file per class, e.g. `IdleState.cs`)

```csharp
using Hamido.StateMachine;
using UnityEngine;

public class IdleState : State<PlayerState, PlayerMachine>
{
    public override PlayerState Type => PlayerState.Idle;

    public override void OnEnter() { }
    public override void OnExit() { }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))   // uses the legacy Input Manager
            Machine.Transition(PlayerState.Run);
    }
}
```

`RunState` follows the same pattern.

**4. Configure in the Inspector**

1. Add `PlayerMachine` and your state components to a GameObject. `Machine` is filled in automatically if the machine is added first.
2. Add an entry to `Registry` for each enum value and assign the matching state.
3. Choose the default state.

## API

| Member | Description |
| --- | --- |
| `Transition(target)` | Exits the current state and enters `target`. Does nothing if already in it. |
| `State` | The current state component. |
| `OnBeforeTransition(old, current)` | Override to run code before a transition. |
| `OnAfterTransition(old, current)` | Override to run code after a transition. |

## Notes

- All registered states are disabled in `Awake`, and the default state is entered in `Start`.
- If you override or add `Awake` or `Start` in your machine, use `new` and call the base method.
- Every enum value you transition to needs a `Registry` entry.
- In the Editor, `OnValidate` tries to fix an entry whose state type doesn't match its key, using components on the same GameObject.