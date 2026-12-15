namespace Plant_Evolution_Simulation
{
    partial class StartScreen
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
            labelTitle = new Label();
            buttonExit = new Button();
            buttonOptions = new Button();
            buttonFiles = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Cursor = Cursors.Hand;
            labelTitle.Location = new Point(17, 17);
            labelTitle.Margin = new Padding(17, 17, 0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(183, 20);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Plant Evolution Simulation";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Click += LabelTitle_Click;
            // 
            // buttonExit
            // 
            buttonExit.Anchor = AnchorStyles.None;
            buttonExit.BackColor = Color.FromArgb(255, 0, 0);
            buttonExit.Cursor = Cursors.Hand;
            buttonExit.FlatAppearance.BorderSize = 4;
            buttonExit.FlatStyle = FlatStyle.Flat;
            buttonExit.Location = new Point(46, 357);
            buttonExit.Margin = new Padding(0, 23, 0, 46);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(200, 50);
            buttonExit.TabIndex = 4;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += ExitButton_Click;
            // 
            // buttonOptions
            // 
            buttonOptions.Anchor = AnchorStyles.None;
            buttonOptions.BackColor = Color.FromArgb(255, 0, 0);
            buttonOptions.Cursor = Cursors.Hand;
            buttonOptions.FlatAppearance.BorderSize = 4;
            buttonOptions.FlatStyle = FlatStyle.Flat;
            buttonOptions.Location = new Point(46, 264);
            buttonOptions.Margin = new Padding(0, 23, 0, 23);
            buttonOptions.Name = "buttonOptions";
            buttonOptions.Size = new Size(200, 50);
            buttonOptions.TabIndex = 3;
            buttonOptions.Text = "Options";
            buttonOptions.UseVisualStyleBackColor = true;
            buttonOptions.Click += OptionButton_Click;
            // 
            // buttonFiles
            // 
            buttonFiles.Anchor = AnchorStyles.None;
            buttonFiles.BackColor = Color.FromArgb(255, 0, 0);
            buttonFiles.Cursor = Cursors.Hand;
            buttonFiles.FlatAppearance.BorderSize = 4;
            buttonFiles.FlatStyle = FlatStyle.Flat;
            buttonFiles.Location = new Point(46, 171);
            buttonFiles.Margin = new Padding(0, 46, 0, 23);
            buttonFiles.Name = "buttonFiles";
            buttonFiles.Size = new Size(200, 50);
            buttonFiles.TabIndex = 2;
            buttonFiles.Text = "Files";
            buttonFiles.UseVisualStyleBackColor = true;
            buttonFiles.Click += SaveButton_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(332, 128);
            panel1.Name = "panel1";
            panel1.Size = new Size(468, 322);
            panel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(21, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(429, 289);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // StartScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(buttonExit);
            Controls.Add(buttonOptions);
            Controls.Add(buttonFiles);
            Controls.Add(labelTitle);
            Name = "StartScreen";
            Size = new Size(800, 450);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelTitle;
        private Button buttonExit;
        private Button buttonOptions;
        private Button buttonFiles;
        private Panel panel1;
        private PictureBox pictureBox1;
    }
}