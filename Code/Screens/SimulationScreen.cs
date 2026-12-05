using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Plant_Evolution_Simulation
{
    public partial class SimulationScreen : UserControl
    {
        public event Action<int> Image_Event;

        public SimulationScreen()
        {
            InitializeComponent();
        }

        private void ButtonImages_Click(object sender, EventArgs e)
        {
            int ID;
            if (sender is System.Windows.Forms.Button btn)
                ID = btn.Name[btn.Name.Length - 1] - 48;
            else
                ID = -1;

            Image_Event.Invoke(ID);
        }

        private void ButtonBack_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new StartScreen());
        }
    }
}