namespace Plant_Evolution_Simulation
{
    partial class SimulationScreen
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
            buttonBack = new Button();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            buttonImageCreate = new Button();
            buttonImageLoad = new Button();
            buttonImageDelete = new Button();
            buttonGraphLoad = new Button();
            buttonGraphDelete = new Button();
            comboBox4 = new ComboBox();
            trackBar1 = new TrackBar();
            trackBar2 = new TrackBar();
            trackBar3 = new TrackBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBox5 = new ComboBox();
            buttonGraphCreate = new Button();
            buttonDeleteSave = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            buttonSave = new Button();
            textBoxStep = new TextBox();
            buttonStep = new Button();
            buttonRePlant = new Button();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar3).BeginInit();
            SuspendLayout();
            // 
            // buttonBack
            // 
            buttonBack.FlatAppearance.BorderSize = 4;
            buttonBack.Location = new Point(3, 3);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(150, 40);
            buttonBack.TabIndex = 9;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += ButtonBack_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "(Select Image)", "Altitude", "Biome", "Cloud and Rain", "Plant Count", "Sunlight", "Temperature" });
            comboBox1.Location = new Point(3, 49);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 10;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(3, 150);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 11;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "(Select Graph)" });
            comboBox3.Location = new Point(3, 311);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(151, 28);
            comboBox3.TabIndex = 12;
            // 
            // buttonImageCreate
            // 
            buttonImageCreate.Location = new Point(3, 83);
            buttonImageCreate.Name = "buttonImageCreate";
            buttonImageCreate.Size = new Size(150, 48);
            buttonImageCreate.TabIndex = 14;
            buttonImageCreate.Text = "Create Image";
            buttonImageCreate.UseVisualStyleBackColor = true;
            buttonImageCreate.Click += ButtonImageCreate_Click;
            // 
            // buttonImageLoad
            // 
            buttonImageLoad.Location = new Point(3, 184);
            buttonImageLoad.Name = "buttonImageLoad";
            buttonImageLoad.Size = new Size(150, 48);
            buttonImageLoad.TabIndex = 15;
            buttonImageLoad.Text = "Load Image";
            buttonImageLoad.UseVisualStyleBackColor = true;
            buttonImageLoad.Click += ButtonImageLoad_Click;
            // 
            // buttonImageDelete
            // 
            buttonImageDelete.Location = new Point(3, 238);
            buttonImageDelete.Name = "buttonImageDelete";
            buttonImageDelete.Size = new Size(150, 48);
            buttonImageDelete.TabIndex = 16;
            buttonImageDelete.Text = "Delete Image";
            buttonImageDelete.UseVisualStyleBackColor = true;
            buttonImageDelete.Click += ButtonImageDelete_Click;
            // 
            // buttonGraphLoad
            // 
            buttonGraphLoad.Location = new Point(4, 345);
            buttonGraphLoad.Name = "buttonGraphLoad";
            buttonGraphLoad.Size = new Size(150, 48);
            buttonGraphLoad.TabIndex = 18;
            buttonGraphLoad.Text = "Load Graph";
            buttonGraphLoad.UseVisualStyleBackColor = true;
            buttonGraphLoad.Click += ButtonGraphLoad_Click;
            // 
            // buttonGraphDelete
            // 
            buttonGraphDelete.Location = new Point(4, 399);
            buttonGraphDelete.Name = "buttonGraphDelete";
            buttonGraphDelete.Size = new Size(150, 48);
            buttonGraphDelete.TabIndex = 17;
            buttonGraphDelete.Text = "Delete Graph";
            buttonGraphDelete.UseVisualStyleBackColor = true;
            buttonGraphDelete.Click += ButtonGraphDelete_Click;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Items.AddRange(new object[] { "(Select Metric)" });
            comboBox4.Location = new Point(213, 3);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(151, 28);
            comboBox4.TabIndex = 19;
            comboBox4.SelectedValueChanged += VerifyGraphSettings;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(497, 3);
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(300, 56);
            trackBar1.TabIndex = 20;
            trackBar1.TickFrequency = 5;
            trackBar1.Value = 1;
            trackBar1.ValueChanged += TrackbarChanged;
            // 
            // trackBar2
            // 
            trackBar2.Location = new Point(497, 49);
            trackBar2.Maximum = 90;
            trackBar2.Minimum = -90;
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(300, 56);
            trackBar2.TabIndex = 21;
            trackBar2.TickFrequency = 5;
            trackBar2.ValueChanged += TrackbarChanged;
            // 
            // trackBar3
            // 
            trackBar3.Location = new Point(497, 95);
            trackBar3.Maximum = 180;
            trackBar3.Minimum = -180;
            trackBar3.Name = "trackBar3";
            trackBar3.Size = new Size(300, 56);
            trackBar3.TabIndex = 22;
            trackBar3.TickFrequency = 10;
            trackBar3.ValueChanged += TrackbarChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(441, 8);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 23;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(441, 54);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 24;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(441, 100);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 25;
            label3.Text = "label3";
            // 
            // comboBox5
            // 
            comboBox5.FormattingEnabled = true;
            comboBox5.Items.AddRange(new object[] { "(Select Axis)" });
            comboBox5.Location = new Point(213, 37);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(151, 28);
            comboBox5.TabIndex = 26;
            comboBox5.SelectedIndexChanged += ComboBoxAxis_Changed;
            // 
            // buttonGraphCreate
            // 
            buttonGraphCreate.Location = new Point(213, 71);
            buttonGraphCreate.Name = "buttonGraphCreate";
            buttonGraphCreate.Size = new Size(150, 60);
            buttonGraphCreate.TabIndex = 27;
            buttonGraphCreate.Text = "Create Graph";
            buttonGraphCreate.UseVisualStyleBackColor = true;
            buttonGraphCreate.Click += ButtonGraphCreate_Click;
            // 
            // buttonDeleteSave
            // 
            buttonDeleteSave.Location = new Point(677, 407);
            buttonDeleteSave.Name = "buttonDeleteSave";
            buttonDeleteSave.Size = new Size(120, 40);
            buttonDeleteSave.TabIndex = 28;
            buttonDeleteSave.Text = "Delete File";
            buttonDeleteSave.UseVisualStyleBackColor = true;
            buttonDeleteSave.Click += ButtonDeleteSave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(369, 8);
            label4.Name = "label4";
            label4.Size = new Size(39, 20);
            label4.TabIndex = 31;
            label4.Text = "Step";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(369, 54);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 30;
            label5.Text = "Lat Filter";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(369, 100);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 29;
            label6.Text = "Lon Filter";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(551, 407);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 40);
            buttonSave.TabIndex = 32;
            buttonSave.Text = "Save File";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // textBoxStep
            // 
            textBoxStep.Location = new Point(416, 224);
            textBoxStep.Name = "textBoxStep";
            textBoxStep.Size = new Size(125, 27);
            textBoxStep.TabIndex = 33;
            textBoxStep.TextChanged += TextBoxStep_TextChanged;
            // 
            // buttonStep
            // 
            buttonStep.Location = new Point(416, 257);
            buttonStep.Name = "buttonStep";
            buttonStep.Size = new Size(125, 42);
            buttonStep.TabIndex = 34;
            buttonStep.Text = "Step Days";
            buttonStep.UseVisualStyleBackColor = true;
            buttonStep.Click += ButtonStep_Click;
            // 
            // button1
            // 
            buttonRePlant.Location = new Point(298, 407);
            buttonRePlant.Name = "buttonRePlant";
            buttonRePlant.Size = new Size(120, 40);
            buttonRePlant.TabIndex = 35;
            buttonRePlant.Text = "Re-Plant";
            buttonRePlant.UseVisualStyleBackColor = true;
            buttonRePlant.Click += ButtonRePlant_Click;
            // 
            // SimulationScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonRePlant);
            Controls.Add(buttonStep);
            Controls.Add(textBoxStep);
            Controls.Add(buttonSave);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(buttonDeleteSave);
            Controls.Add(buttonGraphCreate);
            Controls.Add(comboBox5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(trackBar3);
            Controls.Add(trackBar2);
            Controls.Add(trackBar1);
            Controls.Add(comboBox4);
            Controls.Add(buttonGraphLoad);
            Controls.Add(buttonGraphDelete);
            Controls.Add(buttonImageDelete);
            Controls.Add(buttonImageLoad);
            Controls.Add(buttonImageCreate);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(buttonBack);
            Name = "SimulationScreen";
            Size = new Size(800, 450);
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonBack;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private Button buttonImageCreate;
        private Button buttonImageLoad;
        private Button buttonImageDelete;
        private Button buttonGraphLoad;
        private Button buttonGraphDelete;
        private ComboBox comboBox4;
        private TrackBar trackBar1;
        private TrackBar trackBar2;
        private TrackBar trackBar3;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox5;
        private Button buttonGraphCreate;
        private Button buttonDeleteSave;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button buttonSave;
        private TextBox textBoxStep;
        private Button buttonStep;
        private Button buttonRePlant;
    }
}