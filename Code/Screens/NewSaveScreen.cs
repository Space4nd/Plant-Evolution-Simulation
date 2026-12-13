using System.IO;

namespace Plant_Evolution_Simulation.Code.Screens
{
    public partial class NewSaveScreen : UserControl
    {
        public event Action<Terrain> NewTerrainEvent;
        private Terrain t;
        private DirectoryInfo SaveDirectory;

        public NewSaveScreen(int saveFolder)
        {
            InitializeComponent();
            this.Paint += new PaintEventHandler(StartPaint);
            textBoxSeed.Text = $"{new Random().Next(-32768, 32767)}";
            SaveDirectory = new($"..\\..\\..\\Saves\\Save_{saveFolder}");
        }

        private void StartPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SolidBrush brush = new SolidBrush(MainForm.Accent[MainForm.LightDark]);
            g.FillRectangle(brush, 160, 415, 480, 20);
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Text == "Create!")
            {
                Cursor = Cursors.WaitCursor;
                t = new(SaveDirectory);
                buttonTab1.Height = 31;
                buttonTab2.Height = 31;
                buttonTab3.Height = 31;
                buttonTab4.Height = 31;
                buttonTab1.Enabled = false;
                buttonTab2.Enabled = false;
                buttonTab3.Enabled = false;
                buttonTab4.Enabled = false;
                panel1.BringToFront();
                (Parent as MainForm).ApplyThemeChild(buttonTab1);
                (Parent as MainForm).ApplyThemeChild(buttonTab2);
                (Parent as MainForm).ApplyThemeChild(buttonTab3);
                (Parent as MainForm).ApplyThemeChild(buttonTab4);
                GenerationStatusChanged(-1);
                t.GenerationStatus_Event += GenerationStatusChanged;
                t.Seed = Convert.ToInt16(textBoxSeed.Text);
                t.Height = trackBar1.Value;
                t.AltitudeRange = trackBar2.Value;
                t.SeaLevel = trackBar3.Value;
                t.YearLength = trackBar4.Value;
                t.SolarConstant = trackBar5.Value;
                t.AxialTilt = trackBar6.Value;
                t.DayOffset = trackBar7.Value;
                t.EarthSunDist = trackBar8.Value / 100.0;
                t.TemperatureAvg = trackBar9.Value;
                t.TemperatureRange = trackBar10.Value;
                t.HumidityBaseline = trackBar11.Value / 100.0;
                t.HumidityDistanceLimit = trackBar12.Value;
                t.PrecipitationMax = trackBar13.Value;
                t.CloudHumidityCutOff = trackBar14.Value / 100.0;
                t.RainHumidityCutOff = trackBar15.Value / 100.0;
                t.AmplitudePercentageChange = trackBar16.Value / 100.0;
                t.FrequencyPercentageChange = trackBar17.Value / 100.0;
                t.FrequencyInitial = trackBar18.Value / 100.0;
                t.Generate();
                button.Text = "Continue";
                buttonTab1.Enabled = true;
                buttonTab2.Enabled = true;
                buttonTab3.Enabled = true;
                buttonTab4.Enabled = true;
                Cursor = Cursors.Default;
            }
            else
            {
                NewTerrainEvent.Invoke(t);
            }
        }

        private void GenerationStatusChanged(int status)
        {
            panel2.Width = (status + 1) * 700 / 6;
            if (status == 5)
                panel2.BackColor = MainForm.Success[MainForm.LightDark];
            else if (status > 0)
                panel2.BackColor = MainForm.Warning[MainForm.LightDark];
            else
                panel2.BackColor = MainForm.Danger[MainForm.LightDark];
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new StartScreen());
        }

        private void ButtonTab_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(SaveDirectory.FullName))
                SaveDirectory.Delete(true);

            buttonCreate.Text = "Create!";
            buttonTab1.Height = 31;
            buttonTab2.Height = 31;
            buttonTab3.Height = 31;
            buttonTab4.Height = 31;
            (Parent as MainForm).ApplyThemeParent(this);
            if (sender is Button button)
            {
                button.Height = 35;
                button.BackColor = MainForm.BgSurface[MainForm.LightDark];
                switch (button.Name[button.Name.Length - 1])
                {
                    case '1':
                        panelTab1.BringToFront();
                        panelTab1.Invalidate();
                        break;
                    case '2':
                        panelTab2.BringToFront();
                        break;
                    case '3':
                        panelTab3.BringToFront();
                        break;
                    case '4':
                        panelTab4.BringToFront();
                        break;
                }
            }
        }

        public void SelectDefaultTab()
        {
            buttonReset1.PerformClick();
            buttonReset2.PerformClick();
            buttonReset3.PerformClick();
            buttonReset4.PerformClick();
            buttonTab1.PerformClick();
        }

        private void TrackbarChanged(Object sender, EventArgs e)
        {
            if (sender is TrackBar trackbar)
            {
                if (trackbar.Value % trackbar.TickFrequency > trackbar.TickFrequency / 2)
                    trackbar.Value = trackbar.Value - (trackbar.Value % trackbar.TickFrequency) + trackbar.TickFrequency;
                else
                    trackbar.Value = trackbar.Value - (trackbar.Value % trackbar.TickFrequency);

                Control parent = trackbar.Parent;

                if (parent == panelTab1)
                {
                    if (trackBar3.Value > trackBar2.Value) // Sea level must be less than world height
                        trackBar3.Value = trackBar2.Value;
                    trackBar3.Maximum = trackBar2.Value;

                    if (trackBar12.Value > trackBar1.Value / 2) // The humidity effect range must be less than half the world size
                        trackBar12.Value = trackBar1.Value / 2;
                    trackBar12.Maximum = Math.Min(50, trackBar1.Value / 2);

                    label1.Text = $"{trackBar1.Value}";
                    label2.Text = $"{trackBar2.Value}";
                    label3.Text = $"{trackBar3.Value}";
                    label4.Text = $"{trackBar4.Value}";
                }
                else if (parent == panelTab2)
                {
                    label5.Text = $"{trackBar5.Value}";
                    label6.Text = $"{trackBar6.Value} deg";
                    label7.Text = $"{trackBar7.Value}";
                    label8.Text = $"{trackBar8.Value} %";
                    label9.Text = $"{trackBar9.Value} C";
                    label10.Text = $"{trackBar10.Value} C";
                }
                else if (parent == panelTab3)
                {
                    label11.Text = $"{trackBar11.Value} % ";
                    label12.Text = $"{trackBar12.Value}";
                    label13.Text = $"{trackBar13.Value} mm";
                    label14.Text = $"{trackBar14.Value} %";
                    label15.Text = $"{trackBar15.Value} %";
                }
                else
                {
                    label16.Text = $"{trackBar16.Value} %";
                    label17.Text = $"{trackBar17.Value} %";
                    label18.Text = $"{trackBar18.Value / 100.0}";
                }
            }
        }

        private void TextBox_TextChanged(Object sender, EventArgs e)
        {
            if (sender is TextBox t)
            {
                try
                {
                    int num = Convert.ToInt16(t.Text);
                    t.BackColor = MainForm.BgInput[MainForm.LightDark];
                    buttonCreate.Enabled = true;
                }
                catch (Exception)
                {
                    t.BackColor = MainForm.Danger[MainForm.LightDark];
                    buttonCreate.Enabled = false;
                }
            }
        }

        private void ButtonReset_Click(Object sender, EventArgs e)
        {
            if (sender is Button b)
            {
                switch (b.Name[b.Name.Length - 1])
                {
                    case '1':
                        trackBar1.Value = 90;
                        trackBar2.Value = 19500;
                        trackBar3.Value = 10000;
                        trackBar3.Maximum = 30000;
                        trackBar4.Value = 365;
                        break;
                    case '2':
                        trackBar5.Value = 1360;
                        trackBar6.Value = 23;
                        trackBar7.Value = 81;
                        trackBar8.Value = 100;
                        trackBar9.Value = 35;
                        trackBar10.Value = 70;
                        break;
                    case '3':
                        trackBar11.Value = 70;
                        trackBar12.Value = 30;
                        trackBar13.Value = 40;
                        trackBar14.Value = 10;
                        trackBar15.Value = 20;
                        break;
                    case '4':
                        trackBar16.Value = 50;
                        trackBar17.Value = 200;
                        trackBar18.Value = 125;
                        break;
                }
            }
        }
    }
}