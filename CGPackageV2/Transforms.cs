using System;
using System.Collections.Generic;
using System.Text;

namespace CGPackageV2
{
    public class Matrix3x3
    {
        public double[,] M = new double[3, 3];

        public Matrix3x3(
            double m00, double m01, double m02,
            double m10, double m11, double m12,
            double m20, double m21, double m22)
        {
            M[0, 0] = m00; M[0, 1] = m01; M[0, 2] = m02;
            M[1, 0] = m10; M[1, 1] = m11; M[1, 2] = m12;
            M[2, 0] = m20; M[2, 1] = m21; M[2, 2] = m22;
        }

        public Matrix3x3 Multiply(Matrix3x3 b)
        {
            double[,] r = new double[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    r[i, j] = 0;
                    for (int k = 0; k < 3; k++)
                        r[i, j] += M[i, k] * b.M[k, j];
                }
            return new Matrix3x3(
                r[0,0], r[0,1], r[0,2],
                r[1,0], r[1,1], r[1,2],
                r[2,0], r[2,1], r[2,2]);
        }

        public (double nx, double ny) Apply(double x, double y)
        {
            double nx = M[0, 0] * x + M[0, 1] * y + M[0, 2];
            double ny = M[1, 0] * x + M[1, 1] * y + M[1, 2];
            return (nx, ny);
        }

        public Matrix3x3 Inverse()
        {
            double det =
                M[0,0] * (M[1,1]*M[2,2] - M[1,2]*M[2,1]) -
                M[0,1] * (M[1,0]*M[2,2] - M[1,2]*M[2,0]) +
                M[0,2] * (M[1,0]*M[2,1] - M[1,1]*M[2,0]);

            if (Math.Abs(det) < 1e-10)
                throw new InvalidOperationException("Matrix not invertible.");

            return new Matrix3x3(
                (M[1,1]*M[2,2]-M[1,2]*M[2,1])/det,
                (M[0,2]*M[2,1]-M[0,1]*M[2,2])/det,
                (M[0,1]*M[1,2]-M[0,2]*M[1,1])/det,

                (M[1,2]*M[2,0]-M[1,0]*M[2,2])/det,
                (M[0,0]*M[2,2]-M[0,2]*M[2,0])/det,
                (M[0,2]*M[1,0]-M[0,0]*M[1,2])/det,

                (M[1,0]*M[2,1]-M[1,1]*M[2,0])/det,
                (M[0,1]*M[2,0]-M[0,0]*M[2,1])/det,
                (M[0,0]*M[1,1]-M[0,1]*M[1,0])/det);
        }

        public string ToDisplayString(string label)
        {
            var sb = new StringBuilder();
            sb.AppendLine(label);
            for (int r = 0; r < 3; r++)
            {
                sb.Append("  [ ");
                for (int c = 0; c < 3; c++)
                    sb.Append($"{M[r, c],8:F3}  ");
                sb.AppendLine("]");
            }
            return sb.ToString();
        }
    }

    public class TransformStep
    {
        public double Xin, Yin, Xout, Yout;
        public string Label;
    }

    public static class Transforms
    {
        public static Matrix3x3 Identity() =>
            new Matrix3x3(1,0,0, 0,1,0, 0,0,1);

        public static Matrix3x3 Translation(double tx, double ty) =>
            new Matrix3x3(
                1, 0, tx,
                0, 1, ty,
                0, 0,  1);

        public static Matrix3x3 Rotation(double degrees)
        {
            double r = degrees * Math.PI / 180.0;
            double c = Math.Cos(r), s = Math.Sin(r);
            return new Matrix3x3(
                 c, -s, 0,
                 s,  c, 0,
                 0,  0, 1);
        }

        public static Matrix3x3 Scaling(double sx, double sy) =>
            new Matrix3x3(
                sx,  0, 0,
                 0, sy, 0,
                 0,  0, 1);

        public static Matrix3x3 Reflection(string axis)
        {
            switch (axis.ToLower().Trim())
            {
                case "y":      return new Matrix3x3(-1,0,0,  0, 1,0,  0,0,1);
                case "origin": return new Matrix3x3(-1,0,0,  0,-1,0,  0,0,1);
                default:       return new Matrix3x3( 1,0,0,  0,-1,0,  0,0,1); // x-axis
            }
        }

        public static Matrix3x3 Shearing(double shx, double shy) =>
            new Matrix3x3(
                  1, shx, 0,
                shy,   1, 0,
                  0,   0, 1);

        public static List<TransformStep> ApplyToPolygon(
            Matrix3x3 mat, List<(double x, double y, string label)> pts)
        {
            var result = new List<TransformStep>();
            foreach (var (x, y, lbl) in pts)
            {
                var (nx, ny) = mat.Apply(x, y);
                result.Add(new TransformStep
                {
                    Xin = x, Yin = y,
                    Xout = Math.Round(nx, 3),
                    Yout = Math.Round(ny, 3),
                    Label = lbl
                });
            }
            return result;
        }

        public static List<(double x, double y, string label)> DefaultShape() =>
            new List<(double, double, string)>
            {
                (-60, -40, "P1"),
                ( 60, -40, "P2"),
                (  0,  70, "P3"),
            };
    }
}
