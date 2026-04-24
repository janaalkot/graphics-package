using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;

namespace CGPackage
{
    public static class Transforms
    {
        // ─────────────────────────────────────────────
        //  Apply 3×3 homogeneous matrix to a point
        // ─────────────────────────────────────────────
        public static PointF ApplyMatrix(double[,] m, float x, float y)
        {
            float nx = (float)(m[0, 0] * x + m[0, 1] * y + m[0, 2]);
            float ny = (float)(m[1, 0] * x + m[1, 1] * y + m[1, 2]);
            return new PointF(nx, ny);
        }

        // ─────────────────────────────────────────────
        //  TRANSLATION  T(tx, ty)
        // ─────────────────────────────────────────────
        public static double[,] TranslationMatrix(float tx, float ty)
        {
            return new double[,]
            {
                { 1, 0, tx },
                { 0, 1, ty },
                { 0, 0,  1 }
            };
        }

        // ─────────────────────────────────────────────
        //  ROTATION  R(θ)  — CCW about origin
        // ─────────────────────────────────────────────
        public static double[,] RotationMatrix(double degrees)
        {
            double rad = degrees * Math.PI / 180.0;
            double c = Math.Cos(rad);
            double s = Math.Sin(rad);
            return new double[,]
            {
                {  c, -s, 0 },
                {  s,  c, 0 },
                {  0,  0, 1 }
            };
        }

        // ─────────────────────────────────────────────
        //  SCALING  S(sx, sy)
        // ─────────────────────────────────────────────
        public static double[,] ScalingMatrix(float sx, float sy)
        {
            return new double[,]
            {
                { sx,  0, 0 },
                {  0, sy, 0 },
                {  0,  0, 1 }
            };
        }

        // ─────────────────────────────────────────────
        //  REFLECTION
        //  axis: "x"  "y"  "origin"
        // ─────────────────────────────────────────────
        public static double[,] ReflectionMatrix(string axis)
        {
            switch (axis.ToLower().Trim())
            {
                case "y":
                    return new double[,] { { -1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
                case "origin":
                    return new double[,] { { -1, 0, 0 }, { 0, -1, 0 }, { 0, 0, 1 } };
                default: // x-axis
                    return new double[,] { { 1, 0, 0 }, { 0, -1, 0 }, { 0, 0, 1 } };
            }
        }

        // ─────────────────────────────────────────────
        //  SHEARING  SH(shx, shy)
        // ─────────────────────────────────────────────
        public static double[,] ShearingMatrix(float shx, float shy)
        {
            return new double[,]
            {
                {   1, shx, 0 },
                { shy,   1, 0 },
                {   0,   0, 1 }
            };
        }

        // ─────────────────────────────────────────────
        //  3×3 MATRIX INVERSE  (for inverse mapping)
        // ─────────────────────────────────────────────
        public static double[,] Inverse3x3(double[,] m)
        {
            double det = m[0, 0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1])
                       - m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0])
                       + m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);

            if (Math.Abs(det) < 1e-10)
                throw new InvalidOperationException("Matrix is not invertible.");

            return new double[,]
            {
                {
                    (m[1,1]*m[2,2]-m[1,2]*m[2,1])/det,
                    (m[0,2]*m[2,1]-m[0,1]*m[2,2])/det,
                    (m[0,1]*m[1,2]-m[0,2]*m[1,1])/det
                },
                {
                    (m[1,2]*m[2,0]-m[1,0]*m[2,2])/det,
                    (m[0,0]*m[2,2]-m[0,2]*m[2,0])/det,
                    (m[0,2]*m[1,0]-m[0,0]*m[1,2])/det
                },
                {
                    (m[1,0]*m[2,1]-m[1,1]*m[2,0])/det,
                    (m[0,1]*m[2,0]-m[0,0]*m[2,1])/det,
                    (m[0,0]*m[1,1]-m[0,1]*m[1,0])/det
                }
            };
        }

        // ─────────────────────────────────────────────
        //  FORMAT MATRIX AS STRING FOR LOG
        // ─────────────────────────────────────────────
        public static string MatrixToString(double[,] m, string label)
        {
            var sb = new StringBuilder();
            sb.AppendLine(label + ":");
            for (int r = 0; r < 3; r++)
            {
                sb.Append("  [ ");
                for (int c = 0; c < 3; c++)
                    sb.Append($"{m[r, c],8:F4}  ");
                sb.AppendLine("]");
            }
            return sb.ToString();
        }

        // ─────────────────────────────────────────────
        //  APPLY TRANSFORM TO BITMAP (inverse mapping)
        //  Returns a new Bitmap with the transformation applied.
        //  Also draws a faded original behind it.
        // ─────────────────────────────────────────────
        public static Bitmap ApplyTransformToBitmap(Bitmap src, double[,] mat, out string log)
        {
            double[,] inv = Inverse3x3(mat);
            int sw = src.Width, sh = src.Height;

            // We work in math coords: origin = center of src image
            Bitmap dst = new Bitmap(sw, sh, PixelFormat.Format32bppArgb);

            // Lock both bitmaps for fast pixel access
            BitmapData srcData = src.LockBits(
                new Rectangle(0, 0, sw, sh),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb);

            BitmapData dstData = dst.LockBits(
                new Rectangle(0, 0, sw, sh),
                ImageLockMode.WriteOnly,
                PixelFormat.Format32bppArgb);

            int pixelsDrawn = 0;

            unsafe
            {
                byte* srcPtr = (byte*)srcData.Scan0;
                byte* dstPtr = (byte*)dstData.Scan0;
                int stride = srcData.Stride;

                int hw = sw / 2, hh = sh / 2;

                for (int dy = 0; dy < sh; dy++)
                {
                    for (int dx = 0; dx < sw; dx++)
                    {
                        // Destination in math coords (Y up)
                        float mx = dx - hw;
                        float my = hh - dy;

                        // Inverse-map to source math coords
                        float sx = (float)(inv[0, 0] * mx + inv[0, 1] * my + inv[0, 2]);
                        float sy = (float)(inv[1, 0] * mx + inv[1, 1] * my + inv[1, 2]);

                        // Convert source math → pixel
                        int spx = (int)Math.Round(sx + hw);
                        int spy = (int)Math.Round(hh - sy);

                        if (spx >= 0 && spx < sw && spy >= 0 && spy < sh)
                        {
                            int srcIdx = spy * stride + spx * 4;
                            int dstIdx = dy  * stride + dx  * 4;

                            dstPtr[dstIdx + 0] = srcPtr[srcIdx + 0]; // B
                            dstPtr[dstIdx + 1] = srcPtr[srcIdx + 1]; // G
                            dstPtr[dstIdx + 2] = srcPtr[srcIdx + 2]; // R
                            dstPtr[dstIdx + 3] = srcPtr[srcIdx + 3]; // A
                            pixelsDrawn++;
                        }
                    }
                }
            }

            src.UnlockBits(srcData);
            dst.UnlockBits(dstData);

            var sb = new StringBuilder();
            sb.AppendLine($"Pixels mapped: {pixelsDrawn}");
            log = sb.ToString();

            return dst;
        }
    }
}
