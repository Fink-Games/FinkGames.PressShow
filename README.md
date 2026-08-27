# FinkGames Press Show

A reusable hold-and-toggle reveal interaction system for Unity.

## Installation

Open Unity Package Manager:

```text
Window → Package Manager
```

Click the `+` button and select:

```text
Add package from git URL...
```

Enter:

```text
https://github.com/Fink-Games/FinkGames.PressShow.git
```

For a specific version:

```text
https://github.com/Fink-Games/FinkGames.PressShow.git#v0.1.0
```

## Components

### HoldArea

Detects whether the user is holding the required area.

### ToggleArea

Detects presses on the reveal area.

### PressShowController

Controls the reveal state.

* Content can only be opened while `HoldArea` is being held.
* Releasing the hold area automatically closes the content.
* Pressing the toggle area again closes the content.

## Namespace

```csharp
using FinkGames.PressShow;
```

## Basic Usage

1. Add `HoldArea` to the area the player must hold.
2. Add `ToggleArea` to the reveal button or area.
3. Add `PressShowController`.
4. Assign the `HoldArea` and `ToggleArea` references in the Inspector.
5. Subscribe to `OnOpened`, `OnClosed`, or `OnStateChanged` to control your UI.

## Requirements

* Unity 6 or newer
* Unity UI EventSystem
