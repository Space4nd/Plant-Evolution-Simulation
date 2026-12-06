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


    }
}