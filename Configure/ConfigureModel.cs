using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab5.Configure
{
    public static class ConfigureModel
    {
        public static double Sx;
        public static double Sy;
        public static double Sz;

        public static float Area;
        public static float Height;

        public static Dictionary<char, Point3D> ReferenceData;


        public static void ConfigureReferenceData()
        {
            ReferenceData = new Dictionary<char, Point3D>
            {
                { 'A', new Point3D { X = 0, Y = 0, Z = 0 } },
                { 'B', new Point3D { X = Area, Y = 0, Z = 0 } },
                { 'C', new Point3D { X = Area, Y = Area, Z = 0 } },
                { 'D', new Point3D { X = 0, Y = Area, Z = 0 } },
                { 'E', new Point3D { X = 0, Y = 0, Z = Area } },
                { 'F', new Point3D { X = Area, Y = 0, Z = Area } },
                { 'G', new Point3D { X = Area, Y = Area, Z = Area } },
                { 'H', new Point3D { X = 0, Y = Area, Z = Area } },
                { 'I', new Point3D { X = Area / 2, Y = Area / 2, Z = Area + Height } },
                { 'Q', new Point3D { X = Area * 1 / 4, Y = Area, Z = 0 } },
                { 'W', new Point3D { X = Area * 3 / 4, Y = Area, Z = 0 } },
                { 'R', new Point3D { X = Area * 1 / 4, Y = Area, Z = Area / 2 } },
                { 'T', new Point3D { X = Area * 3 / 4, Y = Area, Z = Area / 2 } }
            };
        }

        public static void PaintHome(Chart projectChart)
        {
            var figureSeries = projectChart.Series.Where(series => series.Name.Contains("HomePart")).ToArray();

            foreach (var variable in figureSeries)
            {
                projectChart.Series.Remove(variable);
            }

            PaintPart(projectChart, ReferenceData['A'].X, ReferenceData['A'].Y, ReferenceData['A'].Z,
                ReferenceData['B'].X, ReferenceData['B'].Y, ReferenceData['B'].Z, "HomePart1");

            PaintPart(projectChart, ReferenceData['B'].X, ReferenceData['B'].Y, ReferenceData['B'].Z,
                ReferenceData['C'].X, ReferenceData['C'].Y, ReferenceData['C'].Z, "HomePart2");

            PaintPart(projectChart, ReferenceData['C'].X, ReferenceData['C'].Y, ReferenceData['C'].Z,
                ReferenceData['D'].X, ReferenceData['D'].Y, ReferenceData['D'].Z, "HomePart3");

            PaintPart(projectChart, ReferenceData['D'].X, ReferenceData['D'].Y, ReferenceData['D'].Z,
                ReferenceData['A'].X, ReferenceData['A'].Y, ReferenceData['A'].Z, "HomePart4");

            PaintPart(projectChart, ReferenceData['E'].X, ReferenceData['E'].Y, ReferenceData['E'].Z,
                ReferenceData['H'].X, ReferenceData['H'].Y, ReferenceData['H'].Z, "HomePart5");

            PaintPart(projectChart, ReferenceData['H'].X, ReferenceData['H'].Y, ReferenceData['H'].Z,
                ReferenceData['G'].X, ReferenceData['G'].Y, ReferenceData['G'].Z, "HomePart6");

            PaintPart(projectChart, ReferenceData['G'].X, ReferenceData['G'].Y, ReferenceData['G'].Z,
                ReferenceData['F'].X, ReferenceData['F'].Y, ReferenceData['F'].Z, "HomePart7");

            PaintPart(projectChart, ReferenceData['F'].X, ReferenceData['F'].Y, ReferenceData['F'].Z,
                ReferenceData['E'].X, ReferenceData['E'].Y, ReferenceData['E'].Z, "HomePart8");


            PaintPart(projectChart, ReferenceData['A'].X, ReferenceData['A'].Y, ReferenceData['A'].Z,
                ReferenceData['E'].X, ReferenceData['E'].Y, ReferenceData['E'].Z, "HomePart9");

            PaintPart(projectChart, ReferenceData['B'].X, ReferenceData['B'].Y, ReferenceData['B'].Z,
                ReferenceData['F'].X, ReferenceData['F'].Y, ReferenceData['F'].Z, "HomePart10");

            PaintPart(projectChart, ReferenceData['C'].X, ReferenceData['C'].Y, ReferenceData['C'].Z,
                ReferenceData['G'].X, ReferenceData['G'].Y, ReferenceData['G'].Z, "HomePart11");

            PaintPart(projectChart, ReferenceData['D'].X, ReferenceData['D'].Y, ReferenceData['D'].Z,
                ReferenceData['H'].X, ReferenceData['H'].Y, ReferenceData['H'].Z, "HomePart12");

            PaintPart(projectChart, ReferenceData['E'].X, ReferenceData['E'].Y, ReferenceData['E'].Z,
                ReferenceData['I'].X, ReferenceData['I'].Y, ReferenceData['I'].Z, "HomePart13");

            PaintPart(projectChart, ReferenceData['F'].X, ReferenceData['F'].Y, ReferenceData['F'].Z,
                ReferenceData['I'].X, ReferenceData['I'].Y, ReferenceData['I'].Z, "HomePart14");

            PaintPart(projectChart, ReferenceData['G'].X, ReferenceData['G'].Y, ReferenceData['G'].Z,
                ReferenceData['I'].X, ReferenceData['I'].Y, ReferenceData['I'].Z, "HomePart15");

            PaintPart(projectChart, ReferenceData['H'].X, ReferenceData['H'].Y, ReferenceData['H'].Z,
                ReferenceData['I'].X, ReferenceData['I'].Y, ReferenceData['I'].Z, "HomePart16");

            PaintPart(projectChart, ReferenceData['Q'].X, ReferenceData['Q'].Y, ReferenceData['Q'].Z,
                ReferenceData['R'].X, ReferenceData['R'].Y, ReferenceData['R'].Z, "HomePart17");

            PaintPart(projectChart, ReferenceData['R'].X, ReferenceData['R'].Y, ReferenceData['R'].Z,
                ReferenceData['T'].X, ReferenceData['T'].Y, ReferenceData['T'].Z, "HomePart18");

            PaintPart(projectChart, ReferenceData['T'].X, ReferenceData['T'].Y, ReferenceData['T'].Z,
                ReferenceData['W'].X, ReferenceData['W'].Y, ReferenceData['W'].Z, "HomePart19");
        }

        public static void PaintPart(Chart projectChart, double x1, double y1, double z1, double x2, double y2,
            double z2, string name, int borderWidth = 1, Color color = default)
        {
            if (color == default)
            {
                color = Color.Black;
            }

            var findSeries = projectChart.Series.FindByName(name);
            if (findSeries == null)
            {
                findSeries = new Series
                {
                    Name = name,
                    ChartType = SeriesChartType.Line,
                    BorderWidth = borderWidth,
                    Color = color
                };
            }


            var first = ProjectTo2D(x1, y1, z1);
            var second = ProjectTo2D(x2, y2, z2);

            findSeries.Points.AddXY(first.x, first.y);
            findSeries.Points.AddXY(second.x, second.y);

            projectChart.Series.Add(findSeries);
        }

        private static (double x, double y) ProjectTo2D(double x, double y, double z)
        {
            var rotationMatrixZ = new[,]
            {
                { Math.Cos(Math.PI / 4), -Math.Sin(Math.PI / 4), 0, 0 },
                { Math.Sin(Math.PI / 4), Math.Cos(Math.PI / 4), 0, 0 },
                { 0, 0, 1, 0 },
                { 0, 0, 0, 1 }
            };

            double[,] matrix =
            {
                { 0, 0, 0, 1.0 / Sx },
                { 0, 1, 0, 1.0 / Sy },
                { 0, 0, 1, 1.0 / Sz },
                { 0, 0, 0, 1 }
            };

            double[,] matrixPoint =
            {
                { x, y, z, 1 }
            };

            var matrixAfterRotation = MatrixMultiplication(rotationMatrixZ, matrix);


            var finalMatrix = MatrixMultiplication(matrixPoint, matrixAfterRotation);

            var newY = finalMatrix[0, 1] / finalMatrix[0, 3];
            var newZ = finalMatrix[0, 2] / finalMatrix[0, 3];

            return (newY, newZ);
        }


        private static double[,] MatrixMultiplication(double[,] matrix1, double[,] matrix2)
        {
            var rows1 = matrix1.GetLength(0);
            var cols1 = matrix1.GetLength(1);
            var rows2 = matrix2.GetLength(0);
            var cols2 = matrix2.GetLength(1);

            if (cols1 != rows2)
            {
                throw new ArgumentException(
                    "Кількість стовпців першої матриці повинна дорівнювати кількості рядків другої матриці.");
            }

            var result = new double[rows1, cols2];

            for (var i = 0; i < rows1; i++)
            {
                for (var j = 0; j < cols2; j++)
                {
                    double sum = 0;
                    for (var k = 0; k < cols1; k++)
                    {
                        sum += matrix1[i, k] * matrix2[k, j];
                    }

                    result[i, j] = sum;
                }
            }

            return result;
        }
    }
}