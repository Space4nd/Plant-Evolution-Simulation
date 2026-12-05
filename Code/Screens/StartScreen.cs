using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Plant_Evolution_Simulation
{
    public partial class StartScreen : UserControl
    {
        public event Action Exit_Event;

        public StartScreen()
        {
            InitializeComponent();

            labelTitle.Font = MainForm.FontH1;
            buttonFiles.Font = MainForm.FontBody;
            buttonOptions.Font = MainForm.FontBody;
            buttonExit.Font = MainForm.FontBody;

            this.Paint += new PaintEventHandler(StartPaint);
        }

        private void StartPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SolidBrush brush = new SolidBrush(MainForm.Accent[MainForm.LightDark]);
            g.FillRectangle(brush, 0, 88, 800, 40);
            g.FillRectangle(brush, 292, 128, 40, 322);
        }

        private void LabelTitle_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            string[] fonts = ["Century Gothic", "Agency FB", "Baskerville Old Face", "Bodoni MT", "Britannic Bold", "Broadway", "Californian FB", "Century", "Garamond", "Georgia", "Times New Roman"];
            ((Label)sender).Font = new Font(fonts[rand.Next(fonts.Length)], 28F, FontStyle.Bold);
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new SavesScreen());
        }

        private void OptionButton_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new OptionsScreen());

        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Exit_Event?.Invoke();
        }
    }
}