# GameOfLife - Developer Documentation

## Overview
**GameOfLife** is a configurable implementation of Conway's Game of Life and generalized cellular automata.  
The project allows for:

- Custom board sizes.
- Adjustable rules for birth, survival, and neighborhood radius.
- Edge wrapping (torus board).
- Step-by-step or continuous simulation with adjustable speed.
- Save/load of game states.

The codebase itself contains descriptive comments, providing documentation directly alongside the implementation.

## Table of Contents
1. [Project Structure](#project-structure)  
2. [Program](#program)  
3. [GameBoard](#gameboard)  
4. [Rule](#rule)  
5. [FileHandler](#filehandler)  
6. [GameOfLifeForm](#gameoflifeform)  
7. [Usage](#usage)  
8. [Misc](#misc)

## Project Structure

```
GameOfLife/
├─ Program.cs
├─ GameOfLifeForm.cs
├─ GameBoard.cs
├─ Rule.cs
├─ FileHandler.cs
└─ GameOfLifeForm.Designer.cs

````


## Program

This is the entry point of the app.

* Initializes the application and runs the main form.
* Uses Windows Forms for UI.

## GameBoard

### Class: `GameBoard`

Represents the cellular automaton board.
This class handles GoL logic such as counting neighbour cells and generating next generations.

#### Properties

* `Size (int Width, int Height)`: Board dimensions.
* `Board[bool]`: 2D array representing alive (`true`) or dead (`false`) cells.
* `Rule`: Current `Rule` object.
* `Generation`: Current generation counter.
* `Wrapping`: Enable/disable edge wrapping.

#### Methods

* `SetCell(x, y, state)`: Set cell alive/dead.
* `IsCellAlive(x, y)`: Returns cell state.
* `CountNeighbors(x, y)`: Counts alive neighbors considering radius and wrapping.
* `WillCellSurviveOrBeBorn(x, y)`: Checks if a cell will survive or be born next generation.
* `NextGeneration()`: Advances simulation by one generation.
* `Clear()`: Resets the board.
* `Randomize(float fillPercentage)`: Randomly sets cells alive based on probability.
* `SetSize((w,h))`: Resizes board while preserving existing cells.
* `SetRule(radius, (birthMin, birthMax), (survivalMin, survivalMax))`: Sets game rules.

### How is the next generation of cells created
New generations are created using the `NextGeneration()` method. This method first creates a new bool array `next` to store the upcoming generation’s cell states. It then iterates over all cells in the current `Board` and calls `WillCellSurviveOrBeBorn(x, y)` for each cell to determine whether it will be alive or dead in the next generation. `WillCellSurviveOrBeBorn` counts the number of alive neighbors using `CountNeighbors(x, y)` and applies the current `Rule`’s birth and survival ranges to decide the cell’s fate. After all cells are evaluated, `NextGeneration` replaces the old `Board` with the new `next` array. Finally, it increments the `Generation` counter by one.

## Rule

### Struct: `Rule`

Defines the rules of the cellular automaton.
A rule consists of:
- Radius: The distance to check for neighbors.
- Birth: A tuple defining the minimum and maximum number of neighbors required for a dead cell to become alive.
- Survival: A tuple defining the minimum and maximum number of neighbors required for a live cell to remain alive.

#### Fields

* `Radius`: Neighbor radius.
* `Birth (min, max)`: Range of neighbors for a dead cell to become alive.
* `Survival (min, max)`: Range of neighbors for a live cell to survive.



## FileHandler

### Class: `FileHandler`

Handles saving and loading boards.

#### Methods

* `SaveGame(GameBoard, string filePath)`: Saves board and rules in plain text.
* `LoadGame(string filePath)`: Loads board and rules, returns `GameBoard` or `null` if invalid.

#### File Format

`.golf` files are used to save boards and rules. \
It is a simple text format, first line specifies the size of the board, second line the rule. The rest is the saved board represented by 0s and 1s. A concrete example can be found in the [User Guide](docs/user.md) \
Lines starting with `#` are ignored.


## GameOfLifeForm

### Class: `GameOfLifeForm`

Includes methods for handling user input, rendering the board, and updating the UI.
The code is divided into regions for better organization.

#### Main Controls

* `board_panel`: Panel for rendering the board.
* `timer`: Controls simulation speed.
* `startstop_btn`: Toggles simulation.
* `step_btn`: Advances one generation.
* `clear_btn`: Clears the board.
* `noise_btn` / `noise_trackbar`: Randomizes board and select probability of each cell being alive.
* `speed_trackbar`: Adjust simulation speed.
* `wrapAround_checkbox`: Toggles edge wrapping.
* `spaceCells_checkBox`: Shows spacing between cells.
* `showNeigbourCount_checkbox`: Displays neighbor count in each cell.
* NumericUpDown controls for `Width`, `Height`, `Radius`, `Birth`, `Survival`.
* `save_btn` / `load_btn`: Save/load board state.

#### Rendering

* Uses an off-screen `Bitmap` buffer to reduce flicker.
* `CellWidth` and `CellHeight` are computed based on panel size and board dimensions. Resizing the window adjusts cell size.
* Optional display of neighbor count with color-coded text:
  * **Green**: Cell survives or will be born.
  * **Red**: Cell will die.

## Misc

The project is set up so that `dotnet run` uses the **Release** configuration by default, ensuring optimal performance. (See [GameOfLife.csproj](GameOfLife/GameOfLife.csproj))



## Other Resources
- [User Guide](docs/user.md)
- [Developer Guide](docs/programmer.md)
- [Examples](docs/examples.md)