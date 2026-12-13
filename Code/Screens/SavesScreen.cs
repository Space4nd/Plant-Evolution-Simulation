using Plant_Evolution_Simulation.Code;
using Plant_Evolution_Simulation.Code.Screens;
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
    public partial class SavesScreen : UserControl
    {
        public SavesScreen()
        {
            InitializeComponent();
            buttonBack.Font = MainForm.FontBody;
            Font font = new Font((MainForm.FontBody.Name), 36f);
            buttonSave1.Font = font;
            buttonSave2.Font = font;
            buttonSave3.Font = font;
            buttonSave4.Font = font;
            if (Directory.Exists("..\\..\\..\\Saves\\Save_1"))
                buttonSave1.Text = "1";
            if (Directory.Exists("..\\..\\..\\Saves\\Save_2"))
                buttonSave2.Text = "2";
            if (Directory.Exists("..\\..\\..\\Saves\\Save_3"))
                buttonSave3.Text = "3";
            if (Directory.Exists("..\\..\\..\\Saves\\Save_4"))
                buttonSave4.Text = "4";
            this.Paint += new PaintEventHandler(StartPaint);
        }

        private void StartPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SolidBrush brush = new SolidBrush(MainForm.Accent[MainForm.LightDark]);
            g.FillRectangle(brush, 161, 11, 639, 24);
        }

        private void ButtonBack_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new StartScreen());
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                int index = button.Name[10] - 48;
                if (button.Text == "+")
                {
                    (Parent as MainForm).SwitchScreen(new NewSaveScreen(index));
                }
                else
                {
                    Cursor = Cursors.WaitCursor;
                    Terrain terrain = new Terrain(new DirectoryInfo($"..\\..\\..\\Saves\\Save_{index}"));
                    terrain.Load();
                    (Parent as MainForm).SwitchScreen(new SimulationScreen(terrain));
                }
            }
        }
    }
}