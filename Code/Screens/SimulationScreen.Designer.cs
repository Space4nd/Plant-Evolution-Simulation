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
            labelStepValue = new Label();
            labelLatValue = new Label();
            labelLonValue = new Label();
            comboBox5 = new ComboBox();
            buttonGraphCreate = new Button();
            buttonDeleteSave = new Button();
            labelStep = new Label();
            labelLat = new Label();
            labelLon = new Label();
            buttonSave = new Button();
            textBoxStep = new TextBox();
            buttonStep = new Button();
            buttonRePlant = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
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
            // labelStepValue
            // 
            labelStepValue.AutoSize = true;
            labelStepValue.Location = new Point(441, 8);
            labelStepValue.Name = "labelStepValue";
            labelStepValue.Size = new Size(50, 20);
            labelStepValue.TabIndex = 23;
            labelStepValue.Text = "label1";
            // 
            // labelLatValue
            // 
            labelLatValue.AutoSize = true;
            labelLatValue.Location = new Point(441, 54);
            labelLatValue.Name = "labelLatValue";
            labelLatValue.Size = new Size(50, 20);
            labelLatValue.TabIndex = 24;
            labelLatValue.Text = "label2";
            // 
            // labelLonValue
            // 
            labelLonValue.AutoSize = true;
            labelLonValue.Location = new Point(441, 100);
            labelLonValue.Name = "labelLonValue";
            labelLonValue.Size = new Size(50, 20);
            labelLonValue.TabIndex = 25;
            labelLonValue.Text = "label3";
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
            // labelStep
            // 
            labelStep.AutoSize = true;
            labelStep.Location = new Point(369, 8);
            labelStep.Name = "labelStep";
            labelStep.Size = new Size(39, 20);
            labelStep.TabIndex = 31;
            labelStep.Text = "Step";
            // 
            // labelLat
            // 
            labelLat.AutoSize = true;
            labelLat.Location = new Point(369, 54);
            labelLat.Name = "labelLat";
            labelLat.Size = new Size(66, 20);
            labelLat.TabIndex = 30;
            labelLat.Text = "Lat Filter";
            // 
            // labelLon
            // 
            labelLon.AutoSize = true;
            labelLon.Location = new Point(369, 100);
            labelLon.Name = "labelLon";
            labelLon.Size = new Size(70, 20);
            labelLon.TabIndex = 29;
            labelLon.Text = "Lon Filter";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(677, 361);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 40);
            buttonSave.TabIndex = 32;
            buttonSave.Text = "Save File";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // textBoxStep
            // 
            textBoxStep.Location = new Point(672, 150);
            textBoxStep.Name = "textBoxStep";
            textBoxStep.Size = new Size(125, 27);
            textBoxStep.TabIndex = 33;
            textBoxStep.TextChanged += TextBoxStep_TextChanged;
            // 
            // buttonStep
            // 
            buttonStep.Location = new Point(672, 183);
            buttonStep.Name = "buttonStep";
            buttonStep.Size = new Size(125, 42);
            buttonStep.TabIndex = 34;
            buttonStep.Text = "Step Days";
            buttonStep.UseVisualStyleBackColor = true;
            buttonStep.Click += ButtonStep_Click;
            // 
            // buttonRePlant
            // 
            buttonRePlant.Location = new Point(672, 275);
            buttonRePlant.Name = "buttonRePlant";
            buttonRePlant.Size = new Size(120, 40);
            buttonRePlant.TabIndex = 35;
            buttonRePlant.Text = "Re-Plant";
            buttonRePlant.UseVisualStyleBackColor = true;
            buttonRePlant.Click += ButtonRePlant_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(194, 145);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 36;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(194, 175);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 37;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(194, 205);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 38;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(194, 235);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 39;
            label4.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(194, 265);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 40;
            label5.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(194, 295);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 41;
            label6.Text = "label6";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(194, 325);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 42;
            label7.Text = "label7";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(194, 355);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 43;
            label8.Text = "label8";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(194, 385);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 44;
            label9.Text = "label9";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(194, 415);
            label10.Name = "label10";
            label10.Size = new Size(58, 20);
            label10.TabIndex = 45;
            label10.Text = "label10";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(381, 415);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 55;
            label11.Text = "label11";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(381, 385);
            label12.Name = "label12";
            label12.Size = new Size(58, 20);
            label12.TabIndex = 54;
            label12.Text = "label12";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(381, 355);
            label13.Name = "label13";
            label13.Size = new Size(58, 20);
            label13.TabIndex = 53;
            label13.Text = "label13";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(381, 325);
            label14.Name = "label14";
            label14.Size = new Size(58, 20);
            label14.TabIndex = 52;
            label14.Text = "label14";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(381, 295);
            label15.Name = "label15";
            label15.Size = new Size(58, 20);
            label15.TabIndex = 51;
            label15.Text = "label15";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(381, 265);
            label16.Name = "label16";
            label16.Size = new Size(58, 20);
            label16.TabIndex = 50;
            label16.Text = "label16";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(381, 235);
            label17.Name = "label17";
            label17.Size = new Size(58, 20);
            label17.TabIndex = 49;
            label17.Text = "label17";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(381, 205);
            label18.Name = "label18";
            label18.Size = new Size(58, 20);
            label18.TabIndex = 48;
            label18.Text = "label18";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(381, 175);
            label19.Name = "label19";
            label19.Size = new Size(58, 20);
            label19.TabIndex = 47;
            label19.Text = "label19";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(381, 145);
            label20.Name = "label20";
            label20.Size = new Size(58, 20);
            label20.TabIndex = 46;
            label20.Text = "label20";
            // 
            // SimulationScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(label16);
            Controls.Add(label17);
            Controls.Add(label18);
            Controls.Add(label19);
            Controls.Add(label20);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonRePlant);
            Controls.Add(buttonStep);
            Controls.Add(textBoxStep);
            Controls.Add(buttonSave);
            Controls.Add(labelStep);
            Controls.Add(labelLat);
            Controls.Add(labelLon);
            Controls.Add(buttonDeleteSave);
            Controls.Add(buttonGraphCreate);
            Controls.Add(comboBox5);
            Controls.Add(labelLonValue);
            Controls.Add(labelLatValue);
            Controls.Add(labelStepValue);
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
        private Label labelStepValue;
        private Label labelLatValue;
        private Label labelLonValue;
        private ComboBox comboBox5;
        private Button buttonGraphCreate;
        private Button buttonDeleteSave;
        private Label labelStep;
        private Label labelLat;
        private Label labelLon;
        private Button buttonSave;
        private TextBox textBoxStep;
        private Button buttonStep;
        private Button buttonRePlant;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label20;
    }
}