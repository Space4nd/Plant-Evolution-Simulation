namespace Plant_Evolution_Simulation
{
    partial class OptionsScreen
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonTheme = new Button();
            buttonBack = new Button();
            buttonApply = new Button();
            buttonRevert = new Button();
            comboBoxBiomeColours = new ComboBox();
            textBoxRed = new TextBox();
            buttonRevertAll = new Button();
            textBoxGreen = new TextBox();
            textBoxBlue = new TextBox();
            labelRed = new Label();
            labelGreen = new Label();
            labelBlue = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonTheme
            // 
            buttonTheme.Cursor = Cursors.Hand;
            buttonTheme.FlatAppearance.BorderSize = 4;
            buttonTheme.Location = new Point(227, 3);
            buttonTheme.Name = "buttonTheme";
            buttonTheme.Size = new Size(150, 40);
            buttonTheme.TabIndex = 1;
            buttonTheme.Text = "Light Mode";
            buttonTheme.UseVisualStyleBackColor = true;
            buttonTheme.Click += ThemeButton_Click;
            // 
            // buttonBack
            // 
            buttonBack.Cursor = Cursors.Hand;
            buttonBack.FlatAppearance.BorderSize = 4;
            buttonBack.Location = new Point(3, 3);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(150, 40);
            buttonBack.TabIndex = 8;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += BackButton_Click;
            // 
            // buttonApply
            // 
            buttonApply.Cursor = Cursors.Hand;
            buttonApply.FlatAppearance.BorderSize = 4;
            buttonApply.Location = new Point(533, 380);
            buttonApply.Name = "buttonApply";
            buttonApply.Size = new Size(150, 40);
            buttonApply.TabIndex = 8;
            buttonApply.Text = "Apply";
            buttonApply.UseVisualStyleBackColor = true;
            buttonApply.Click += ButtonApply_Click;
            // 
            // buttonRevert
            // 
            buttonRevert.Cursor = Cursors.Hand;
            buttonRevert.FlatAppearance.BorderSize = 4;
            buttonRevert.Location = new Point(647, 3);
            buttonRevert.Name = "buttonRevert";
            buttonRevert.Size = new Size(150, 40);
            buttonRevert.TabIndex = 3;
            buttonRevert.Text = "Revert";
            buttonRevert.UseVisualStyleBackColor = true;
            buttonRevert.Click += ButtonRevert_Click;
            // 
            // comboBoxBiomeColours
            // 
            comboBoxBiomeColours.Cursor = Cursors.Hand;
            comboBoxBiomeColours.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBiomeColours.FlatStyle = FlatStyle.Flat;
            comboBoxBiomeColours.FormattingEnabled = true;
            comboBoxBiomeColours.Location = new Point(533, 100);
            comboBoxBiomeColours.MaxDropDownItems = 10;
            comboBoxBiomeColours.Name = "comboBoxBiomeColours";
            comboBoxBiomeColours.Size = new Size(150, 28);
            comboBoxBiomeColours.TabIndex = 4;
            comboBoxBiomeColours.SelectedIndexChanged += comboBoxBiomeColours_SelectedIndexChanged;
            // 
            // textBoxRed
            // 
            textBoxRed.BorderStyle = BorderStyle.None;
            textBoxRed.Cursor = Cursors.IBeam;
            textBoxRed.Location = new Point(579, 148);
            textBoxRed.Name = "textBoxRed";
            textBoxRed.Size = new Size(125, 20);
            textBoxRed.TabIndex = 5;
            textBoxRed.TextChanged += TextBox_TextChanged;
            // 
            // buttonRevertAll
            // 
            buttonRevertAll.Cursor = Cursors.Hand;
            buttonRevertAll.FlatAppearance.BorderSize = 4;
            buttonRevertAll.Location = new Point(423, 3);
            buttonRevertAll.Name = "buttonRevertAll";
            buttonRevertAll.Size = new Size(150, 40);
            buttonRevertAll.TabIndex = 2;
            buttonRevertAll.Text = "Revert All";
            buttonRevertAll.UseVisualStyleBackColor = true;
            buttonRevertAll.Click += ButtonRevertAll_Click;
            // 
            // textBoxGreen
            // 
            textBoxGreen.BorderStyle = BorderStyle.None;
            textBoxGreen.Cursor = Cursors.IBeam;
            textBoxGreen.Location = new Point(579, 188);
            textBoxGreen.Name = "textBoxGreen";
            textBoxGreen.Size = new Size(125, 20);
            textBoxGreen.TabIndex = 6;
            textBoxGreen.TextChanged += TextBox_TextChanged;
            // 
            // textBoxBlue
            // 
            textBoxBlue.BorderStyle = BorderStyle.None;
            textBoxBlue.Cursor = Cursors.IBeam;
            textBoxBlue.Location = new Point(579, 228);
            textBoxBlue.Name = "textBoxBlue";
            textBoxBlue.Size = new Size(125, 20);
            textBoxBlue.TabIndex = 7;
            textBoxBlue.TextChanged += TextBox_TextChanged;
            // 
            // labelRed
            // 
            labelRed.AutoSize = true;
            labelRed.Location = new Point(524, 148);
            labelRed.Name = "labelRed";
            labelRed.RightToLeft = RightToLeft.No;
            labelRed.Size = new Size(35, 20);
            labelRed.TabIndex = 73;
            labelRed.Text = "Red";
            labelRed.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelGreen
            // 
            labelGreen.AutoSize = true;
            labelGreen.Location = new Point(511, 188);
            labelGreen.Name = "labelGreen";
            labelGreen.Size = new Size(48, 20);
            labelGreen.TabIndex = 74;
            labelGreen.Text = "Green";
            labelGreen.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelBlue
            // 
            labelBlue.AutoSize = true;
            labelBlue.Location = new Point(521, 228);
            labelBlue.Name = "labelBlue";
            labelBlue.RightToLeft = RightToLeft.No;
            labelBlue.Size = new Size(38, 20);
            labelBlue.TabIndex = 75;
            labelBlue.Text = "Blue";
            labelBlue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 73);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(374, 374);
            pictureBox1.TabIndex = 76;
            pictureBox1.TabStop = false;
            // 
            // OptionsScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pictureBox1);
            Controls.Add(labelBlue);
            Controls.Add(labelGreen);
            Controls.Add(labelRed);
            Controls.Add(textBoxBlue);
            Controls.Add(textBoxGreen);
            Controls.Add(buttonRevertAll);
            Controls.Add(textBoxRed);
            Controls.Add(comboBoxBiomeColours);
            Controls.Add(buttonRevert);
            Controls.Add(buttonApply);
            Controls.Add(buttonBack);
            Controls.Add(buttonTheme);
            Name = "OptionsScreen";
            Size = new Size(800, 450);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }
        #endregion

        private Button buttonTheme;
        private Button buttonBack;
        private Button buttonApply;
        private Button buttonRevert;
        private ComboBox comboBoxBiomeColours;
        private TextBox textBoxRed;
        private Button buttonRevertAll;
        private TextBox textBoxGreen;
        private TextBox textBoxBlue;
        private Label labelRed;
        private Label labelGreen;
        private Label labelBlue;
        private PictureBox pictureBox1;
    }
}