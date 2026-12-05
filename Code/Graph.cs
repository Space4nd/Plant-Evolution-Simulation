using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace Plant_Evolution_Simulation.Code
{
    internal class Graph
    {
        private Chart chart;

        public Graph()
        {
            Application.EnableVisualStyles();

            chart = new Chart();
            chart.Dock = DockStyle.Fill;
            chart.ChartAreas.Add(new ChartArea("default"));

            Form form = new()
            {
                Width = 800,
                Height = 450,
                Text = "Graph"
            };

            form.Controls.Add(chart);
            form.Show();
        }

        public void AddSeries(string name, SeriesChartType type, Color colour)
        {
            Series series = new(name)
            {
                ChartType = type,
                Color = colour,
                ChartArea = "default",
                MarkerStyle = MarkerStyle.Cross
            };
            chart.Series.Add(series);
        }

        public void AddSeries(string name, SeriesChartType type)
        {
            AddSeries(name, type, Color.Black);
            return;
        }

        public bool AddPoint(int index, double x, double y, bool invalidate = false)
        {
            if (index < 0 || index >= chart.Series.Count)
                return false;

            chart.Series[index].Points.AddXY(x, y);

            if (invalidate)
                chart.Invalidate();
            return true;
        }

        public bool AddPoint(string name, double x, double y, bool invalidate = false)
        {
            int pos = FindSeries(name);
            if (pos == -1)
                return false;
                
            AddPoint(pos, x, y, invalidate);
            return true;
        }

        public int FindSeries(string name)
        {
            for (int i = 0; i < chart.Series.Count; i++)
            {
                if (chart.Series[i].Name == name)
                    return i;
            }
            return -1;
        }

        public void AddTrend(int pos)
        {
            Series series = chart.Series[pos];
            int n = series.Points.Count;
            double[] xs = new double[n];
            double[] ys = new double[n];
            for (int i = 0; i < n; i++)
            {
                xs[i] = series.Points[i].XValue;
                ys[i] = series.Points[i].YValues[0];
            }

            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
            for (int i = 0; i < n; i++)
            {
                sumX += xs[i];
                sumY += ys[i];
                sumXY += xs[i] * ys[i];
                sumX2 += xs[i] * xs[i];
            }
            
            double denominator = n * sumX2 - sumX * sumX;
            double slope = denominator == 0 ? 0 : (n * sumXY - sumX * sumY) / denominator;
            double intercept = (sumY - slope * sumX) / n;

            AddSeries($"{series.Name}_TREND", SeriesChartType.Line, series.Color);
            int pos2 = chart.Series.Count - 1;
            chart.Series[pos2].BorderWidth = 2;
            chart.Series[pos2].MarkerStyle = MarkerStyle.None;
            for (int i = 0; i < n; i++)
            {
                double x = series.Points[i].XValue;
                AddPoint(pos2, x, intercept + slope * x, i == n - 1); // only invalidate graph once all points plotted
            }
        }

        public void AddTrend(string name)
        {
            AddTrend(FindSeries(name));
        }

        public void AddLegend()
        {
            Legend legend = new()
            {
                DockedToChartArea = "default",
                Name = "Legend"
            };

            chart.Legends.Add(legend);

            foreach (Series series in chart.Series)
            {
                series.Legend = "Legend";
            }
        }
    }
}