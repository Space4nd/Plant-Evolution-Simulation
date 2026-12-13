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
    public partial class OptionsScreen : UserControl
    {
        public event Action? ToggleTheme_Event;

        private string[] biomes = new string[] { "( Select Biome )", "Cold Desert", "Dry Tundra", "Moist Tundra", "Wet Tundra", "Rain Tundra", "Rain Forest 1", "Rain Forest 2", "Rain Forest 3", "Rain Forest 4", "Wet Forest 1", "Wet Forest 2", "Wet Forest 3", "Wet Forest 4", "Moist Forest 1", "Moist Forest 2", "Moist Forest 3", "Moist Forest 4", "Dry Forest 1", "Dry Forest 2", "Very Dry Forest", "Steppe", "Thorn Steppe", "Thorn Woodland", "Dry Scrub", "Desert Scrub 1", "Desert Scrub 2", "Desert Scrub 3", "Desert 1", "Desert 2", "Desert 3", "Desert 4", "Water"};
        private static int[,] DefaultBiomeColours = new int[,] { { 255, 255, 255 }, { 128, 128, 128 }, { 96, 128, 128 }, { 64, 128, 144 }, { 32, 128, 192 }, { 64, 160, 144 }, { 64, 192, 144 }, { 64, 225, 144 }, { 64, 255, 144 }, { 32, 160, 194 }, { 32, 192, 192 }, { 32, 225, 192 }, { 32, 255, 160 }, { 96, 160, 128 }, { 96, 192, 128 }, { 96, 225, 128 }, { 96, 255, 128 }, { 128, 225, 128 }, { 128, 255, 128 }, { 160, 255, 128 }, { 128, 192, 128 }, { 160, 225, 128 }, { 192, 255, 128 }, { 128, 160, 128 }, { 160, 192, 128 }, { 192, 225, 128 }, { 225, 255, 128 }, { 160, 160, 128 }, { 192, 192, 128 }, { 225, 225, 128 }, { 255, 255, 128 }, { 50, 28, 128 } };

        private Color biomePreviewColor;
        private Rectangle previewRect = new Rectangle(516, 273, 183, 90);

        public OptionsScreen()
        {
            InitializeComponent();

            // Set fonts on buttons
            foreach (Control c in Controls)
            {
                if (c is System.Windows.Forms.Button)
                {
                    c.Font = MainForm.FontBody;
                }
                else if (c is Label)
                {
                    c.Font = MainForm.FontSmall;
                }
                else if (c is System.Windows.Forms.TextBox)
                {
                    c.Font = MainForm.FontNumber;
                }
            }

            // Initialises Combo Box
            comboBoxBiomeColours.Items.AddRange(biomes);
            comboBoxBiomeColours.SelectedIndex = 0;
            this.Paint += new PaintEventHandler(StartPaint);
        }

        private void StartPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Accent Bars
            SolidBrush brush = new SolidBrush(MainForm.Accent[MainForm.LightDark]);
            g.FillRectangle(brush, 0, 46, 800, 24);
            g.FillRectangle(brush, 383, 0, 34, 550);

            // Biome Preview Box
            brush = new SolidBrush(MainForm.BorderColour[MainForm.LightDark]);
            g.FillRectangle(brush, 511, 268, 193, 100);

            if (!biomePreviewColor.IsEmpty)
            {
                brush = new SolidBrush(biomePreviewColor);
                g.FillRectangle(brush, previewRect);
            }
        }

        public void ThemeButton_Click(object sender, EventArgs e)
        {
            ToggleTheme_Event?.Invoke();
            if (buttonTheme.Text == "Light Mode")
                buttonTheme.Text = "Dark Mode";
            else
                buttonTheme.Text = "Light Mode";
            ValidateColours();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            (Parent as MainForm).SwitchScreen(new StartScreen());
        }

        private void comboBoxBiomeColours_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxBiomeColours.SelectedIndex == 0)
            {
                textBoxRed.Text = "";
                textBoxGreen.Text = "";
                textBoxBlue.Text = "";

                biomePreviewColor = Color.Empty;
                Invalidate(previewRect);
            }
            else
            {
                int index = comboBoxBiomeColours.SelectedIndex - 1;
                int r = MainForm.Biomes[index].R;
                int g = MainForm.Biomes[index].G;
                int b = MainForm.Biomes[index].B;

                textBoxRed.Text = $"{r}";
                textBoxGreen.Text = $"{g}";
                textBoxBlue.Text = $"{b}";
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            (Parent as MainForm).ApplyThemeChild(buttonApply);
            if (!ValidateColours() || comboBoxBiomeColours.SelectedIndex == 0 || sender is not System.Windows.Forms.TextBox textBox)
                return;

            switch (textBox.Name[7])
            {
                case 'R':
                    if (Convert.ToInt16(textBox.Text) != MainForm.Biomes[comboBoxBiomeColours.SelectedIndex - 1].R)
                        textBox.BackColor = MainForm.Warning[MainForm.LightDark];
                    else
                        (Parent as MainForm).ApplyThemeChild(textBox);

                    break;
                case 'G':
                    if (Convert.ToInt16(textBox.Text) != MainForm.Biomes[comboBoxBiomeColours.SelectedIndex - 1].G)
                        textBox.BackColor = MainForm.Warning[MainForm.LightDark];
                    else
                        (Parent as MainForm).ApplyThemeChild(textBox);
                    break;
                case 'B':
                    if (Convert.ToInt16(textBox.Text) != MainForm.Biomes[comboBoxBiomeColours.SelectedIndex - 1].B)
                        textBox.BackColor = MainForm.Warning[MainForm.LightDark];
                    else
                        (Parent as MainForm).ApplyThemeChild(textBox);
                    break;
                default:
                    throw new InvalidDataException();
            }
        }

        private bool ValidateColours()
        {
            buttonApply.Enabled = false;
            if (comboBoxBiomeColours.SelectedIndex == 0)
                return false;

            int r = 0;
            int g = 0;
            int b = 0;
            
            if (TryConvertText(textBoxRed, ref r) & TryConvertText(textBoxGreen, ref g) & TryConvertText(textBoxBlue, ref b))
            {
                biomePreviewColor = Color.FromArgb(r, g, b);
                Invalidate(previewRect);
                buttonApply.Enabled = true;
                return true;
            }
            return false;
        }

        private bool TryConvertText(System.Windows.Forms.TextBox textBox, ref int num)
        {
            try
            {
                num = Convert.ToInt16(textBox.Text);
                if (num > 255 || num < 0)
                    throw new InvalidDataException();

                (Parent as MainForm).ApplyThemeChild(textBox);
            }
            catch (Exception ex)
            {
                textBox.BackColor = MainForm.Danger[MainForm.LightDark];
                return false;
            }
            return true;
        }

        private void ButtonApply_Click(object sender, EventArgs e)
        {
            int index = comboBoxBiomeColours.SelectedIndex - 1;

            int r = Convert.ToInt16(textBoxRed.Text);
            int g = Convert.ToInt16(textBoxGreen.Text);
            int b = Convert.ToInt16(textBoxBlue.Text);

            MainForm.Biomes[index].R = r;
            MainForm.Biomes[index].G = g;
            MainForm.Biomes[index].B = b;
            // Ensure each component is exactly 3 digits
            string alteredLine = $"{r:D3},{g:D3},{b:D3}";
            string path = "..\\..\\..\\Assets\\biomeColours.txt";

            try
            {
                int biomeCount = MainForm.Biomes.Length;
                string[] lines = File.ReadAllLines(path);
                lines[index] = alteredLine;

                File.WriteAllLines(path, lines);
                (Parent as MainForm).ApplyThemeParent(this);
                buttonApply.BackColor = MainForm.Success[MainForm.LightDark];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to save biome colours: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonApply.BackColor = MainForm.Danger[MainForm.LightDark];
            }
        }

        private void ButtonRevert_Click(object sender, EventArgs e)
        {
            int index = comboBoxBiomeColours.SelectedIndex - 1;
            if (index > -1)
            {
                MainForm.Biomes[index].R = DefaultBiomeColours[index, 0];
                MainForm.Biomes[index].G = DefaultBiomeColours[index, 1];
                MainForm.Biomes[index].B = DefaultBiomeColours[index, 2];
                comboBoxBiomeColours.SelectedIndex = 0;
                comboBoxBiomeColours.SelectedIndex = index + 1;
            }
        }

        private void ButtonRevertAll_Click(object sender, EventArgs e)
        {
            comboBoxBiomeColours.SelectedIndex = 0;
            for (int i = 0; i < DefaultBiomeColours.GetLength(0); i++)
            {
                comboBoxBiomeColours.SelectedIndex = i + 1;
                textBoxRed.Text = $"{DefaultBiomeColours[i, 0]}";
                textBoxGreen.Text = $"{DefaultBiomeColours[i, 1]}";
                textBoxBlue.Text = $"{DefaultBiomeColours[i, 2]}";
                ButtonApply_Click(this, e);
            }
            comboBoxBiomeColours.SelectedIndex = 0;
        }
    }
}