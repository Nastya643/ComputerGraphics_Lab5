using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using Lab5.Configure;

namespace Lab5.Transformations
{
    public static class Rotation
    {
        public static void DoRotation(Chart projectChart, double rotationAngleX, double rotationAngleY,
            double rotationAngleZ)
        {
            var centerX = ConfigureModel.ReferenceData.Values.Average(point => point.X);
            var centerY = ConfigureModel.ReferenceData.Values.Average(point => point.Y);
            var centerZ = ConfigureModel.ReferenceData.Values.Average(point => point.Z);

            var angleXRad = rotationAngleX * Math.PI / 180;
            var angleYRad = rotationAngleY * Math.PI / 180;
            var angleZRad = rotationAngleZ * Math.PI / 180;

            var rotationMatrixX = new[,]
            {
                { 1, 0, 0 },
                { 0, Math.Cos(angleXRad), -Math.Sin(angleXRad) },
                { 0, Math.Sin(angleXRad), Math.Cos(angleXRad) }
            };

            var rotationMatrixY = new[,]
            {
                { Math.Cos(angleYRad), 0, Math.Sin(angleYRad) },
                { 0, 1, 0 },
                { -Math.Sin(angleYRad), 0, Math.Cos(angleYRad) }
            };

            var rotationMatrixZ = new[,]
            {
                { Math.Cos(angleZRad), -Math.Sin(angleZRad), 0 },
                { Math.Sin(angleZRad), Math.Cos(angleZRad), 0 },
                { 0, 0, 1 }
            };

            foreach (var key in ConfigureModel.ReferenceData.Keys.ToList())
            {
                var point = ConfigureModel.ReferenceData[key];

                var translatedX = point.X - centerX;
                var translatedY = point.Y - centerY;
                var translatedZ = point.Z - centerZ;

                var rotatedX1 = translatedX * rotationMatrixX[0, 0] + translatedY * rotationMatrixX[0, 1] +
                                translatedZ * rotationMatrixX[0, 2];
                var rotatedY1 = translatedX * rotationMatrixX[1, 0] + translatedY * rotationMatrixX[1, 1] +
                                translatedZ * rotationMatrixX[1, 2];
                var rotatedZ1 = translatedX * rotationMatrixX[2, 0] + translatedY * rotationMatrixX[2, 1] +
                                translatedZ * rotationMatrixX[2, 2];

                var rotatedX2 = rotatedX1 * rotationMatrixY[0, 0] + rotatedY1 * rotationMatrixY[0, 1] +
                                rotatedZ1 * rotationMatrixY[0, 2];
                var rotatedY2 = rotatedX1 * rotationMatrixY[1, 0] + rotatedY1 * rotationMatrixY[1, 1] +
                                rotatedZ1 * rotationMatrixY[1, 2];
                var rotatedZ2 = rotatedX1 * rotationMatrixY[2, 0] + rotatedY1 * rotationMatrixY[2, 1] +
                                rotatedZ1 * rotationMatrixY[2, 2];

                var finalX = rotatedX2 * rotationMatrixZ[0, 0] + rotatedY2 * rotationMatrixZ[0, 1] +
                             rotatedZ2 * rotationMatrixZ[0, 2];
                var finalY = rotatedX2 * rotationMatrixZ[1, 0] + rotatedY2 * rotationMatrixZ[1, 1] +
                             rotatedZ2 * rotationMatrixZ[1, 2];
                var finalZ = rotatedX2 * rotationMatrixZ[2, 0] + rotatedY2 * rotationMatrixZ[2, 1] +
                             rotatedZ2 * rotationMatrixZ[2, 2];

                ConfigureModel.ReferenceData[key] = new Point3D
                {
                    X = (float)(finalX + centerX),
                    Y = (float)(finalY + centerY),
                    Z = (float)(finalZ + centerZ)
                };
            }

            ConfigureModel.PaintHome(projectChart);
        }
    }
}