# Jackpot — Unity slot machine

A playable three-reel slot machine built in Unity for the Underpin Services Unity
Developer Intern assignment. The art, layout and UI follow the supplied pack: the
JACKPOT cabinet, four symbols, the pull lever, the gold buttons and the panel art.

## Running it

1. Open this folder as a project in Unity 2022.3 LTS or newer (Unity 6 opens it with
   the usual upgrade prompt).
2. On first import the project creates and opens `Assets/Scenes/Main.unity` by itself.
   If it is ever missing, use **Tools > Slot Machine > Rebuild Demo Scene**.
3. Press **Play**.

There is nothing to wire up: the camera, canvas, reels and HUD are built at runtime,
and the game also starts from an empty scene, because the bootstrap installs itself
after any scene loads.

**Controls**

| Action | Input |
| --- | --- |
| Spin | Click the cabinet or the lever, or press Space / Enter |
| Change bet | Click 10 G / 50 G / 100 G, or press 1 / 2 / 3 |
| Payouts | The PAYTABLE button |
| Close a dialog | The X button, or Escape |

## What the brief asked for

| Requirement | Where it is met |
| --- | --- |
| Winning logic — a win when all slots share a symbol | `PaylineEvaluator`: three identical symbols across the three reels on a line |
| Smooth reel animations | `ReelView.SpinTo`: the strip scrolls with a cubic ease-out and stops on an exact cell boundary; the three reels stop 0.35 s apart |
| Clean symbol display | Symbols are laid out on the art's own grid, one per cell, with the window mask trimming the edges |
| Randomised outcomes | `IRandomSource` / `SeededRandomSource`: a uniform stop index per reel per spin, with no memory of the last spin |
| Winning combinations and payouts | Three paylines (top, middle, bottom) with a per-symbol multiplier, shown in the in-game paytable |
| Bonus features (optional) | Jackpot on three sevens on the middle line, an out-of-credits top-up dialog, and a bet range of 10 / 50 / 100 G |

## The game

* Three reels, three visible rows, three paylines.
* Each reel is a virtual strip of 32 stop positions. A spin picks one stop per reel and
  the window shows the three symbols from that position, wrapping around the ring.
* A line pays when all three reels show the same symbol on that row.

| Symbols | Three of a kind pays |
| --- | --- |
| BAR | 2× bet |
| Bell | 4× bet |
| Cherry | 7× bet |
| Seven | 28× bet |

Multipliers are per line and are added together when more than one line wins, so the
biggest single spin in the table below is 34× the bet.

**Return and frequency** (every one of the 32³ = 32,768 stop combinations is
enumerated, so these are exact rather than simulated):

| Measure | Value |
| --- | --- |
| Return to player | 96.68% |
| Spins that pay something | 22.19% |
| Biggest single payout | 34× bet |
| Jackpot (three sevens, middle line) | 1 in 512 spins |
| Starting credits | 500 G |

The check can be re-run with the harness in `tools/rtp-check` (`dotnet run` there).
The engine files it compiles are the same ones the game uses.

### Fairness notes

* Every reel draws its stop from `System.Random` with no weighting, so all 32 stops on
  every reel are equally likely.
* A spin never depends on the previous one; there is no near-miss logic and no
  compensation for losses.
* `SeededRandomSource` takes a seed so a run can be reproduced exactly, which is how the
  paytable was verified. The game itself uses the unseeded constructor.
* The strips have no two neighbouring positions holding the same symbol, so a single
  stop never shows the same symbol twice in one column.

## How the code is put together

```
Assets/Scripts
├── Core                 game rules, no UnityEngine
│   ├── SymbolType, SymbolDefinition, SymbolCatalog     symbols and their payouts
│   ├── ReelStrips                                      the three virtual strips
│   ├── Payline, Paylines, LineWin, SpinResult          results of a spin
│   ├── PaylineEvaluator                                which lines paid
│   ├── IRandomSource, SeededRandomSource               randomness behind an interface
│   └── SlotMachineEngine                               wallet + spin cycle
├── Presentation         everything that touches the screen
│   ├── SlotMachineBootstrap   camera, event system, canvas; auto-installs on Play
│   ├── SlotMachineView        builds the screen and runs the spin state machine
│   ├── ReelView               one reel: masked window, scrolling strip
│   ├── LeverView              the pull handle
│   ├── ArtLibrary             loads and slices the art
│   └── UiFactory              small uGUI helpers
└── Editor
    ├── DemoSceneSetup         creates Assets/Scenes/Main.unity on first open
    └── ArtImportSettings      forces the art to import as sprites
```

The engine knows nothing about Unity: it takes a bet, returns a `SpinResult`, and the
view animates the reels to match the stop indices it was given. That split is why the
paytable can be checked headlessly, and it keeps the rules in one readable place.

### Art handling

All art is used as supplied. Two pieces are sprite sheets and are cut at runtime by
`ArtLibrary.Slice`:

* `slot-machine2` holds the lever as a knob and a shaft, which are separated so the knob
  can travel down the shaft when pulled.
* `Yes_No_Btn` holds the YES and NO buttons used by the out-of-credits dialog, and
  `slot_machine_buttons-02` holds the close button.

Reel windows, lever and the message display are positioned from the art's own pixel
coordinates (see the constants at the top of `SlotMachineView`), so they stay inside the
cabinet frame at any resolution instead of being nudged by hand.

`docs/layout-preview.png` is a layout reference rendered from those same constants, not
a capture of the running game.

## Possible next steps

* Sound: a click on the lever, a rising tick while the reels turn, a win sting.
* Scatter symbols and a free-spin round, which the current strip structure already
  supports without touching the engine.
* A WebGL build published alongside the project so the game can be played without Unity.
