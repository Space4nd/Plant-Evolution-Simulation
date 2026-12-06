using Plant_Evolution_Simulation.Code;
using System.Diagnostics;
using System.Windows.Forms.DataVisualization.Charting;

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
            LoadImages();
            LoadGraphs();
            comboBox1.SelectedIndex = 0;
            comboBox4.Items.AddRange(Enum.GetNames(typeof(GraphMetrics)));
            comboBox5.Items.AddRange(Enum.GetNames(typeof(GraphAxis)));
            comboBox4.SelectedIndex = 0;
            comboBox5.SelectedIndex = 0;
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
            LoadImages();
        }

        private void ButtonGraphCreate_Click(object sender, EventArgs e)
        {
            Graph g = new(Terrain, (GraphMetrics)(comboBox4.SelectedIndex - 1), (GraphAxis)(comboBox5.SelectedIndex - 1), trackBar1.Value, (int)Math.Round(Terrain.Height * (90 - trackBar2.Value) / 180.0), (int)Math.Round(Terrain.Width * (180 - trackBar2.Value) / 360.0));
            Terrain.Graphs.Add(g);
            g.Show();
            LoadGraphs();
        }

        private void LoadImages()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.Add("(Select Image)");
            comboBox2.SelectedIndex = 0;
            foreach (FileInfo file in new DirectoryInfo(Path.Combine(Terrain.Directory.Parent.FullName, "Images")).GetFiles())
            {
                comboBox2.Items.Add(file.Name);
            }
        }

        private void LoadGraphs()
        {
            comboBox3.Items.Clear();
            comboBox3.Items.Add("(Select Graph)");
            comboBox3.SelectedIndex = 0;
            foreach (Graph g in Terrain.Graphs.Array())
            {
                comboBox3.Items.Add(g.Name);
            }
        }

        private void ButtonImageLoad_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0 || comboBox2.SelectedItem is not string fileName)
                return;

            string imagePath = Path.Combine(Terrain.Directory.Parent.FullName, "Images", fileName);

            if (!File.Exists(imagePath))
                return;

            Process.Start(new ProcessStartInfo(imagePath) { UseShellExecute = true });
        }

        private void ButtonGraphLoad_Click(Object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex != 0)
            {
                Terrain.Graphs.Item(comboBox3.SelectedIndex - 1).Show();
            }
        }

        private void ButtonGraphDelete_Click(Object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex != 0)
            {
                Terrain.Graphs.Remove(comboBox3.SelectedIndex - 1);
            }
            LoadGraphs();
        }

        private void ButtonDeleteSave(object sender, EventArgs e)
        {
            Terrain.Directory.Parent.Delete(true);
            (Parent as MainForm).SwitchScreen(new StartScreen());
        }

        private void VerifyGraphSettings(object sender, EventArgs e)
        {
            switch (comboBox4.SelectedIndex)
            {
                case 0:
                    buttonGraphCreate.Enabled = false;
                    break;
                case 1:
                    buttonGraphCreate.Enabled = comboBox5.SelectedIndex != 0 && comboBox5.SelectedIndex != 3;
                    break;
                default:
                    buttonGraphCreate.Enabled = comboBox5.SelectedIndex != 0;
                    break;

            }
        }

        private void ComboBoxAxis_Changed(object sender, EventArgs e)
        {
            switch ((sender as ComboBox).SelectedIndex)
            {
                case 0:
                    trackBar1.Enabled = false;
                    trackBar2.Enabled = false;
                    trackBar3.Enabled = false;
                    label1.Enabled = false;
                    label2.Enabled = false;
                    label3.Enabled = false;
                    label4.Enabled = false;
                    label5.Enabled = false;
                    label6.Enabled = false;
                    break;
                case 1:
                    trackBar1.Maximum = Terrain.Height / 2;
                    trackBar1.Enabled = true;
                    trackBar2.Enabled = false;
                    trackBar3.Enabled = true;
                    label1.Enabled = true;
                    label2.Enabled = false;
                    label3.Enabled = true;
                    label4.Enabled = true;
                    label5.Enabled = false;
                    label6.Enabled = true;
                    break;
                case 2:
                    trackBar1.Maximum = Terrain.Width / 2;
                    trackBar1.Enabled = true;
                    trackBar2.Enabled = true;
                    trackBar3.Enabled = false;
                    label1.Enabled = true;
                    label2.Enabled = true;
                    label3.Enabled = false;
                    label4.Enabled = true;
                    label5.Enabled = true;
                    label6.Enabled = false;
                    break;
                case 3:
                    trackBar1.Maximum = Terrain.YearLength;
                    trackBar1.Enabled = true;
                    trackBar2.Enabled = true;
                    trackBar3.Enabled = true;
                    label1.Enabled = true;
                    label2.Enabled = true;
                    label3.Enabled = true;
                    label4.Enabled = true;
                    label5.Enabled = true;
                    label6.Enabled = true;
                    break;
            }
            trackBar1.Value = trackBar1.Value;
            trackBar2.Value = trackBar1.Value;
            trackBar3.Value = trackBar1.Value;
            VerifyGraphSettings(sender, e);
        }

        private void TrackbarChanged(Object sender, EventArgs e)
        {
            if (sender is TrackBar trackbar)
            {
                int value;
                if (trackbar.Value % trackbar.TickFrequency > trackbar.TickFrequency / 2)
                    value = trackbar.Value - (trackbar.Value % trackbar.TickFrequency) + trackbar.TickFrequency;
                else
                    value = trackbar.Value - (trackbar.Value % trackbar.TickFrequency);
                trackbar.Value = Math.Min(Math.Max(value, trackbar.Minimum), trackbar.Maximum);

                label1.Text = $"{trackBar1.Value}";
                label2.Text = $"{trackBar2.Value} °";
                label3.Text = $"{trackBar3.Value} °";
            }
        }
    }
}