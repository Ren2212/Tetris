# Tetris

A desktop implementation of the classic Tetris puzzle game, built with **C# and Windows Presentation Foundation (WPF)**. The project includes the seven standard tetromino shapes, a grid-based game engine, keyboard controls, a hold piece, next-piece preview, ghost-piece landing preview, row clearing, and a game-over/restart screen.

## Features

- Seven tetromino shapes: I, J, L, O, S, T, and Z.
- Move pieces horizontally and down the board.
- Rotate pieces clockwise and counter-clockwise.
- Soft drop and hard drop.
- Hold the current piece and swap it with the held piece (once per placed piece).
- Preview the upcoming piece.
- Ghost piece showing the projected landing position.
- Automatic piece movement with a delay that decreases as the score increases.
- Full-row detection and clearing.
- Game-over detection and a Play Again option.
- WPF interface with image-based tiles and background assets.

## Technology

- **C#**
- **.NET 5 for Windows** (`net5.0-windows`)
- **Windows Presentation Foundation (WPF)**
- **XAML** for the desktop interface
- Visual Studio solution and project files

No third-party NuGet package dependencies are declared in the project file.

## Repository Structure

```text
Tetris/
└── tetris/
    ├── C# Project-Tetris.pdf       # Supporting project documentation
    ├── position.cs                # Solution-level position class
    ├── position (2).cs             # Duplicate position source file
    ├── tetris.sln                  # Visual Studio solution
    └── tetris/
        ├── App.xaml
        ├── MainWindow.xaml         # Main game interface
        ├── MainWindow.xaml.cs      # Rendering, controls, and game loop
        ├── GameState.cs            # Game rules and state transitions
        ├── GameGrid.cs             # Board representation and row clearing
        ├── Block.cs                # Base tetromino behavior
        ├── BlockQueue.cs           # Random block selection
        ├── Iblock.cs
        ├── Jblock.cs
        ├── Lblock.cs
        ├── Oblock.cs
        ├── Sblock.cs
        ├── Tblock.cs
        ├── Zblock.cs
        ├── position.cs             # Grid coordinate representation
        └── Assets/                 # Background, block, tile, and icon images
```

## Getting Started

### Requirements

- Windows
- Visual Studio 2019 or later with the **.NET desktop development** workload, or a compatible .NET SDK that supports the project's target framework.
- .NET 5.0 Windows Desktop runtime/targeting pack.

> **Framework note:** The project currently targets .NET 5.0 for Windows. .NET 5 is out of support. For a new environment, consider retargeting the project to a supported .NET release with WPF enabled, after checking compatibility.

### Open and run in Visual Studio

1. Clone the repository:

   ```bash
   git clone https://github.com/Ren2212/Tetris.git
   ```

2. Open `tetris/tetris.sln` in Visual Studio.
3. Allow Visual Studio to restore project assets.
4. Set the `tetris` project as the startup project if it is not already selected.
5. Build and run the project.

### Build from the command line

From the repository root:

```powershell
cd tetris
dotnet build tetris.sln
dotnet run --project tetris/tetris.csproj
```

These commands assume that the required Windows WPF targeting/runtime components for the project's target framework are installed.

## Controls

| Key | Action |
| --- | --- |
| Left Arrow | Move the current piece left |
| Right Arrow | Move the current piece right |
| Down Arrow | Move the piece down one row |
| Up Arrow | Rotate clockwise |
| Z | Rotate counter-clockwise |
| C | Hold or swap the current piece |
| Space | Hard drop the piece |

The game window must have keyboard focus for key presses to be received.

## How the Game Works

### Board and pieces

The board is represented by a 22-row by 10-column grid. Each tetromino defines its tile positions for its available rotation states and a starting offset. The game state tracks the current piece, next-piece queue, held piece, score, and game-over status.

### Movement and collision checks

When a piece moves or rotates, the game checks whether all of its tiles still fit in empty board cells. If a move or rotation would overlap occupied cells or leave the board, the operation is reverted.

### Piece placement and row clearing

When a piece can no longer move down, it is placed into the grid. Full rows are cleared and the rows above them are shifted down. The score is increased by the number of rows cleared in that placement.

### Speed progression

The game loop automatically moves the current piece down. The delay starts at 1,000 milliseconds and decreases by 25 milliseconds for each score point, down to a minimum of 75 milliseconds.

### Hold and next-piece queue

The interface displays the next piece and the currently held piece. A piece can be held or swapped once before the next piece is placed. The queue selects randomly from the seven tetromino types and avoids selecting the same type consecutively.

## Implementation Notes

The source is organized around a small set of game components:

- `GameGrid` stores the board and implements full-row detection and clearing.
- `Block` provides shared movement, rotation, and reset behavior for tetromino subclasses.
- `BlockQueue` selects the upcoming piece.
- `GameState` implements movement validation, holding, dropping, placement, scoring, and game-over checks.
- `MainWindow` draws the board and pieces, handles keyboard input, and runs the timed game loop.

## Known Project Considerations

- The project targets the end-of-life .NET 5 Windows framework and may need retargeting for a current development environment.
- The repository contains both a solution-level `position.cs` and another `position.cs` inside the application project, plus a duplicate file named `position (2).cs`. Check project inclusion and namespaces if the compiler reports duplicate type definitions.
- The current score increases by the number of cleared rows, rather than using the more elaborate scoring tables found in some modern Tetris implementations.
- Piece selection is random and prevents the same shape from appearing twice in a row; it does not implement the traditional seven-bag randomizer.
- The game logic and controls are implemented in code; the project does not currently document automated tests.

## License

No license is currently specified in the repository. Unless a license is added, the project remains subject to the applicable default copyright rules.
