using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GameOfLife
{
    public partial class GameOfLifeForm : Form
    {
        GameBoard gameBoard;
        Bitmap buffer;
        float CellWidth => (float)board_panel.Width / gameBoard.Size.Width;
        float CellHeight => (float)board_panel.Height / gameBoard.Size.Height;

        public GameOfLifeForm()
        {
            InitializeComponent();
            EnableDoubleBuffer();

            gameBoard = new GameBoard((100, 100));
            buffer = new Bitmap(board_panel.Width, board_panel.Height);
        }

        private void EnableDoubleBuffer()
        {
            typeof(Panel)
                .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic
                                               | System.Reflection.BindingFlags.Instance)!
                .SetValue(board_panel, true, null);
        }

        private void RenderBoard()
        {
            using (Graphics g = Graphics.FromImage(buffer))
            {
                int space = spaceCells_checkBox.Checked ? 1 : 0;
                g.Clear(Color.White);
                for (int y = 0; y < gameBoard.Size.Height; y++)
                {
                    for (int x = 0; x < gameBoard.Size.Width; x++)
                    {
                        if (gameBoard.Board[x, y])
                            g.FillRectangle(Brushes.Black, x * CellWidth + space, y * CellHeight + space, CellWidth - space, CellHeight - space);
                        if (showNeigbourCount_checkbox.Checked)
                        {
                            int neighbors = gameBoard.CountNeighbors(x, y, gameBoard.Rule.Radius);
                            if (neighbors == 0 && !gameBoard.Board[x, y]) continue;

                            Brush brush = gameBoard.WillCellSurviveOrBeBorn(x, y) ? Brushes.Green : Brushes.Red;

                            string text = neighbors.ToString();
                            using (Font font = new Font("Consolas", Math.Min(CellWidth, CellHeight)))
                            {
                                SizeF size = g.MeasureString(text, font);
                                g.DrawString(text, font, brush,
                                    x * CellWidth + space + (CellWidth - size.Width) / 2,
                                    y * CellHeight + space + (CellHeight - size.Height) / 2);
                            }
                        }
                    }
                }
            }
            board_panel.Invalidate();
        }

        private void UpdateInfoGroup()
        {
            rule_lbl.Text = $"Rule: R{gameBoard.Rule.Radius} B({gameBoard.Rule.Birth.min}, {gameBoard.Rule.Birth.max}) S({gameBoard.Rule.Survival.min}, {gameBoard.Rule.Survival.max})";
            gen_lbl.Text = $"Generation: {gameBoard.Generation}";
            cellCount_lbl.Text = $"Alive/Total: {gameBoard.Board.Cast<bool>().Count(c => c)}/{gameBoard.Size.Width * gameBoard.Size.Height}";
        }

        private void board_panel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(buffer, 0, 0);
        }

        private void startstop_btn_Click(object sender, EventArgs e)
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
        private void step_btn_Click(object sender, EventArgs e)
        {
            if (timer.Enabled) return; // Prevent stepping while timer is running
            gameBoard.NextGeneration();
            RenderBoard();
            UpdateInfoGroup();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            gameBoard.NextGeneration();
            RenderBoard();
            UpdateInfoGroup();
        }

        private void board_panel_MouseMove(object sender, MouseEventArgs e)
        {
            MouseOverPanel(sender, e);
        }

        private void board_panel_MouseDown(object sender, MouseEventArgs e)
        {
            MouseOverPanel(sender, e);
        }

        private void MouseOverPanel(object sender, MouseEventArgs e)
        {
            int x = (int)(e.X / CellWidth);
            int y = (int)(e.Y / CellHeight);
            if (x < 0 || x >= gameBoard.Size.Width || y < 0 || y >= gameBoard.Size.Height)
                return; // Out of bounds
            bool oldCellState = gameBoard.Board[x, y];
            if (e.Button == MouseButtons.Left)
                gameBoard.SetCell(x, y, true);
            else if (e.Button == MouseButtons.Right)
                gameBoard.SetCell(x, y, false);
            if (!timer.Enabled || oldCellState != gameBoard.Board[x, y])
            {
                RenderBoard();
                UpdateInfoGroup();
            }
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            gameBoard.Clear();
            RenderBoard();
            UpdateInfoGroup();
        }

        private void showNeigbourCount_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            RenderBoard();
        }

        private void speed_trackbar_Scroll(object sender, EventArgs e)
        {
            SimSpeed_lbl.Text = $"Simulation Speed: {speed_trackbar.Value} ms";
        }

        private void speed_trackbar_ValueChanged(object sender, EventArgs e)
        {
            timer.Interval = speed_trackbar.Value + 1;
        }

        private void noise_btn_Click(object sender, EventArgs e)
        {
            gameBoard.Randomize((float)noise_trackbar.Value / 100);
            RenderBoard();
            UpdateInfoGroup();
        }

        private void noise_trackbar_Scroll(object sender, EventArgs e)
        {
            noise_lbl.Text = $"{noise_trackbar.Value}%";
        }

        private void wrapAround_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            gameBoard.Wrapping = wrapAround_checkbox.Checked;
        }

        #region Rule Settings
        private void survivalMin_numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            survivalMax_numericUpDown.Minimum = survivalMin_numericUpDown.Value;
        }

        private void survivalMax_numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            survivalMin_numericUpDown.Maximum = survivalMax_numericUpDown.Value;
        }

        private void birthMin_numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            birthMax_numericUpDown.Minimum = birthMin_numericUpDown.Value;
        }

        private void birthMax_numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            birthMin_numericUpDown.Maximum = birthMax_numericUpDown.Value;
        }

        private void applyRule_btn_Click(object sender, EventArgs e)
        {
            gameBoard.SetRule(
                (int)radius_numericUpDown.Value,
                ((int)birthMin_numericUpDown.Value, (int)birthMax_numericUpDown.Value),
                ((int)survivalMin_numericUpDown.Value, (int)survivalMax_numericUpDown.Value)
            );
            RenderBoard();
            UpdateInfoGroup();
        }

        #endregion

        private void save_btn_Click(object sender, EventArgs e)
        {
            if (board_saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileHandler.SaveGame(gameBoard, board_saveFileDialog.FileName);
            }
        }

        private void load_btn_Click(object sender, EventArgs e)
        {
            if (board_openFileDialog.ShowDialog() == DialogResult.OK)
            {
                GameBoard? loadedGame = FileHandler.LoadGame(board_openFileDialog.FileName);
                if (loadedGame != null)
                {
                    loadedGame.Wrapping = gameBoard.Wrapping;
                    gameBoard = loadedGame;
                    boardWidth_numericUpDown.Value = gameBoard.Size.Width;
                    boardHeight_numericUpDown.Value = gameBoard.Size.Height;
                    buffer = new Bitmap(board_panel.Width, board_panel.Height);
                    RenderBoard();
                    UpdateInfoGroup();
                    UpdateRuleGroup();
                }
                else
                {
                    MessageBox.Show("Failed to load game from file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateRuleGroup()
        {
            survivalMax_numericUpDown.Minimum = gameBoard.Rule.Survival.min;
            survivalMin_numericUpDown.Maximum = gameBoard.Rule.Survival.max;
            birthMax_numericUpDown.Minimum = gameBoard.Rule.Birth.min;
            birthMin_numericUpDown.Maximum = gameBoard.Rule.Birth.max;

            radius_numericUpDown.Value = gameBoard.Rule.Radius;
            birthMin_numericUpDown.Value = gameBoard.Rule.Birth.min;
            birthMax_numericUpDown.Value = gameBoard.Rule.Birth.max;
            survivalMin_numericUpDown.Value = gameBoard.Rule.Survival.min;
            survivalMax_numericUpDown.Value = gameBoard.Rule.Survival.max;
        }

        private void boardWidth_numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            gameBoard.SetSize(((int)boardWidth_numericUpDown.Value, gameBoard.Size.Height));
            buffer = new Bitmap(board_panel.Width, board_panel.Height);
            RenderBoard();
            UpdateInfoGroup();
        }
        private void boardHeight_numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            gameBoard.SetSize((gameBoard.Size.Width, (int)boardHeight_numericUpDown.Value));
            buffer = new Bitmap(board_panel.Width, board_panel.Height);
            RenderBoard();
            UpdateInfoGroup();
        }

        private void board_panel_SizeChanged(object sender, EventArgs e)
        {
            if (board_panel.Width > 0 && board_panel.Height > 0)
            {
                buffer = new Bitmap(board_panel.Width, board_panel.Height);
                RenderBoard();
            }
        }

        private void autoWidth_btn_Click(object sender, EventArgs e)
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

        private void autoHeight_btn_Click(object sender, EventArgs e)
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
    }
}