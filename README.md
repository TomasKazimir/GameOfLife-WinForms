# Final Project: Game of Life

Author: Tomas Kazimir \
Date: LS 8/23/2025


## Specification

This project is an implementation of Conway's Game of Life with extended rule customization. The application allows users to simulate cellular automata on a grid, where each cell can be alive or dead. Users can interactively set the initial state, adjust simulation speed, randomize the board, and modify the rules for cell birth and survival, including the neighborhood radius. The simulation supports wrap-around edges and displays neighbor counts for each cell.

Users can also save and load board states, and the application provides a graphical user interface for easy interaction. It is made with C# using Windows Forms.

## Installation and Running

This project is written in C# and targets .NET 9 with Windows Forms.

To run the program:

1. Make sure you have [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.
2. Open a terminal and navigate to the `GameOfLife` folder.
3. Run the following command: 
```
dotnet run
```
4. The application will start, and you can interact with the Game of Life simulation.

You can also build the project using Visual Studio or any compatible IDE that supports .NET 9 and Windows Forms. Solution files and project files are included for easy setup.

## Documentation

For detailed documentation on how to use the application, refer to the `docs` folder in the project directory or use the links below:
- [User Guide](docs/user.md)
- [Developer Guide](docs/programmer.md)
- [Examples](docs/examples.md)