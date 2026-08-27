# FinkGames Press Show

A reusable hold-and-toggle reveal interaction system for Unity.

## Components

- `HoldArea`
  - Detects whether the user is holding the required area.

- `ToggleArea`
  - Detects presses on the reveal area.

- `PressShowController`
  - Controls the open/closed state.
  - Content can only be opened while `HoldArea` is being held.
  - Releasing the hold area automatically closes the content.

## Namespace

```csharp
using FinkGames.PressShow;