using Plant_Evolution_Simulation.Code;
using Plant_Evolution_Simulation.Code.Screens;
using System.Diagnostics;

namespace Plant_Evolution_Simulation
{
    public partial class MainForm : Form
    {
        #region Colours [Light Dark] & Fonts
        public static int LightDark = 0; // 0 = light, 1 = dark
        public static Color[] BgApp = new[] { Color.FromArgb(246, 245, 232), Color.FromArgb(23, 26, 18) };
        public static Color[] BgSidebar = new[] { Color.FromArgb(232, 232, 212), Color.FromArgb(33, 39, 25) };
        public static Color[] BgSurface = new[] { Color.FromArgb(255, 253, 244), Color.FromArgb(41, 47, 32) };
        public static Color[] BgInput = new[] { Color.FromArgb(236, 236, 217), Color.FromArgb(35, 41, 27) };
        public static Color[] BorderColour = new[] { Color.FromArgb(207, 210, 184), Color.FromArgb(59, 68, 44) };
        public static Color[] Accent = new[] { Color.FromArgb(113, 140, 69), Color.FromArgb(113, 143, 61) };
        public static Color[] TextPrimary = new[] { Color.FromArgb(32, 37, 25), Color.FromArgb(245, 247, 233) };
        public static Color[] TextSecondary = new[] { Color.FromArgb(81, 88, 70), Color.FromArgb(208, 214, 191) };
        public static Color[] TextMuted = new[] { Color.FromArgb(119, 125, 104), Color.FromArgb(153, 163, 135) };
        public static Color[] Success = new[] { Color.FromArgb(137, 211, 120), Color.FromArgb(36, 52, 25) };
        public static Color[] Warning = new[] { Color.FromArgb(211, 178, 120), Color.FromArgb(52, 47, 25) };
        public static Color[] Danger = new[] { Color.FromArgb(211, 132, 120), Color.FromArgb(52, 25, 25) };

        public static Font FontH1 = new ("Georgia", 28F, FontStyle.Bold);
        public static Font FontH2 = new ("Georgia", 18F, FontStyle.Regular);
        public static Font FontBody = new ("Georgia", 12F, FontStyle.Regular);
        public static Font FontSmall = new ("Georgia", 9F, FontStyle.Regular);
        public static Font FontNumber = new ("Consolas", 9F, FontStyle.Regular);

        private string[] biomeNames = ["Cold Desert", "Dry Tundra", "Moist Tundra", "Wet Tundra", "Rain Tundra", "Rain Forest 1", "Rain Forest 2", "Rain Forest 3", "Rain Forest 4", "Wet Forest 1", "Wet Forest 2", "Wet Forest 3", "Wet Forest 4", "Moist Forest 1", "Moist Forest 2", "Moist Forest 3", "Moist Forest 4", "Dry Forest 1", "Dry Forest 2", "Very Dry Forest", "Steppe", "Thorn Steppe", "Thorn Woodland", "Dry Scrub", "Desert Scrub 1", "Desert Scrub 2", "Desert Scrub 3", "Desert 1", "Desert 2", "Desert 3", "Desert 4", "Water"];
        public static Biome[] Biomes = new Biome[32];

        #endregion

        private Terrain terrain;

        public MainForm()
        {
            InitializeComponent();
            SwitchScreen(new StartScreen());
            using (StreamReader sr = new ("..\\..\\..\\Assets\\biomeColours.txt"))
            {
                string? text;
                int index = 0;
                while ((text = sr.ReadLine()) != null)
                {
                    int R = Convert.ToInt16(text[0..3]);
                    int G = Convert.ToInt16(text[4..7]);
                    int B = Convert.ToInt16(text[8..11]);
                    Biomes[index] = new Biome(biomeNames[index], R, G, B);
                    index++;
                }
            }
            using (StreamReader sr = new ("..\\..\\..\\Assets\\biomeStatistics.txt"))
            {
                // Cold Desert
                Biomes[0].annualPrecipitationMin = -1;
                Biomes[0].annualPrecipitationMax = 500;
                Biomes[0].biotemperatureMin = -273;
                Biomes[0].biotemperatureMax = 1.5f;

                string? text;
                int index = 1;
                while ((text = sr.ReadLine()) != null)
                {
                    int row = text[0] - 48;
                    int col = text[2] - 48;

                    if (col == 1)
                        Biomes[index].annualPrecipitationMin = -1;
                    else
                        Biomes[index].annualPrecipitationMin = 62.5f * (float)Math.Pow(2, col - 1);

                    Biomes[index].annualPrecipitationMax = 62.5f * (float)Math.Pow(2, col);
                    Biomes[index].biotemperatureMin = 1.5f * (float)Math.Pow(2, row - 1);
                    Biomes[index].biotemperatureMax = 1.5f * (float)Math.Pow(2, row);

                    index++;
                }
                // Open Water
                Biomes[index].annualPrecipitationMin = -1;
                Biomes[index].annualPrecipitationMax = -1;
                Biomes[index].biotemperatureMin = -1;
                Biomes[index].biotemperatureMax = -1;
            }
        }

