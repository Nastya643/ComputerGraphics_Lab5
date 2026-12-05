using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using Lab5.Configure;

namespace Lab5.Transformations
{
    public static class Translation
    {
        public static void DoTranslation(Chart projectChart, float translationX, float translationY, float translationZ)
        {
            var figureSeries = projectChart.Series.Where(series => !series.Name.Contains("Axes")).ToArray();

            foreach (var variable in figureSeries)
            {
                projectChart.Series.Remove(variable);
            }

            foreach (var variable in ConfigureModel.ReferenceData.Values)
            {
                variable.X += translationX;
                variable.Y += translationY;
                variable.Z += translationZ;
            }

            ConfigureModel.PaintHome(projectChart);
        }
    }
}