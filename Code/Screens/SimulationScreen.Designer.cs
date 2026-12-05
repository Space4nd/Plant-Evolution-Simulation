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
            buttonImage0 = new Button();
            buttonImage1 = new Button();
            buttonImage2 = new Button();
            buttonImage3 = new Button();
            buttonBack = new Button();
            buttonImage4 = new Button();
            SuspendLayout();
            // 
            // buttonImage0
            // 
            buttonImage0.FlatAppearance.BorderSize = 4;
            buttonImage0.Location = new Point(115, 105);
            buttonImage0.Name = "buttonImage0";
            buttonImage0.Size = new Size(150, 40);
            buttonImage0.TabIndex = 4;
            buttonImage0.Text = "Basic";
            buttonImage0.UseVisualStyleBackColor = true;
            buttonImage0.Click += ButtonImages_Click;
            // 
            // buttonImage1
            // 
            buttonImage1.FlatAppearance.BorderSize = 4;
            buttonImage1.Location = new Point(115, 185);
            buttonImage1.Name = "buttonImage1";
            buttonImage1.Size = new Size(150, 40);
            buttonImage1.TabIndex = 5;
            buttonImage1.Text = "Altitude";
            buttonImage1.UseVisualStyleBackColor = true;
            buttonImage1.Click += ButtonImages_Click;
            // 
            // buttonImage2
            // 
            buttonImage2.FlatAppearance.BorderSize = 4;
            buttonImage2.Location = new Point(115, 262);
            buttonImage2.Name = "buttonImage2";
            buttonImage2.Size = new Size(150, 40);
            buttonImage2.TabIndex = 6;
            buttonImage2.Text = "Temperature";
            buttonImage2.UseVisualStyleBackColor = true;
            buttonImage2.Click += ButtonImages_Click;
            // 
            // buttonImage3
            // 
            buttonImage3.FlatAppearance.BorderSize = 4;
            buttonImage3.Location = new Point(115, 345);
            buttonImage3.Name = "buttonImage3";
            buttonImage3.Size = new Size(150, 40);
            buttonImage3.TabIndex = 7;
            buttonImage3.Text = "Cloud and Rain";
            buttonImage3.UseVisualStyleBackColor = true;
            buttonImage3.Click += ButtonImages_Click;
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
            // buttonImage4
            // 
            buttonImage4.FlatAppearance.BorderSize = 4;
            buttonImage4.Location = new Point(329, 345);
            buttonImage4.Name = "buttonImage4";
            buttonImage4.Size = new Size(150, 40);
            buttonImage4.TabIndex = 10;
            buttonImage4.Text = "Biomes";
            buttonImage4.UseVisualStyleBackColor = true;
            buttonImage4.Click += ButtonImages_Click;
            // 
            // SimulationScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonImage4);
            Controls.Add(buttonBack);
            Controls.Add(buttonImage3);
            Controls.Add(buttonImage2);
            Controls.Add(buttonImage1);
            Controls.Add(buttonImage0);
            Name = "SimulationScreen";
            Size = new Size(800, 450);
            ResumeLayout(false);
        }

        #endregion
        private Button buttonImage0;
        private Button buttonImage1;
        private Button buttonImage2;
        private Button buttonImage3;
        private Button buttonBack;
        private Button buttonImage4;
    }
}