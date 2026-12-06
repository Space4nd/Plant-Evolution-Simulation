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
            comboBox1.Items.AddRange(new object[] { "(Select Image)", "Altitude", "Temperature", "Cloud and Rain", "Biome" });
            comboBox1.Location = new Point(3, 49);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 10;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "(Select Image)" });
            comboBox2.Location = new Point(3, 167);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 11;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "(Select Graph)" });
            comboBox3.Location = new Point(4, 327);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(151, 28);
            comboBox3.TabIndex = 12;
            // 
            // button1
            // 
            buttonImageCreate.Location = new Point(3, 83);
            buttonImageCreate.Name = "buttonImageCreate";
            buttonImageCreate.Size = new Size(150, 40);
            buttonImageCreate.TabIndex = 14;
            buttonImageCreate.Text = "Create";
            buttonImageCreate.UseVisualStyleBackColor = true;
            buttonImageCreate.Click += ButtonImageCreate_Click;
            // 
            // button2
            // 
            buttonImageLoad.Location = new Point(3, 201);
            buttonImageLoad.Name = "buttonImageLoad";
            buttonImageLoad.Size = new Size(150, 40);
            buttonImageLoad.TabIndex = 15;
            buttonImageLoad.Text = "Load";
            buttonImageLoad.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            buttonImageDelete.Location = new Point(3, 247);
            buttonImageDelete.Name = "buttonImageDelete";
            buttonImageDelete.Size = new Size(150, 40);
            buttonImageDelete.TabIndex = 16;
            buttonImageDelete.Text = "Delete";
            buttonImageDelete.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            buttonGraphLoad.Location = new Point(5, 361);
            buttonGraphLoad.Name = "buttonGraphLoad";
            buttonGraphLoad.Size = new Size(150, 40);
            buttonGraphLoad.TabIndex = 18;
            buttonGraphLoad.Text = "Load";
            buttonGraphLoad.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            buttonGraphDelete.Location = new Point(5, 407);
            buttonGraphDelete.Name = "buttonGraphDelete";
            buttonGraphDelete.Size = new Size(150, 40);
            buttonGraphDelete.TabIndex = 17;
            buttonGraphDelete.Text = "buttonGraphDelete";
            buttonGraphDelete.UseVisualStyleBackColor = true;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(284, 3);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(151, 28);
            comboBox4.TabIndex = 19;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(497, 3);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(300, 56);
            trackBar1.TabIndex = 20;
            // 
            // trackBar2
            // 
            trackBar2.Location = new Point(497, 49);
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(300, 56);
            trackBar2.TabIndex = 21;
            // 
            // trackBar3
            // 
            trackBar3.Location = new Point(497, 95);
            trackBar3.Name = "trackBar3";
            trackBar3.Size = new Size(300, 56);
            trackBar3.TabIndex = 22;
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
            comboBox5.Location = new Point(284, 37);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(151, 28);
            comboBox5.TabIndex = 26;
            // 
            // button6
            // 
            buttonGraphCreate.Location = new Point(284, 71);
            buttonGraphCreate.Name = "buttonGraphCreate";
            buttonGraphCreate.Size = new Size(150, 49);
            buttonGraphCreate.TabIndex = 27;
            buttonGraphCreate.Text = "Create";
            buttonGraphCreate.UseVisualStyleBackColor = true;
            // 
            // SimulationScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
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
    }
}