        public void SwitchScreen(UserControl screen)
        {
            Controls.Clear();
            screen.Dock = DockStyle.Fill;
            Controls.Add(screen);
            ApplyThemeParent(this);

            if (screen is NewSaveScreen newSaveScreen)
            {
                newSaveScreen.NewTerrainEvent += HandleTerrainLoad;
                newSaveScreen.SelectDefaultTab();
            }
            if (screen is StartScreen startMenu)
            {
                startMenu.Exit_Event += HandleExit;
            }
            if (screen is SimulationScreen savesScreen)
            {
                savesScreen.Image_Event += HandleImageRequest;
            }
            if (screen is OptionsScreen optionsScreen)
            {
                optionsScreen.ToggleTheme_Event += HandleToggleTheme;
            }
        }

        private void HandleExit()
        {
            Application.Exit();
        }

        private void HandleTerrainLoad(Terrain t)
        {
            terrain = t;
            SwitchScreen(new SimulationScreen());
        }

        private void HandleImageRequest(int imageID)
        {
            string name;
            Bitmap bitmap;
            switch(imageID)
            {
                case 0:
                    name = "name";
                    bitmap = terrain.Image_Basic();
                    break;
                case 1:
                    name = "altitude";
                    bitmap = terrain.Image_Altitude(true);
                    break;
                case 2:
                    name = "temperature";
                    terrain.Step();
                    bitmap = terrain.Image_Temperature(false);
                    break;
                case 3:
                    name = "cloud";
                    bitmap = terrain.Image_Cloud();
                    break;
                case 4:
                    name = "biome";
                    bitmap = terrain.Image_Biome();
                    break;
                default:
                    return;
            }

            string file;
            int count = 0;
            do
            {
                file = $"{name}_{terrain.Year}.{terrain.Day}.{terrain.IsNoon}_{count:D3}.bmp"; // DOESNT WORK
                count++;
            }
            while (File.Exists(file));

            bitmap.Save(file);
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }

        #region Theme
        private void HandleToggleTheme()
        {
            LightDark = 1 - LightDark;
            ApplyThemeParent(this);
        }

        public void ApplyThemeParent(Control parent)
        {
            if (parent is Form)
                parent.BackColor = BgApp[LightDark];

            foreach (Control c in parent.Controls)
            {
                ApplyThemeChild(c);
                // Recurse into children
                if (c.HasChildren)
                    ApplyThemeParent(c);
            }

            parent.Invalidate();
        }

        public void ApplyThemeChild(Control c)
        {
            switch (c)
            {
                case TabPage tabPage:
                    tabPage.BackColor = Success[LightDark];
                    tabPage.ForeColor = Danger[LightDark];
                    break;

                case Panel:
                    c.BackColor = BgSurface[LightDark];
                    break;

                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = BorderColour[LightDark];
                    button.BackColor = BgSidebar[LightDark];
                    button.ForeColor = TextPrimary[LightDark];
                    button.FlatAppearance.MouseOverBackColor = BgSurface[LightDark];
                    button.FlatAppearance.MouseDownBackColor = BorderColour[LightDark];
                    break;

                case ComboBox comboBox:
                    comboBox.FlatStyle = FlatStyle.Flat;
                    comboBox.BackColor = BgInput[LightDark];
                    comboBox.ForeColor = TextPrimary[LightDark];
                    break;

                case TextBox textBox:
                    textBox.BackColor = BgInput[LightDark];
                    textBox.ForeColor = TextSecondary[LightDark];
                    break;

                case Label:
                    c.BackColor = c.Parent.BackColor;
                    
                    c.ForeColor = TextPrimary[LightDark];
                    break;

                case TrackBar:
                    c.BackColor = BgSurface[LightDark];
                    break;

                default:
                    c.BackColor = BgApp[LightDark];
                    c.ForeColor = TextPrimary[LightDark];
                    break;
            }
        }
#endregion
    }
}