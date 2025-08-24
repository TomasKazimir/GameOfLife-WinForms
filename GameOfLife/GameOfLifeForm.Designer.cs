using System.Drawing;
using System.Windows.Forms;

namespace GameOfLife
{
    partial class GameOfLifeForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            startstop_btn = new Button();
            step_btn = new Button();
            clear_btn = new Button();
            noise_btn = new Button();
            cellCount_lbl = new Label();
            gen_lbl = new Label();
            board_panel = new Panel();
            timer = new System.Windows.Forms.Timer(components);
            showNeigbourCount_checkbox = new CheckBox();
            speed_trackbar = new TrackBar();
            SimSpeed_lbl = new Label();
            noise_trackbar = new TrackBar();
            noise_lbl = new Label();
            wrapAround_checkbox = new CheckBox();
            controls_groupBox = new GroupBox();
            info_groupBox = new GroupBox();
            rule_lbl = new Label();
            rule_groupBox = new GroupBox();
            applyRule_btn = new Button();
            label5 = new Label();
            label4 = new Label();
            birthMin_numericUpDown = new NumericUpDown();
            survivalMin_numericUpDown = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            birthMax_numericUpDown = new NumericUpDown();
            survivalMax_numericUpDown = new NumericUpDown();
            radius_numericUpDown = new NumericUpDown();
            board_openFileDialog = new OpenFileDialog();
            board_saveFileDialog = new SaveFileDialog();
            save_btn = new Button();
            load_btn = new Button();
            saveLoad_groupBox = new GroupBox();
            boardWidth_numericUpDown = new NumericUpDown();
            boardHeight_numericUpDown = new NumericUpDown();
            resizing_groupBox = new GroupBox();
            spaceCells_checkBox = new CheckBox();
            height_lbl = new Label();
            width_lbl = new Label();
            autoHeight_btn = new Button();
            autoWidth_btn = new Button();
            toolTip1 = new ToolTip(components);
            customRadius_btn = new Button();
            cellPicker_groupBox = new GroupBox();
            checkBox20 = new CheckBox();
            checkBox9 = new CheckBox();
            checkBox21 = new CheckBox();
            checkBox10 = new CheckBox();
            checkBox22 = new CheckBox();
            checkBox1 = new CheckBox();
            checkBox23 = new CheckBox();
            checkBox7 = new CheckBox();
            checkBox24 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox12 = new CheckBox();
            checkBox16 = new CheckBox();
            checkBox17 = new CheckBox();
            checkBox6 = new CheckBox();
            checkBox18 = new CheckBox();
            checkBox15 = new CheckBox();
            checkBox19 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox13 = new CheckBox();
            checkBox8 = new CheckBox();
            checkBox11 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox14 = new CheckBox();
            checkBox5 = new CheckBox();
            ruleExtras_groupBox = new GroupBox();
            applyCellPicker_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)speed_trackbar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)noise_trackbar).BeginInit();
            controls_groupBox.SuspendLayout();
            info_groupBox.SuspendLayout();
            rule_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)birthMin_numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)survivalMin_numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)birthMax_numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)survivalMax_numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radius_numericUpDown).BeginInit();
            saveLoad_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)boardWidth_numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)boardHeight_numericUpDown).BeginInit();
            resizing_groupBox.SuspendLayout();
            cellPicker_groupBox.SuspendLayout();
            ruleExtras_groupBox.SuspendLayout();
            SuspendLayout();
            // 
            // startstop_btn
            // 
            startstop_btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            startstop_btn.BackColor = Color.LightGreen;
            startstop_btn.Font = new Font("Consolas", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            startstop_btn.Location = new Point(6, 22);
            startstop_btn.Name = "startstop_btn";
            startstop_btn.Size = new Size(221, 52);
            startstop_btn.TabIndex = 1;
            startstop_btn.Text = "Start simulation";
            startstop_btn.UseVisualStyleBackColor = false;
            startstop_btn.Click += StartStopBtn_Click;
            // 
            // step_btn
            // 
            step_btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            step_btn.Font = new Font("Consolas", 9F);
            step_btn.Location = new Point(6, 80);
            step_btn.Name = "step_btn";
            step_btn.Size = new Size(221, 23);
            step_btn.TabIndex = 3;
            step_btn.Text = "Advance one step";
            step_btn.UseVisualStyleBackColor = true;
            step_btn.Click += StepBtn_Click;
            // 
            // clear_btn
            // 
            clear_btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            clear_btn.Font = new Font("Consolas", 9F);
            clear_btn.Location = new Point(6, 109);
            clear_btn.Name = "clear_btn";
            clear_btn.Size = new Size(221, 23);
            clear_btn.TabIndex = 4;
            clear_btn.Text = "Clear game board";
            clear_btn.UseVisualStyleBackColor = true;
            clear_btn.Click += ClearBtn_Click;
            // 
            // noise_btn
            // 
            noise_btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            noise_btn.Font = new Font("Consolas", 9F);
            noise_btn.Location = new Point(6, 138);
            noise_btn.Name = "noise_btn";
            noise_btn.Size = new Size(186, 23);
            noise_btn.TabIndex = 5;
            noise_btn.Text = "Insert noise";
            noise_btn.UseVisualStyleBackColor = true;
            noise_btn.Click += NoiseBtn_Click;
            // 
            // cellCount_lbl
            // 
            cellCount_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cellCount_lbl.AutoSize = true;
            cellCount_lbl.Font = new Font("Consolas", 9F);
            cellCount_lbl.Location = new Point(6, 33);
            cellCount_lbl.Name = "cellCount_lbl";
            cellCount_lbl.Size = new Size(91, 14);
            cellCount_lbl.TabIndex = 6;
            cellCount_lbl.Text = "Alive/Total:";
            // 
            // gen_lbl
            // 
            gen_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            gen_lbl.AutoSize = true;
            gen_lbl.Font = new Font("Consolas", 9F);
            gen_lbl.Location = new Point(6, 47);
            gen_lbl.Name = "gen_lbl";
            gen_lbl.Size = new Size(98, 14);
            gen_lbl.TabIndex = 8;
            gen_lbl.Text = "Generation: 0";
            // 
            // board_panel
            // 
            board_panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            board_panel.BackColor = Color.White;
            board_panel.Location = new Point(12, 12);
            board_panel.Name = "board_panel";
            board_panel.Size = new Size(900, 900);
            board_panel.TabIndex = 9;
            board_panel.SizeChanged += BoardPanel_SizeChanged;
            board_panel.Paint += BoardPanel_Paint;
            board_panel.MouseDown += BoardPanel_MouseDown;
            board_panel.MouseMove += BoardPanel_MouseMove;
            // 
            // timer
            // 
            timer.Tick += SimulationTimer_Tick;
            // 
            // showNeigbourCount_checkbox
            // 
            showNeigbourCount_checkbox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            showNeigbourCount_checkbox.AutoSize = true;
            showNeigbourCount_checkbox.Font = new Font("Consolas", 9F);
            showNeigbourCount_checkbox.Location = new Point(6, 233);
            showNeigbourCount_checkbox.Name = "showNeigbourCount_checkbox";
            showNeigbourCount_checkbox.Size = new Size(166, 18);
            showNeigbourCount_checkbox.TabIndex = 10;
            showNeigbourCount_checkbox.Text = "Show neighbour count";
            toolTip1.SetToolTip(showNeigbourCount_checkbox, "Impacts performance, especially with big board sizes\r\nLimited to 250x250 boards or smaller");
            showNeigbourCount_checkbox.UseVisualStyleBackColor = true;
            showNeigbourCount_checkbox.CheckedChanged += ShowNeigbourCountCheckbox_CheckedChanged;
            // 
            // speed_trackbar
            // 
            speed_trackbar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            speed_trackbar.LargeChange = 100;
            speed_trackbar.Location = new Point(6, 275);
            speed_trackbar.Maximum = 1000;
            speed_trackbar.Name = "speed_trackbar";
            speed_trackbar.Size = new Size(221, 45);
            speed_trackbar.SmallChange = 50;
            speed_trackbar.TabIndex = 11;
            speed_trackbar.TickStyle = TickStyle.Both;
            speed_trackbar.Value = 100;
            speed_trackbar.Scroll += SpeedTrackbar_Scroll;
            speed_trackbar.ValueChanged += SpeedTrackbar_ValueChanged;
            // 
            // SimSpeed_lbl
            // 
            SimSpeed_lbl.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SimSpeed_lbl.AutoSize = true;
            SimSpeed_lbl.Font = new Font("Consolas", 9F);
            SimSpeed_lbl.Location = new Point(33, 258);
            SimSpeed_lbl.Name = "SimSpeed_lbl";
            SimSpeed_lbl.Size = new Size(175, 14);
            SimSpeed_lbl.TabIndex = 12;
            SimSpeed_lbl.Text = "Simulation Speed: 100 ms";
            // 
            // noise_trackbar
            // 
            noise_trackbar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            noise_trackbar.Location = new Point(6, 167);
            noise_trackbar.Maximum = 100;
            noise_trackbar.Name = "noise_trackbar";
            noise_trackbar.Size = new Size(221, 45);
            noise_trackbar.TabIndex = 13;
            noise_trackbar.TickStyle = TickStyle.Both;
            noise_trackbar.Value = 50;
            noise_trackbar.Scroll += NoiseTrackbar_Scroll;
            // 
            // noise_lbl
            // 
            noise_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            noise_lbl.AutoSize = true;
            noise_lbl.Font = new Font("Consolas", 9F);
            noise_lbl.Location = new Point(198, 142);
            noise_lbl.Name = "noise_lbl";
            noise_lbl.Size = new Size(28, 14);
            noise_lbl.TabIndex = 14;
            noise_lbl.Text = "50%";
            // 
            // wrapAround_checkbox
            // 
            wrapAround_checkbox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            wrapAround_checkbox.AutoSize = true;
            wrapAround_checkbox.Font = new Font("Consolas", 9F);
            wrapAround_checkbox.Location = new Point(6, 209);
            wrapAround_checkbox.Name = "wrapAround_checkbox";
            wrapAround_checkbox.Size = new Size(152, 18);
            wrapAround_checkbox.TabIndex = 15;
            wrapAround_checkbox.Text = "Board wraps around";
            wrapAround_checkbox.UseVisualStyleBackColor = true;
            wrapAround_checkbox.CheckedChanged += WrapAroundCheckbox_CheckedChanged;
            // 
            // controls_groupBox
            // 
            controls_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            controls_groupBox.BackColor = SystemColors.ControlLight;
            controls_groupBox.Controls.Add(startstop_btn);
            controls_groupBox.Controls.Add(wrapAround_checkbox);
            controls_groupBox.Controls.Add(SimSpeed_lbl);
            controls_groupBox.Controls.Add(step_btn);
            controls_groupBox.Controls.Add(speed_trackbar);
            controls_groupBox.Controls.Add(noise_trackbar);
            controls_groupBox.Controls.Add(showNeigbourCount_checkbox);
            controls_groupBox.Controls.Add(noise_lbl);
            controls_groupBox.Controls.Add(clear_btn);
            controls_groupBox.Controls.Add(noise_btn);
            controls_groupBox.FlatStyle = FlatStyle.Flat;
            controls_groupBox.Font = new Font("Consolas", 9F);
            controls_groupBox.Location = new Point(921, 12);
            controls_groupBox.Name = "controls_groupBox";
            controls_groupBox.Size = new Size(233, 326);
            controls_groupBox.TabIndex = 16;
            controls_groupBox.TabStop = false;
            controls_groupBox.Text = "Controls";
            // 
            // info_groupBox
            // 
            info_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            info_groupBox.BackColor = SystemColors.ControlLight;
            info_groupBox.Controls.Add(rule_lbl);
            info_groupBox.Controls.Add(gen_lbl);
            info_groupBox.Controls.Add(cellCount_lbl);
            info_groupBox.Font = new Font("Consolas", 9F);
            info_groupBox.Location = new Point(921, 779);
            info_groupBox.Name = "info_groupBox";
            info_groupBox.Size = new Size(233, 68);
            info_groupBox.TabIndex = 17;
            info_groupBox.TabStop = false;
            info_groupBox.Text = "Info";
            // 
            // rule_lbl
            // 
            rule_lbl.AutoSize = true;
            rule_lbl.Font = new Font("Consolas", 9F);
            rule_lbl.Location = new Point(6, 19);
            rule_lbl.Name = "rule_lbl";
            rule_lbl.Size = new Size(42, 14);
            rule_lbl.TabIndex = 9;
            rule_lbl.Text = "Rule:";
            // 
            // rule_groupBox
            // 
            rule_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rule_groupBox.BackColor = SystemColors.ControlLight;
            rule_groupBox.Controls.Add(applyRule_btn);
            rule_groupBox.Controls.Add(label5);
            rule_groupBox.Controls.Add(label4);
            rule_groupBox.Controls.Add(birthMin_numericUpDown);
            rule_groupBox.Controls.Add(survivalMin_numericUpDown);
            rule_groupBox.Controls.Add(label3);
            rule_groupBox.Controls.Add(label2);
            rule_groupBox.Controls.Add(label1);
            rule_groupBox.Controls.Add(birthMax_numericUpDown);
            rule_groupBox.Controls.Add(survivalMax_numericUpDown);
            rule_groupBox.Controls.Add(radius_numericUpDown);
            rule_groupBox.Font = new Font("Consolas", 9F);
            rule_groupBox.Location = new Point(921, 344);
            rule_groupBox.Name = "rule_groupBox";
            rule_groupBox.Size = new Size(233, 121);
            rule_groupBox.TabIndex = 18;
            rule_groupBox.TabStop = false;
            rule_groupBox.Text = "Rule";
            // 
            // applyRule_btn
            // 
            applyRule_btn.Font = new Font("Consolas", 9F);
            applyRule_btn.Location = new Point(167, 22);
            applyRule_btn.Name = "applyRule_btn";
            applyRule_btn.Size = new Size(60, 23);
            applyRule_btn.TabIndex = 10;
            applyRule_btn.Text = "Apply";
            applyRule_btn.UseVisualStyleBackColor = true;
            applyRule_btn.Click += ApplyRuleBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 9F);
            label5.Location = new Point(180, 47);
            label5.Name = "label5";
            label5.Size = new Size(28, 14);
            label5.TabIndex = 9;
            label5.Text = "Max";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 9F);
            label4.Location = new Point(117, 47);
            label4.Name = "label4";
            label4.Size = new Size(28, 14);
            label4.TabIndex = 8;
            label4.Text = "Min";
            // 
            // birthMin_numericUpDown
            // 
            birthMin_numericUpDown.Location = new Point(104, 91);
            birthMin_numericUpDown.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            birthMin_numericUpDown.Name = "birthMin_numericUpDown";
            birthMin_numericUpDown.Size = new Size(57, 22);
            birthMin_numericUpDown.TabIndex = 7;
            birthMin_numericUpDown.TextAlign = HorizontalAlignment.Right;
            birthMin_numericUpDown.Value = new decimal(new int[] { 3, 0, 0, 0 });
            birthMin_numericUpDown.ValueChanged += BirthMinNumericUpDown_ValueChanged;
            // 
            // survivalMin_numericUpDown
            // 
            survivalMin_numericUpDown.Location = new Point(104, 62);
            survivalMin_numericUpDown.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            survivalMin_numericUpDown.Name = "survivalMin_numericUpDown";
            survivalMin_numericUpDown.Size = new Size(57, 22);
            survivalMin_numericUpDown.TabIndex = 6;
            survivalMin_numericUpDown.TextAlign = HorizontalAlignment.Right;
            survivalMin_numericUpDown.Value = new decimal(new int[] { 2, 0, 0, 0 });
            survivalMin_numericUpDown.ValueChanged += SurvivalMinNumericUpDown_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 9F);
            label3.Location = new Point(6, 93);
            label3.Name = "label3";
            label3.Size = new Size(42, 14);
            label3.TabIndex = 5;
            label3.Text = "Birth";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 9F);
            label2.Location = new Point(6, 64);
            label2.Name = "label2";
            label2.Size = new Size(63, 14);
            label2.TabIndex = 4;
            label2.Text = "Survival";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 9F);
            label1.Location = new Point(6, 24);
            label1.Name = "label1";
            label1.Size = new Size(49, 14);
            label1.TabIndex = 3;
            label1.Text = "Radius";
            // 
            // birthMax_numericUpDown
            // 
            birthMax_numericUpDown.Location = new Point(167, 91);
            birthMax_numericUpDown.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            birthMax_numericUpDown.Name = "birthMax_numericUpDown";
            birthMax_numericUpDown.Size = new Size(60, 22);
            birthMax_numericUpDown.TabIndex = 2;
            birthMax_numericUpDown.TextAlign = HorizontalAlignment.Right;
            birthMax_numericUpDown.Value = new decimal(new int[] { 3, 0, 0, 0 });
            birthMax_numericUpDown.ValueChanged += BirthMaxNumericUpDown_ValueChanged;
            // 
            // survivalMax_numericUpDown
            // 
            survivalMax_numericUpDown.Location = new Point(167, 62);
            survivalMax_numericUpDown.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            survivalMax_numericUpDown.Name = "survivalMax_numericUpDown";
            survivalMax_numericUpDown.Size = new Size(60, 22);
            survivalMax_numericUpDown.TabIndex = 1;
            survivalMax_numericUpDown.TextAlign = HorizontalAlignment.Right;
            survivalMax_numericUpDown.Value = new decimal(new int[] { 3, 0, 0, 0 });
            survivalMax_numericUpDown.ValueChanged += SurvivalMaxNumericUpDown_ValueChanged;
            // 
            // radius_numericUpDown
            // 
            radius_numericUpDown.Location = new Point(104, 22);
            radius_numericUpDown.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            radius_numericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            radius_numericUpDown.Name = "radius_numericUpDown";
            radius_numericUpDown.Size = new Size(57, 22);
            radius_numericUpDown.TabIndex = 0;
            radius_numericUpDown.TextAlign = HorizontalAlignment.Right;
            radius_numericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // board_openFileDialog
            // 
            board_openFileDialog.FileName = "openFileDialog";
            board_openFileDialog.Filter = "Game of Life Files (*.golf)|*.golf";
            // 
            // board_saveFileDialog
            // 
            board_saveFileDialog.DefaultExt = "gol";
            board_saveFileDialog.FileName = "MyBoard";
            board_saveFileDialog.Filter = "Game of Life Files (*.golf)|*.golf";
            // 
            // save_btn
            // 
            save_btn.Font = new Font("Consolas", 9F);
            save_btn.Location = new Point(6, 22);
            save_btn.Name = "save_btn";
            save_btn.Size = new Size(106, 23);
            save_btn.TabIndex = 19;
            save_btn.Text = "Save board";
            save_btn.UseVisualStyleBackColor = true;
            save_btn.Click += SaveBtn_Click;
            // 
            // load_btn
            // 
            load_btn.Font = new Font("Consolas", 9F);
            load_btn.Location = new Point(118, 22);
            load_btn.Name = "load_btn";
            load_btn.Size = new Size(109, 23);
            load_btn.TabIndex = 20;
            load_btn.Text = "Load board";
            load_btn.UseVisualStyleBackColor = true;
            load_btn.Click += LoadBtn_Click;
            // 
            // saveLoad_groupBox
            // 
            saveLoad_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            saveLoad_groupBox.BackColor = SystemColors.ControlLight;
            saveLoad_groupBox.Controls.Add(save_btn);
            saveLoad_groupBox.Controls.Add(load_btn);
            saveLoad_groupBox.Font = new Font("Consolas", 9F);
            saveLoad_groupBox.Location = new Point(921, 853);
            saveLoad_groupBox.Name = "saveLoad_groupBox";
            saveLoad_groupBox.Size = new Size(233, 58);
            saveLoad_groupBox.TabIndex = 21;
            saveLoad_groupBox.TabStop = false;
            saveLoad_groupBox.Text = "Save and Load";
            // 
            // boardWidth_numericUpDown
            // 
            boardWidth_numericUpDown.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            boardWidth_numericUpDown.Location = new Point(104, 16);
            boardWidth_numericUpDown.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            boardWidth_numericUpDown.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            boardWidth_numericUpDown.Name = "boardWidth_numericUpDown";
            boardWidth_numericUpDown.Size = new Size(123, 22);
            boardWidth_numericUpDown.TabIndex = 22;
            boardWidth_numericUpDown.TextAlign = HorizontalAlignment.Right;
            boardWidth_numericUpDown.Value = new decimal(new int[] { 100, 0, 0, 0 });
            boardWidth_numericUpDown.ValueChanged += BoardWidthNumericUpDown_ValueChanged;
            // 
            // boardHeight_numericUpDown
            // 
            boardHeight_numericUpDown.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            boardHeight_numericUpDown.Location = new Point(104, 74);
            boardHeight_numericUpDown.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            boardHeight_numericUpDown.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            boardHeight_numericUpDown.Name = "boardHeight_numericUpDown";
            boardHeight_numericUpDown.Size = new Size(123, 22);
            boardHeight_numericUpDown.TabIndex = 23;
            boardHeight_numericUpDown.TextAlign = HorizontalAlignment.Right;
            boardHeight_numericUpDown.Value = new decimal(new int[] { 100, 0, 0, 0 });
            boardHeight_numericUpDown.ValueChanged += BoardHeightNumericUpDown_ValueChanged;
            // 
            // resizing_groupBox
            // 
            resizing_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            resizing_groupBox.BackColor = SystemColors.ControlLight;
            resizing_groupBox.Controls.Add(spaceCells_checkBox);
            resizing_groupBox.Controls.Add(height_lbl);
            resizing_groupBox.Controls.Add(width_lbl);
            resizing_groupBox.Controls.Add(autoHeight_btn);
            resizing_groupBox.Controls.Add(autoWidth_btn);
            resizing_groupBox.Controls.Add(boardWidth_numericUpDown);
            resizing_groupBox.Controls.Add(boardHeight_numericUpDown);
            resizing_groupBox.Font = new Font("Consolas", 9F);
            resizing_groupBox.Location = new Point(921, 616);
            resizing_groupBox.Name = "resizing_groupBox";
            resizing_groupBox.Size = new Size(233, 157);
            resizing_groupBox.TabIndex = 24;
            resizing_groupBox.TabStop = false;
            resizing_groupBox.Text = "Resize";
            // 
            // spaceCells_checkBox
            // 
            spaceCells_checkBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            spaceCells_checkBox.AutoSize = true;
            spaceCells_checkBox.Font = new Font("Consolas", 9F);
            spaceCells_checkBox.Location = new Point(6, 133);
            spaceCells_checkBox.Name = "spaceCells_checkBox";
            spaceCells_checkBox.Size = new Size(229, 18);
            spaceCells_checkBox.TabIndex = 16;
            spaceCells_checkBox.Text = "Show whitespace between cells";
            spaceCells_checkBox.UseVisualStyleBackColor = true;
            // 
            // height_lbl
            // 
            height_lbl.AutoSize = true;
            height_lbl.Font = new Font("Consolas", 9F);
            height_lbl.Location = new Point(6, 76);
            height_lbl.Name = "height_lbl";
            height_lbl.Size = new Size(91, 14);
            height_lbl.TabIndex = 27;
            height_lbl.Text = "Board height";
            // 
            // width_lbl
            // 
            width_lbl.AutoSize = true;
            width_lbl.Font = new Font("Consolas", 9F);
            width_lbl.Location = new Point(6, 18);
            width_lbl.Name = "width_lbl";
            width_lbl.Size = new Size(84, 14);
            width_lbl.TabIndex = 26;
            width_lbl.Text = "Board width";
            // 
            // autoHeight_btn
            // 
            autoHeight_btn.Font = new Font("Consolas", 9F);
            autoHeight_btn.Location = new Point(6, 103);
            autoHeight_btn.Name = "autoHeight_btn";
            autoHeight_btn.Size = new Size(221, 23);
            autoHeight_btn.TabIndex = 25;
            autoHeight_btn.Text = "Auto-adjust cell height";
            autoHeight_btn.UseVisualStyleBackColor = true;
            autoHeight_btn.Click += AutoHeightBtn_Click;
            // 
            // autoWidth_btn
            // 
            autoWidth_btn.Font = new Font("Consolas", 9F);
            autoWidth_btn.Location = new Point(6, 45);
            autoWidth_btn.Name = "autoWidth_btn";
            autoWidth_btn.Size = new Size(221, 23);
            autoWidth_btn.TabIndex = 24;
            autoWidth_btn.Text = "Auto-adjust cell width";
            autoWidth_btn.UseVisualStyleBackColor = true;
            autoWidth_btn.Click += AutoWidthBtn_Click;
            // 
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 100;
            toolTip1.AutoPopDelay = 10000;
            toolTip1.InitialDelay = 100;
            toolTip1.ReshowDelay = 20;
            toolTip1.ToolTipIcon = ToolTipIcon.Warning;
            toolTip1.UseFading = false;
            // 
            // customRadius_btn
            // 
            customRadius_btn.Location = new Point(6, 22);
            customRadius_btn.Name = "customRadius_btn";
            customRadius_btn.Size = new Size(91, 45);
            customRadius_btn.TabIndex = 52;
            customRadius_btn.Text = "Custom Radius: OFF";
            toolTip1.SetToolTip(customRadius_btn, "Select which cells should be considered neighbours");
            customRadius_btn.UseVisualStyleBackColor = true;
            customRadius_btn.Click += customRadius_btn_Click;
            // 
            // cellPicker_groupBox
            // 
            cellPicker_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cellPicker_groupBox.Controls.Add(checkBox20);
            cellPicker_groupBox.Controls.Add(checkBox9);
            cellPicker_groupBox.Controls.Add(checkBox21);
            cellPicker_groupBox.Controls.Add(checkBox10);
            cellPicker_groupBox.Controls.Add(checkBox22);
            cellPicker_groupBox.Controls.Add(checkBox1);
            cellPicker_groupBox.Controls.Add(checkBox23);
            cellPicker_groupBox.Controls.Add(checkBox7);
            cellPicker_groupBox.Controls.Add(checkBox24);
            cellPicker_groupBox.Controls.Add(checkBox2);
            cellPicker_groupBox.Controls.Add(checkBox12);
            cellPicker_groupBox.Controls.Add(checkBox16);
            cellPicker_groupBox.Controls.Add(checkBox17);
            cellPicker_groupBox.Controls.Add(checkBox6);
            cellPicker_groupBox.Controls.Add(checkBox18);
            cellPicker_groupBox.Controls.Add(checkBox15);
            cellPicker_groupBox.Controls.Add(checkBox19);
            cellPicker_groupBox.Controls.Add(checkBox3);
            cellPicker_groupBox.Controls.Add(checkBox13);
            cellPicker_groupBox.Controls.Add(checkBox8);
            cellPicker_groupBox.Controls.Add(checkBox11);
            cellPicker_groupBox.Controls.Add(checkBox4);
            cellPicker_groupBox.Controls.Add(checkBox14);
            cellPicker_groupBox.Controls.Add(checkBox5);
            cellPicker_groupBox.Location = new Point(104, 11);
            cellPicker_groupBox.Name = "cellPicker_groupBox";
            cellPicker_groupBox.Size = new Size(124, 124);
            cellPicker_groupBox.TabIndex = 35;
            cellPicker_groupBox.TabStop = false;
            cellPicker_groupBox.Text = "Neighbourhood";
            // 
            // checkBox20
            // 
            checkBox20.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox20.AutoSize = true;
            checkBox20.Enabled = false;
            checkBox20.Location = new Point(97, 102);
            checkBox20.Name = "checkBox20";
            checkBox20.Size = new Size(15, 14);
            checkBox20.TabIndex = 51;
            checkBox20.Tag = "2,2";
            checkBox20.UseVisualStyleBackColor = true;
            checkBox20.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox9
            // 
            checkBox9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox9.AutoSize = true;
            checkBox9.Enabled = false;
            checkBox9.Location = new Point(34, 22);
            checkBox9.Name = "checkBox9";
            checkBox9.Size = new Size(15, 14);
            checkBox9.TabIndex = 35;
            checkBox9.Tag = "-1,-2";
            checkBox9.UseVisualStyleBackColor = true;
            checkBox9.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox21
            // 
            checkBox21.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox21.AutoSize = true;
            checkBox21.Enabled = false;
            checkBox21.Location = new Point(76, 102);
            checkBox21.Name = "checkBox21";
            checkBox21.Size = new Size(15, 14);
            checkBox21.TabIndex = 49;
            checkBox21.Tag = "1,2";
            checkBox21.UseVisualStyleBackColor = true;
            checkBox21.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox10
            // 
            checkBox10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox10.AutoSize = true;
            checkBox10.Enabled = false;
            checkBox10.Location = new Point(55, 22);
            checkBox10.Name = "checkBox10";
            checkBox10.Size = new Size(15, 14);
            checkBox10.TabIndex = 36;
            checkBox10.Tag = "0,-2";
            checkBox10.UseVisualStyleBackColor = true;
            checkBox10.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox22
            // 
            checkBox22.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox22.AutoSize = true;
            checkBox22.Enabled = false;
            checkBox22.Location = new Point(13, 102);
            checkBox22.Name = "checkBox22";
            checkBox22.Size = new Size(15, 14);
            checkBox22.TabIndex = 50;
            checkBox22.Tag = "-2,2";
            checkBox22.UseVisualStyleBackColor = true;
            checkBox22.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox1.AutoSize = true;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Enabled = false;
            checkBox1.Location = new Point(34, 42);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 27;
            checkBox1.Tag = "-1,-1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox23
            // 
            checkBox23.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox23.AutoSize = true;
            checkBox23.Enabled = false;
            checkBox23.Location = new Point(34, 102);
            checkBox23.Name = "checkBox23";
            checkBox23.Size = new Size(15, 14);
            checkBox23.TabIndex = 47;
            checkBox23.Tag = "-1,2";
            checkBox23.UseVisualStyleBackColor = true;
            checkBox23.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox7
            // 
            checkBox7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox7.AutoSize = true;
            checkBox7.Checked = true;
            checkBox7.CheckState = CheckState.Checked;
            checkBox7.Enabled = false;
            checkBox7.Location = new Point(55, 82);
            checkBox7.Name = "checkBox7";
            checkBox7.Size = new Size(15, 14);
            checkBox7.TabIndex = 33;
            checkBox7.Tag = "0,1";
            checkBox7.UseVisualStyleBackColor = true;
            checkBox7.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox24
            // 
            checkBox24.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox24.AutoSize = true;
            checkBox24.Enabled = false;
            checkBox24.Location = new Point(55, 102);
            checkBox24.Name = "checkBox24";
            checkBox24.Size = new Size(15, 14);
            checkBox24.TabIndex = 48;
            checkBox24.Tag = "0,2";
            checkBox24.UseVisualStyleBackColor = true;
            checkBox24.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox2
            // 
            checkBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox2.AutoSize = true;
            checkBox2.Checked = true;
            checkBox2.CheckState = CheckState.Checked;
            checkBox2.Enabled = false;
            checkBox2.Location = new Point(55, 42);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(15, 14);
            checkBox2.TabIndex = 28;
            checkBox2.Tag = "0,-1";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox12
            // 
            checkBox12.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox12.AutoSize = true;
            checkBox12.Enabled = false;
            checkBox12.Location = new Point(97, 22);
            checkBox12.Name = "checkBox12";
            checkBox12.Size = new Size(15, 14);
            checkBox12.TabIndex = 46;
            checkBox12.Tag = "2,-2";
            checkBox12.UseVisualStyleBackColor = true;
            checkBox12.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox16
            // 
            checkBox16.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox16.AutoSize = true;
            checkBox16.Enabled = false;
            checkBox16.Location = new Point(13, 62);
            checkBox16.Name = "checkBox16";
            checkBox16.Size = new Size(15, 14);
            checkBox16.TabIndex = 40;
            checkBox16.Tag = "-2,0";
            checkBox16.UseVisualStyleBackColor = true;
            checkBox16.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox17
            // 
            checkBox17.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox17.AutoSize = true;
            checkBox17.Enabled = false;
            checkBox17.Location = new Point(97, 62);
            checkBox17.Name = "checkBox17";
            checkBox17.Size = new Size(15, 14);
            checkBox17.TabIndex = 44;
            checkBox17.Tag = "2,0";
            checkBox17.UseVisualStyleBackColor = true;
            checkBox17.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox6
            // 
            checkBox6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox6.AutoSize = true;
            checkBox6.Checked = true;
            checkBox6.CheckState = CheckState.Checked;
            checkBox6.Enabled = false;
            checkBox6.Location = new Point(34, 82);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(15, 14);
            checkBox6.TabIndex = 32;
            checkBox6.Tag = "-1,1";
            checkBox6.UseVisualStyleBackColor = true;
            checkBox6.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox18
            // 
            checkBox18.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox18.AutoSize = true;
            checkBox18.Enabled = false;
            checkBox18.Location = new Point(97, 82);
            checkBox18.Name = "checkBox18";
            checkBox18.Size = new Size(15, 14);
            checkBox18.TabIndex = 45;
            checkBox18.Tag = "2,1";
            checkBox18.UseVisualStyleBackColor = true;
            checkBox18.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox15
            // 
            checkBox15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox15.AutoSize = true;
            checkBox15.Enabled = false;
            checkBox15.Location = new Point(13, 82);
            checkBox15.Name = "checkBox15";
            checkBox15.Size = new Size(15, 14);
            checkBox15.TabIndex = 41;
            checkBox15.Tag = "-2,1";
            checkBox15.UseVisualStyleBackColor = true;
            checkBox15.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox19
            // 
            checkBox19.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox19.AutoSize = true;
            checkBox19.Enabled = false;
            checkBox19.Location = new Point(97, 42);
            checkBox19.Name = "checkBox19";
            checkBox19.Size = new Size(15, 14);
            checkBox19.TabIndex = 43;
            checkBox19.Tag = "2,-1";
            checkBox19.UseVisualStyleBackColor = true;
            checkBox19.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox3
            // 
            checkBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox3.AutoSize = true;
            checkBox3.Checked = true;
            checkBox3.CheckState = CheckState.Checked;
            checkBox3.Enabled = false;
            checkBox3.Location = new Point(76, 42);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(15, 14);
            checkBox3.TabIndex = 29;
            checkBox3.Tag = "1,-1";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox13
            // 
            checkBox13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox13.AutoSize = true;
            checkBox13.Enabled = false;
            checkBox13.Location = new Point(13, 22);
            checkBox13.Name = "checkBox13";
            checkBox13.Size = new Size(15, 14);
            checkBox13.TabIndex = 42;
            checkBox13.Tag = "-2,-2";
            checkBox13.UseVisualStyleBackColor = true;
            checkBox13.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox8
            // 
            checkBox8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox8.AutoSize = true;
            checkBox8.Checked = true;
            checkBox8.CheckState = CheckState.Checked;
            checkBox8.Enabled = false;
            checkBox8.Location = new Point(76, 82);
            checkBox8.Name = "checkBox8";
            checkBox8.Size = new Size(15, 14);
            checkBox8.TabIndex = 34;
            checkBox8.Tag = "1,1";
            checkBox8.UseVisualStyleBackColor = true;
            checkBox8.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox11
            // 
            checkBox11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox11.AutoSize = true;
            checkBox11.Enabled = false;
            checkBox11.Location = new Point(76, 22);
            checkBox11.Name = "checkBox11";
            checkBox11.Size = new Size(15, 14);
            checkBox11.TabIndex = 37;
            checkBox11.Tag = "1,-2";
            checkBox11.UseVisualStyleBackColor = true;
            checkBox11.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox4
            // 
            checkBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox4.AutoSize = true;
            checkBox4.Checked = true;
            checkBox4.CheckState = CheckState.Checked;
            checkBox4.Enabled = false;
            checkBox4.Location = new Point(34, 62);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(15, 14);
            checkBox4.TabIndex = 30;
            checkBox4.Tag = "-1,0";
            checkBox4.UseVisualStyleBackColor = true;
            checkBox4.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox14
            // 
            checkBox14.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox14.AutoSize = true;
            checkBox14.Enabled = false;
            checkBox14.Location = new Point(13, 42);
            checkBox14.Name = "checkBox14";
            checkBox14.Size = new Size(15, 14);
            checkBox14.TabIndex = 39;
            checkBox14.Tag = "-2,-1";
            checkBox14.UseVisualStyleBackColor = true;
            checkBox14.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // checkBox5
            // 
            checkBox5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox5.AutoSize = true;
            checkBox5.Checked = true;
            checkBox5.CheckState = CheckState.Checked;
            checkBox5.Enabled = false;
            checkBox5.Location = new Point(76, 62);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(15, 14);
            checkBox5.TabIndex = 31;
            checkBox5.Tag = "1,0";
            checkBox5.UseVisualStyleBackColor = true;
            checkBox5.CheckedChanged += CustomRuleCheckboxes_CheckedChanged;
            // 
            // ruleExtras_groupBox
            // 
            ruleExtras_groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ruleExtras_groupBox.BackColor = SystemColors.ControlLight;
            ruleExtras_groupBox.Controls.Add(applyCellPicker_btn);
            ruleExtras_groupBox.Controls.Add(cellPicker_groupBox);
            ruleExtras_groupBox.Controls.Add(customRadius_btn);
            ruleExtras_groupBox.Location = new Point(921, 471);
            ruleExtras_groupBox.Name = "ruleExtras_groupBox";
            ruleExtras_groupBox.Size = new Size(233, 140);
            ruleExtras_groupBox.TabIndex = 36;
            ruleExtras_groupBox.TabStop = false;
            ruleExtras_groupBox.Text = "Experimental";
            // 
            // applyCellPicker_btn
            // 
            applyCellPicker_btn.Enabled = false;
            applyCellPicker_btn.Location = new Point(6, 108);
            applyCellPicker_btn.Name = "applyCellPicker_btn";
            applyCellPicker_btn.Size = new Size(91, 23);
            applyCellPicker_btn.TabIndex = 53;
            applyCellPicker_btn.Text = "Apply";
            applyCellPicker_btn.UseVisualStyleBackColor = true;
            // 
            // GameOfLifeForm
            // 
            ClientSize = new Size(1166, 923);
            Controls.Add(ruleExtras_groupBox);
            Controls.Add(resizing_groupBox);
            Controls.Add(saveLoad_groupBox);
            Controls.Add(rule_groupBox);
            Controls.Add(info_groupBox);
            Controls.Add(controls_groupBox);
            Controls.Add(board_panel);
            Name = "GameOfLifeForm";
            ShowIcon = false;
            Text = "Game Of Life Simulator";
            ((System.ComponentModel.ISupportInitialize)speed_trackbar).EndInit();
            ((System.ComponentModel.ISupportInitialize)noise_trackbar).EndInit();
            controls_groupBox.ResumeLayout(false);
            controls_groupBox.PerformLayout();
            info_groupBox.ResumeLayout(false);
            info_groupBox.PerformLayout();
            rule_groupBox.ResumeLayout(false);
            rule_groupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)birthMin_numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)survivalMin_numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)birthMax_numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)survivalMax_numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)radius_numericUpDown).EndInit();
            saveLoad_groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)boardWidth_numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)boardHeight_numericUpDown).EndInit();
            resizing_groupBox.ResumeLayout(false);
            resizing_groupBox.PerformLayout();
            cellPicker_groupBox.ResumeLayout(false);
            cellPicker_groupBox.PerformLayout();
            ruleExtras_groupBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button startstop_btn;
        private Button step_btn;
        private Button clear_btn;
        private Button noise_btn;
        private Label cellCount_lbl;
        private Label gen_lbl;
        private Panel board_panel;
        private System.Windows.Forms.Timer timer;
        private CheckBox showNeigbourCount_checkbox;
        private TrackBar speed_trackbar;
        private Label SimSpeed_lbl;
        private TrackBar noise_trackbar;
        private Label noise_lbl;
        private CheckBox wrapAround_checkbox;
        private GroupBox controls_groupBox;
        private GroupBox info_groupBox;
        private GroupBox rule_groupBox;
        private Label label1;
        private NumericUpDown birthMax_numericUpDown;
        private NumericUpDown survivalMax_numericUpDown;
        private NumericUpDown radius_numericUpDown;
        private NumericUpDown birthMin_numericUpDown;
        private NumericUpDown survivalMin_numericUpDown;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label4;
        private Button applyRule_btn;
        private OpenFileDialog board_openFileDialog;
        private SaveFileDialog board_saveFileDialog;
        private Button save_btn;
        private Button load_btn;
        private GroupBox saveLoad_groupBox;
        private Label rule_lbl;
        private NumericUpDown boardWidth_numericUpDown;
        private NumericUpDown boardHeight_numericUpDown;
        private GroupBox resizing_groupBox;
        private Label height_lbl;
        private Label width_lbl;
        private Button autoHeight_btn;
        private Button autoWidth_btn;
        private CheckBox spaceCells_checkBox;
        private ToolTip toolTip1;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private CheckBox checkBox5;
        private CheckBox checkBox6;
        private CheckBox checkBox7;
        private CheckBox checkBox8;
        private GroupBox cellPicker_groupBox;
        private CheckBox checkBox20;
        private CheckBox checkBox21;
        private CheckBox checkBox22;
        private CheckBox checkBox23;
        private CheckBox checkBox24;
        private CheckBox checkBox12;
        private CheckBox checkBox17;
        private CheckBox checkBox18;
        private CheckBox checkBox19;
        private CheckBox checkBox13;
        private CheckBox checkBox11;
        private CheckBox checkBox14;
        private CheckBox checkBox15;
        private CheckBox checkBox16;
        private CheckBox checkBox10;
        private CheckBox checkBox9;
        private Button customRadius_btn;
        private GroupBox ruleExtras_groupBox;
        private Button applyCellPicker_btn;
    }
}
