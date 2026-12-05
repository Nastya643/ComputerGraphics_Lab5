using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab5.Configure
{
    public static class ConfigureChart
    {
        public static void Configure(Chart projectChart, ChartArea projectChartArea)
        {
            projectChartArea.AxisX.MajorGrid.Enabled = false;
            projectChartArea.AxisY.MajorGrid.Enabled = false;

            ConfigureModel.PaintPart(projectChart, 0, 0, 0, 10, 0, 0, "AxesX", 3, Color.Crimson);
            ConfigureModel.PaintPart(projectChart, 0, 0, 0, 0, 10, 0, "AxesY", 3, Color.Chartreuse);
            ConfigureModel.PaintPart(projectChart, 0, 0, 0, 0, 0, 10, "AxesZ", 3, Color.Blue);
        }
    }
}