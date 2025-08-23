# User Guide: Game of Life

## Overview

Game of Life is a Windows Forms application that simulates Conway's Game of Life with extended rule customization. You can interactively create, modify, and run cellular automata simulations, adjust rules, randomize the board, and save/load your work.

## How to Run

1. Ensure you have [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.
2. Open a terminal and navigate to the `GameOfLife` folder.
3. Run:
```bash
dotnet run
```
4. The application will launch and you can start tinkering.

## Controls

Upon launching the application, you will see a square region representing the Game of Life board.

On the right side, there are controls for running simulations, adjusting speed, customising rules, resizing the board and saving/loading board states+rules. \
Controls are intuitive and designed to be played with! Experiment with different configurations and see the board evolve.

---
Below is a description of all the controls:
#### Main controls section
- **Start simualtion** button: Begin or pause the simulation.
- **Advance one step** button: Advance the simulation by one step when paused.
- **Clear game board** button: Reset the board to all dead cells.
- **Insert noise** button: Randomly populate the board with live cells. Percentage of live cells can be adjusted by the slider below.
- **Board wraps around** checkbox: Enable or disable wrap-around edges for the board. With this enabled, cells on the edges will interact with cells on the opposite edge. Especially fun with gliders.
- **Show neighbor count** checkbox: Toggle the display of neighbor counts for each cell. This helps visualize how many live neighbors each cell has.
	- Note: This feature may slow down the simulation on larger boards.
	- Red numbers indicate that the cell will be dead in the next generation. Green numbers indicate that the cell will be alive.
- **Simulation speed** slider: Adjust the speed of the simulation. The higher the value, the longer the delay between simulation steps.

#### Rule customization section
- **Radius**: Set the neighborhood radius for cell interactions. The default is 1, meaning only immediate neighbors are considered.
- **Survival** range: Set the range of live neighbors required for a cell to survive. For example, if set to 2-3, a cell will survive if it has 2 or 3 live neighbors.
- **Birth** range: Set the range of live neighbors required for a dead cell to become alive. For example, if set to 3, a dead cell will become alive if it has exactly 3 live neighbors.
- **Apply rules** button: Apply your rule settings changes to the simulation.

#### Resize section
- **Board width**: Set the number of cell coulumns on the board. (limited to 10-1000)
- **Board height**: Set the number of cell rows on the board. (limited to 10-1000)
- **Auto-adjust cell width** button: Automatically change the width of cells to match their height
- **Auto-adjust cell hieght** button: Automatically change the height of cells to match their width
- **Show whitespace between cells** checkbox: Whether to show a 1-pixel thick gap between rendered cells.

#### Info section
- **Board size**: Displays the current size of the board in cells.
- **Alive/Total**: Shows the number of alive cells and the total number of cells on the board.
- **Generation**: Displays the current generation number of the simulation. Resets to 0 when the board is cleared or noise is inserted.

#### Save/Load section
- **Save** button: Save the current board state to a file.
- **Load** button: Load a previously saved board state from a file.

## .golf File format
The custom `.golf` file format is a simple text format used to save the state of the Game of Life board. It contains the following information:
- **Board size**: The dimensions of the board in cells (width and height).
- **Rule**: The current rule settings, including neighborhood radius, survival range, and birth range.
- **Cells**: A grid representation of the board, where each cell is either alive (1) or dead (0).

**Example**:
```
# smile.golf file - Game of Life board with cells forming a smiley face, using standard rule
10 10
1 3 3 2 3
0000000000
0000000000
0001001000
0001001000
0000000000
0010000100
0001111000
0000000000
0000000000
0000000000
```

Lines starting with `#` are ignored. Spaces separate values. Newlines separate rows of the board.
The first line contains the board size (width and height). \
The second line contains the rule settings: radius, survival range lower and upper bound, and birth range lower and upper bound. \
The ten subsequent lines represent the board state, where `0` indicates a dead cell and `1` indicates a live cell.

Any deviation from this format may result in an error when loading the file. Ensure that the file adheres to the specified structure.

## Other Resources
- [User Guide](docs/user.md)
- [Developer Guide](docs/programmer.md)
- [Examples](docs/examples.md)


