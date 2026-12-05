namespace Plant_Evolution_Simulation
{
    partial class SavesScreen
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
            buttonSave1 = new Button();
            buttonSave3 = new Button();
            buttonSave2 = new Button();
            buttonSave4 = new Button();
            buttonSave0 = new Button();
            SuspendLayout();
            // 
            // buttonBack
            // 
            buttonBack.Cursor = Cursors.Hand;
            buttonBack.FlatAppearance.BorderSize = 4;
            buttonBack.Location = new Point(3, 3);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(150, 43);
            buttonBack.TabIndex = 5;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += ButtonBack_Click;
            // 
            // buttonSave1
            // 
            buttonSave1.Cursor = Cursors.Hand;
            buttonSave1.FlatAppearance.BorderSize = 4;
            buttonSave1.Location = new Point(10, 56);
            buttonSave1.Name = "buttonSave1";
            buttonSave1.Size = new Size(385, 187);
            buttonSave1.TabIndex = 1;
            buttonSave1.Text = "+";
            buttonSave1.UseVisualStyleBackColor = true;
            buttonSave1.Click += ButtonSave_Click;
            // 
            // buttonSave3
            // 
            buttonSave3.Cursor = Cursors.Hand;
            buttonSave3.FlatAppearance.BorderSize = 4;
            buttonSave3.Location = new Point(10, 253);
            buttonSave3.Name = "buttonSave3";
            buttonSave3.Size = new Size(385, 187);
            buttonSave3.TabIndex = 3;
            buttonSave3.Text = "+";
            buttonSave3.UseVisualStyleBackColor = true;
            buttonSave3.Click += ButtonSave_Click;
            // 
            // buttonSave2
            // 
            buttonSave2.BackgroundImageLayout = ImageLayout.None;
            buttonSave2.Cursor = Cursors.Hand;
            buttonSave2.FlatAppearance.BorderSize = 4;
            buttonSave2.Location = new Point(405, 56);
            buttonSave2.Name = "buttonSave2";
            buttonSave2.Size = new Size(385, 187);
            buttonSave2.TabIndex = 2;
            buttonSave2.Text = "+";
            buttonSave2.UseVisualStyleBackColor = true;
            buttonSave2.Click += ButtonSave_Click;
            // 
            // buttonSave4
            // 
            buttonSave4.Cursor = Cursors.Hand;
            buttonSave4.FlatAppearance.BorderSize = 4;
            buttonSave4.Location = new Point(405, 253);
            buttonSave4.Name = "buttonSave4";
            buttonSave4.Size = new Size(385, 187);
            buttonSave4.TabIndex = 4;
            buttonSave4.Text = "+";
            buttonSave4.UseVisualStyleBackColor = true;
            buttonSave4.Click += ButtonSave_Click;
            // 
            // button1
            // 
            buttonSave0.Cursor = Cursors.Hand;
            buttonSave0.FlatAppearance.BorderSize = 4;
            buttonSave0.Location = new Point(640, 7);
            buttonSave0.Name = "buttonSave0";
            buttonSave0.Size = new Size(150, 43);
            buttonSave0.TabIndex = 6;
            buttonSave0.Text = "Temp";
            buttonSave0.UseVisualStyleBackColor = true;
            buttonSave0.Click += ButtonSave_Click;
            // 
            // SavesScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonSave0);
            Controls.Add(buttonSave4);
            Controls.Add(buttonSave2);
            Controls.Add(buttonSave3);
            Controls.Add(buttonSave1);
            Controls.Add(buttonBack);
            Name = "SavesScreen";
            Size = new Size(800, 450);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonBack;
        private Button buttonSave1;
        private Button buttonSave3;
        private Button buttonSave2;
        private Button buttonSave4;
        private Button buttonSave0;
    }
}