using Plant_Evolution_Simulation.Code;

namespace Plant_Evolution_Simulation
{
    public partial class SimulationScreen : UserControl
    {
        public event Action<int> Image_Event;
        Terrain Terrain;

        public SimulationScreen(Terrain terrain)
        {
            Terrain = terrain;
            InitializeComponent();
        }

        private void ButtonBack_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new StartScreen());
        }

        private void ButtonImageCreate_Click(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    break;
                case 1:
                    Terrain.Image_Altitude(false);
                    break;
                case 2:
                    Terrain.Image_Temperature(false); 
                    break;
                case 3:
                    Terrain.Image_Cloud();
                    break;
                case 4:
                    Terrain.Image_Biome();
                    break;
            }
        }
    }
}