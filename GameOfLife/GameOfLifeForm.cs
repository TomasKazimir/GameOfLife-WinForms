namespace GameOfLife
{
    /// <summary>
    /// Main form for the Game of Life application.
    /// Provides UI for controlling the simulation, rendering the game board,
    /// and displaying information about the current state.
    /// </summary>
    public partial class GameOfLifeForm : Form
    {
        /// <summary>
        /// The current game board instance.
        /// </summary>
        GameBoard gameBoard;

        /// <summary>
        /// Bitmap buffer for rendering the game board graphics.
        /// </summary>
        Bitmap buffer;

        /// <summary>
        /// Width of each cell in pixels.
        /// </summary>
        public float CellWidth => (float)board_panel.Width / gameBoard.Size.Width;

        /// <summary>
        /// Height of each cell in pixels.
        /// </summary>
        float CellHeight => (float)board_panel.Height / gameBoard.Size.Height;

        /// <summary>
        /// Initializes a new instance of the GameOfLifeForm class.
        /// </summary>
        public GameOfLifeForm()
        {
            InitializeComponent();
            EnableDoubleBuffer();  // Enable double buffering to reduce flickering

            Rule defaultRule = new(1, (3, 3), (2, 3));
            gameBoard = new GameBoard((100, 100));
            gameBoard.SetRule(defaultRule);
            gameBoard.UseRadiusNeighborOffsets();
            buffer = new Bitmap(board_panel.Width, board_panel.Height);
        }

        /// <summary>
        /// Handles the Tick event of the timer.
        /// Advances the simulation by one generation, renders the board, and updates the information group.
        /// </summary>
        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            gameBoard.NextGeneration();
            RenderBoard();
            UpdateInfoGroup();
        }

        #region Graphics
        /// <summary>
        /// Renders the current state of the game board onto the buffer and invalidates the panel to trigger a repaint.
        /// </summary>
        private void RenderBoard()
        {
            using (Graphics g = Graphics.FromImage(buffer))
            {
                int space = spaceCells_checkBox.Checked ? 1 : 0;
                List<RectangleF> aliveCellsRectangles = [];
                for (int y = 0; y < gameBoard.Size.Height; y++)
                    for (int x = 0; x < gameBoard.Size.Width; x++)
                        if (gameBoard.IsCellAlive(x, y))
                            aliveCellsRectangles.Add(new RectangleF(x * CellWidth + space, y * CellHeight + space, CellWidth - space, CellHeight - space));

                g.Clear(Color.White);                // clear background
                if (aliveCellsRectangles.Count > 0)  // draw alive cells
                    g.FillRectangles(Brushes.Black, aliveCellsRectangles.ToArray());

                if (showNeighborCount_checkbox.Checked && aliveCellsRectangles.Count > 0)
                    DrawNeighborCounts(g);           // overlay neighbor counts
            }
            board_panel.Invalidate();
        }

        private void DrawGrid(Graphics g)
        {
            using Pen pen = new(Color.LightGray);
            for (int x = 0; x <= gameBoard.Size.Width; x++)
            {
                float xPos = x * CellWidth;
                g.DrawLine(pen, xPos, 0, xPos, board_panel.Height);
            }
            for (int y = 0; y <= gameBoard.Size.Height; y++)
            {
                float yPos = y * CellHeight;
                g.DrawLine(pen, 0, yPos, board_panel.Width, yPos);
            }
        }

        /// <summary>
        /// Draws the neighbor counts on each cell with non-zero neighbors 
        /// </summary>
        /// <param name="g"></param>
        private void DrawNeighborCounts(Graphics g)
        {
            for (int y = 0; y < gameBoard.Size.Height; y++)
            {
                for (int x = 0; x < gameBoard.Size.Width; x++)
                {
                    int neighbors = gameBoard.CountNeighbors(x, y);
                    if (neighbors == 0 && !gameBoard.IsCellAlive(x, y))
                        continue;
                    Brush brush = gameBoard.WillCellSurviveOrBeBorn(x, y)
                        ? Brushes.Green : Brushes.Red;
                    string text = neighbors.ToString();
                    float scale = neighbors >= 10 ? 0.6f : 1f; // resize font for two-digit numbers
                    using Font font =
                        new("Consolas",
                        Math.Min(CellWidth, CellHeight) * scale);
                    SizeF renderSize = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                        x * CellWidth + (CellWidth - renderSize.Width) / 2,
                        y * CellHeight + (CellHeight - renderSize.Height) / 2);
                }
            }
        }

        /// <summary>
        /// Handles the Paint event of the board panel.
        /// Renders the current game state by drawing the off-screen buffer 
        /// onto the panel at coordinates (0, 0).
        /// </summary>
        private void BoardPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(buffer, 0, 0);
        }

        /// <summary>
        /// Enables double buffering on the board panel to reduce flickering during rendering.
        /// </summary>
        private void EnableDoubleBuffer()
        {
            var DoubleBuffered =
                typeof(Panel).GetProperty(
                    "DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
            DoubleBuffered?.SetValue(board_panel, true, null);
        }
        #endregion

        #region Board Panel
        /// <summary>
        /// Handles the MouseMove event of the board panel by forwarding the event
        /// to <see cref="MouseOverPanel"/> for cell updates.
        /// </summary>
        private void BoardPanel_MouseMove(object sender, MouseEventArgs e)
        {
            MouseOverPanel(sender, e);
        }

        /// <summary>
        /// Handles the MouseDown event of the board panel by forwarding the event
        /// to <see cref="MouseOverPanel"/> for cell updates.
        /// </summary>
        private void BoardPanel_MouseDown(object sender, MouseEventArgs e)
        {
            MouseOverPanel(sender, e);
        }

        /// <summary>
        /// Processes mouse input over the board panel to update cell states.
        /// 
        /// Converts the mouse position to board coordinates and toggles the cell
        /// under the cursor:
        /// - Left click (or drag with left button): set cell alive.
        /// - Right click (or drag with right button): set cell dead.
        /// 
        /// If the simulation timer is not running, or the cell state under the cursor changed,
        /// board is re-rendered and the info panel is updated.
        /// </summary>
        private void MouseOverPanel(object sender, MouseEventArgs e)
        {
            int x = (int)(e.X / CellWidth);
            int y = (int)(e.Y / CellHeight);

            // Ignore if mouse is outside board boundaries
            if (x < 0 || x >= gameBoard.Size.Width || y < 0 || y >= gameBoard.Size.Height)
                return;

            bool oldCellState = gameBoard.IsCellAlive(x, y);

            if (e.Button == MouseButtons.Left)
                gameBoard.SetCell(x, y, true);
            else if (e.Button == MouseButtons.Right)
                gameBoard.SetCell(x, y, false);

            if (!timer.Enabled || oldCellState != gameBoard.IsCellAlive(x, y))
            {
                RenderBoard();
                UpdateInfoGroup();
            }
        }

        /// <summary>
        /// Handles the SizeChanged event of the board panel.
        /// If the panel has a valid size, resizes the buffer to match the new dimensions and re-renders the board.
        /// </summary>
        private void BoardPanel_SizeChanged(object sender, EventArgs e)
        {
            if (board_panel.Width > 0 && board_panel.Height > 0)
            {
                buffer = new Bitmap(board_panel.Width, board_panel.Height);
                RenderBoard();
            }
        }
        #endregion

        #region Controls
        /// <summary>
        /// Handles the Click event of the start/stop button.
        /// Toggles the simulation state by starting or stopping the timer,
        /// </summary>
        private void StartStopBtn_Click(object sender, EventArgs e)
        {
            if (timer.Enabled)
            {
                timer.Stop();
                startstop_btn.Text = "Start simulation";
                startstop_btn.BackColor = Color.LightGreen;
            }
            else
            {
                timer.Start();
                startstop_btn.Text = "Stop simulation";
                startstop_btn.BackColor = Color.LightCoral;
            }
        }

        /// <summary>
        /// Handles the Click event of the step button.
        /// Advances the simulation by one generation and renders the board if the timer is not running.
        /// </summary>
        private void StepBtn_Click(object sender, EventArgs e)
        {
            if (timer.Enabled) return; // Prevent stepping while timer is running
            gameBoard.NextGeneration();
            RenderBoard();
            UpdateInfoGroup();
        }

        /// <summary>
        /// Handles the Click event of the clear button.
        /// Clears the game board, renders it, and updates the information group.
        /// </summary>
        private void ClearBtn_Click(object sender, EventArgs e)
        {
            gameBoard.Clear();
            RenderBoard();
            UpdateInfoGroup();
        }

        /// <summary>
        /// Handles the Click event of the noise button.
        /// Randomizes the game board based on the noise trackbar value,
        /// renders the board, and updates the information group.
        /// </summary>
        private void NoiseBtn_Click(object sender, EventArgs e)
        {
            gameBoard.Randomize((float)noise_trackbar.Value / 100);
            RenderBoard();
            UpdateInfoGroup();
        }

        /// <summary>
        /// Handles the Scroll event of the noise trackbar.
        /// Updates the noise label to show the current percentage value.
        /// </summary>
        private void NoiseTrackbar_Scroll(object sender, EventArgs e)
        {
            noise_lbl.Text = $"{noise_trackbar.Value}%";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the wrap around checkbox.
        /// If enabled, cells on the edges of the board will consider neighbors
        /// on the opposite edge (like on a torus/donut board).
        /// </summary>
        private void WrapAroundCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            gameBoard.Wrapping = wrapAround_checkbox.Checked;
        }

        /// <summary>
        /// Handles the CheckedChanged event of the space cells checkbox.
        /// Renders the board to reflect the change in cell spacing.
        /// </summary>
        private void ShowNeighborCountCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            RenderBoard();
        }

        /// <summary>
        /// Handles the Scroll event of the speed trackbar.
        /// Displays the current simulation speed in milliseconds on the label.
        /// </summary>
        private void SpeedTrackbar_Scroll(object sender, EventArgs e)
        {
            SimSpeed_lbl.Text = $"Simulation Speed: {speed_trackbar.Value} ms";
        }

        /// <summary>
        /// Handles the ValueChanged event of the speed trackbar.
        /// Sets the timer interval to the trackbar value plus one millisecond
        /// to avoid a zero interval.
        /// </summary>
        private void SpeedTrackbar_ValueChanged(object sender, EventArgs e)
        {
            timer.Interval = speed_trackbar.Value + 1;
        }
        #endregion

        #region Rule
        private void SurvivalMinNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            survivalMax_numericUpDown.Minimum = survivalMin_numericUpDown.Value;
        }

        private void SurvivalMaxNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            survivalMin_numericUpDown.Maximum = survivalMax_numericUpDown.Value;
        }

        private void BirthMinNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            birthMax_numericUpDown.Minimum = birthMin_numericUpDown.Value;
        }

        private void BirthMaxNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            birthMin_numericUpDown.Maximum = birthMax_numericUpDown.Value;
        }

        /// <summary>
        /// Handles the Click event of the apply rule button.
        /// Applies the new rule settings to the game board and updates info group. 
        /// </summary>
        private void ApplyRuleBtn_Click(object sender, EventArgs e)
        {
            Rule rule = new(
                (int)radius_numericUpDown.Value,
                ((int)birthMin_numericUpDown.Value, (int)birthMax_numericUpDown.Value),
                ((int)survivalMin_numericUpDown.Value, (int)survivalMax_numericUpDown.Value)
            );
            gameBoard.SetRule(rule);
            if (!customOffsetsEnabled)
                gameBoard.UseRadiusNeighborOffsets();
            UpdateInfoGroup();
        }
        #endregion

        #region Resize

        /// <summary>
        /// Handles the ValueChanged event of the board width numeric up-down.
        /// Sets the new board width, resizes the buffer accordingly, renders the board, and updates the info group.
        /// </summary>
        private void BoardWidthNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            gameBoard.SetSize(((int)boardWidth_numericUpDown.Value, gameBoard.Size.Height));
            buffer = new Bitmap(board_panel.Width, board_panel.Height);
            DisableNeighborCountCheckboxIfGameboardTooLarge();
            RenderBoard();
            UpdateInfoGroup();

        }

        /// <summary>
        /// Handles the ValueChanged event of the board height numeric up-down.
        /// Sets the new board height, resizes the buffer accordingly, renders the board, and updates the info group.
        /// </summary>
        private void BoardHeightNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            gameBoard.SetSize((gameBoard.Size.Width, (int)boardHeight_numericUpDown.Value));
            buffer = new Bitmap(board_panel.Width, board_panel.Height);
            DisableNeighborCountCheckboxIfGameboardTooLarge();
            RenderBoard();
            UpdateInfoGroup();

        }

        private void DisableNeighborCountCheckboxIfGameboardTooLarge()
        {
            if (Math.Max(gameBoard.Size.Width, gameBoard.Size.Height) > 250)
            {
                showNeighborCount_checkbox.Checked = false;
                showNeighborCount_checkbox.Enabled = false;
            }
            else
            {
                showNeighborCount_checkbox.Enabled = true;
            }
        }

        /// <summary>
        /// Handles the Click event of the AutoWidth button.
        /// 
        /// Calculates a new board width so that cells are square-sized (based on <see cref="CellHeight"/>).
        /// The calculated value is checked to not exceed minimum and maximum values allowed by <see cref="boardWidth_numericUpDown"/>
        /// and applied as its new value.
        /// </summary>
        private void AutoWidthBtn_Click(object sender, EventArgs e)
        {
            float newWidth = (int)(board_panel.Width / CellHeight);
            if (newWidth < (float)boardWidth_numericUpDown.Minimum)
            {
                boardWidth_numericUpDown.Value = (int)boardWidth_numericUpDown.Minimum;
            }
            else if (newWidth > (float)boardWidth_numericUpDown.Maximum)
            {
                boardWidth_numericUpDown.Value = (int)boardWidth_numericUpDown.Maximum;
            }
            else
            {
                boardWidth_numericUpDown.Value = (int)newWidth;
            }
        }

        /// <summary>
        /// Handles the Click event of the AutoHeight button.
        /// 
        /// Calculates a new board height so that cells are square-sized (based on <see cref="CellWidth"/>).
        /// The calculated value is checked to not exceed minimum and maximum values allowed by <see cref="boardHeight_numericUpDown"/>
        /// and applied as its new value.
        /// </summary>
        private void AutoHeightBtn_Click(object sender, EventArgs e)
        {
            float newHeight = (int)(board_panel.Height / CellWidth);
            if (newHeight < (float)boardHeight_numericUpDown.Minimum)
            {
                boardHeight_numericUpDown.Value = (int)boardHeight_numericUpDown.Minimum;
            }
            else if (newHeight > (float)boardHeight_numericUpDown.Maximum)
            {
                boardHeight_numericUpDown.Value = (int)boardHeight_numericUpDown.Maximum;
            }
            else
            {
                boardHeight_numericUpDown.Value = (int)newHeight;
            }
        }


        /// <summary>
        /// Updates the rule group numeric up-down controls to reflect the current game board rules.
        /// Used after loading a game from a save file to sync UI with loaded rules.
        /// </summary>
        private void UpdateRuleGroup()
        {
            // first set min/max to their absolute limits to avoid conflicts
            survivalMax_numericUpDown.Minimum = gameBoard.Rule.Survival.min;
            survivalMin_numericUpDown.Maximum = gameBoard.Rule.Survival.max;
            birthMax_numericUpDown.Minimum = gameBoard.Rule.Birth.min;
            birthMin_numericUpDown.Maximum = gameBoard.Rule.Birth.max;
            // then set the actual values
            radius_numericUpDown.Value = gameBoard.Rule.Radius;
            birthMin_numericUpDown.Value = gameBoard.Rule.Birth.min;
            birthMax_numericUpDown.Value = gameBoard.Rule.Birth.max;
            survivalMin_numericUpDown.Value = gameBoard.Rule.Survival.min;
            survivalMax_numericUpDown.Value = gameBoard.Rule.Survival.max;
        }
        #endregion

        #region Info
        /// <summary>
        /// Updates the information group labels with the current rule, generation, and cell count.
        /// </summary>
        private void UpdateInfoGroup()
        {
            rule_lbl.Text = $"Rule: R{(gameBoard.UsingCustomOffsets ? "x" : gameBoard.Rule.Radius)} B({gameBoard.Rule.Birth.min}, {gameBoard.Rule.Birth.max}) S({gameBoard.Rule.Survival.min}, {gameBoard.Rule.Survival.max})";
            gen_lbl.Text = $"Generation: {gameBoard.Generation}";
            cellCount_lbl.Text = $"Alive/Total: {gameBoard.GetAliveCellCount()}/{gameBoard.Size.Width * gameBoard.Size.Height}";
        }

        #endregion

        #region Save And Load
        /// <summary>
        /// Handles the Click event of the save button.
        /// Opens a save file dialog and saves the current game state to the selected file.
        /// Uses <see cref="FileHandler.SaveGame"/> for file operations.
        /// </summary>
        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (board_saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileHandler.SaveGame(gameBoard, board_saveFileDialog.FileName);
            }
        }

        /// <summary>
        /// Handles the Click event of the load button.
        /// Opens an open file dialog and loads a game state from the selected file.
        /// Uses <see cref="FileHandler.LoadGame"/> for file operations.
        /// </summary>
        private void LoadBtn_Click(object sender, EventArgs e)
        {
            if (board_openFileDialog.ShowDialog() == DialogResult.OK)
            {
                GameBoard? loadedGame = FileHandler.LoadGame(board_openFileDialog.FileName);
                if (loadedGame == null)
                {
                    MessageBox.Show("Failed to load game from file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (loadedGame.UsingCustomOffsets)
                {
                    // Update the cell picker checkboxes to reflect loaded custom offsets
                    foreach (CheckBox checkbox in customOffsetsPicker_groupBox.Controls)
                    {
                        var parts = checkbox.Tag!.ToString()!.Split(',').Select(int.Parse).ToArray();
                        checkbox.Checked = loadedGame.NeighborOffsets.Contains((parts[0], parts[1]));
                    }
                    SetCustomOffsetsMode(true);
                }
                else
                {
                    SetCustomOffsetsMode(false);
                }

                loadedGame.Wrapping = gameBoard.Wrapping;
                gameBoard = loadedGame;
                boardWidth_numericUpDown.Value = gameBoard.Size.Width;
                boardHeight_numericUpDown.Value = gameBoard.Size.Height;
                buffer = new Bitmap(board_panel.Width, board_panel.Height);

                RenderBoard();
                UpdateInfoGroup();
                UpdateRuleGroup();
            }
        }
        #endregion


        private bool customOffsetsEnabled = false;
        private void CustomOffsetsModeBtn_Click(object sender, EventArgs e)
        {
            SetCustomOffsetsMode(!customOffsetsEnabled);
        }

        private void SetCustomOffsetsMode(bool enabled)
        {
            customOffsetsEnabled = enabled;
            customOffsetsMode_btn.Text = enabled ? "Custom offsets: ON" : "Custom offsets: OFF";
            EnableCustomOffsetCheckboxes(enabled);
            radius_numericUpDown.Enabled = !enabled;
            applyCustomOffsets_btn.Enabled = enabled;
            clearPicker_btn.Enabled = enabled;
            if (enabled)
                gameBoard.UseCustomNeighborOffsets(GetOffsetsFromPicker());
            else
                gameBoard.UseRadiusNeighborOffsets();
        }

        private List<(int, int)> GetOffsetsFromPicker()
        {
            List<(int, int)> offsets = [];
            foreach (CheckBox checkbox in customOffsetsPicker_groupBox.Controls)
            {
                if (checkbox.Checked)
                {
                    var parts = checkbox.Tag!.ToString()!.Split(',').Select(int.Parse).ToArray();
                    offsets.Add((parts[0], parts[1]));
                }
            }
            return offsets;
        }

        private void EnableCustomOffsetCheckboxes(bool enable = true)
        {
            foreach (CheckBox checkbox in customOffsetsPicker_groupBox.Controls)
            {
                checkbox.Enabled = enable;
            }
        }

        private async void ApplyCustomOffsetsBtn_Click(object sender, EventArgs e)
        {
            gameBoard.UseCustomNeighborOffsets(GetOffsetsFromPicker());
            var color = customOffsetsPicker_groupBox.BackColor;
            customOffsetsPicker_groupBox.BackColor = Color.LightGreen;
            await Task.Delay(200);
            customOffsetsPicker_groupBox.BackColor = color;
        }

        private void ClearCustomOffsetsPickerBtn_Click(object sender, EventArgs e)
        {
            foreach (CheckBox checkbox in customOffsetsPicker_groupBox.Controls)
            {
                checkbox.Checked = false;
            }
        }
    }
}
