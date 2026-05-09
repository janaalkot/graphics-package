using System;
using System.Collections.Generic;

namespace CGPackageV2
{
    public class PixelPoint
    {
        public int X, Y;
        public string StepLog;
        public PixelPoint(int x, int y, string log = "")
        { X = x; Y = y; StepLog = log; }
    }

    public static class Algorithms
    {
        
        public static List<PixelPoint> LineDDA(int x0, int y0, int xEnd, int yEnd)
        {
            var pixels = new List<PixelPoint>();

            int dx = xEnd - x0;
            int dy = yEnd - y0;
            int steps;

            if (Math.Abs(dx) > Math.Abs(dy))
                steps = Math.Abs(dx);
            else
                steps = Math.Abs(dy);

            float xIncrement = (float)dx / (float)steps;
            float yIncrement = (float)dy / (float)steps;

            float x = x0;
            float y = y0;

            pixels.Add(new PixelPoint(
                (int)Math.Round(x), (int)Math.Round(y),
                $"Start → setPixel({(int)Math.Round(x)}, {(int)Math.Round(y)})  |  x={x:F3} y={y:F3}"));

            for (int k = 0; k < steps; k++)
            {
                x += xIncrement;
                y += yIncrement;

                int px = (int)Math.Round(x);
                int py = (int)Math.Round(y);

                pixels.Add(new PixelPoint(px, py,
                    $"k={k + 1,-4} → setPixel({px,-5}, {py,-5})  |  x={x:F3} y={y:F3}"));
            }

            return pixels;
        }

        public static List<PixelPoint> LineBres(int x0, int y0, int xEnd, int yEnd)
        {
            var pixels = new List<PixelPoint>();

            int dx = Math.Abs(xEnd - x0);
            int dy = Math.Abs(yEnd - y0);

            int x, y;
            int p         = 2 * dy - dx;
            int twoDy     = 2 * dy;
            int twoDyDx   = 2 * (dy - dx);

            if (x0 > xEnd)
            { x = xEnd; y = yEnd; xEnd = x0; }
            else
            { x = x0;  y = y0; }

            pixels.Add(new PixelPoint(x, y,
                $"Start → setPixel({x}, {y})  |  p={p}  2dy={twoDy}  2(dy-dx)={twoDyDx}"));

            while (x < xEnd)
            {
                x++;
                if (p < 0)
                {
                    pixels.Add(new PixelPoint(x, y,
                        $"setPixel({x,-5}, {y,-5})  |  p<0 → p = p+2dy = {p}+{twoDy} = {p + twoDy}"));
                    p += twoDy;
                }
                else
                {
                    y++;
                    pixels.Add(new PixelPoint(x, y,
                        $"setPixel({x,-5}, {y,-5})  |  p≥0 → y++, p = p+2(dy-dx) = {p}+{twoDyDx} = {p + twoDyDx}"));
                    p += twoDyDx;
                }
            }

            return pixels;
        }

        public static List<PixelPoint> CircleMidpoint(int cx, int cy, int r)
        {
            var pixels = new List<PixelPoint>();

            int x = 0;
            int y = r;
            int p = 1 - r;

            Plot8(pixels, cx, cy, x, y, $"Init p={p}");

            while (x < y)
            {
                x++;
                if (p < 0)
                {
                    int newP = p + 2 * x + 1;
                    Plot8(pixels, cx, cy, x, y,
                        $"p<0 → p={p}+2·{x}+1={newP}");
                    p = newP;
                }
                else
                {
                    y--;
                    int newP = p + 2 * (x - y) + 1;
                    Plot8(pixels, cx, cy, x, y,
                        $"p≥0 → y-- → p={p}+2({x}-{y})+1={newP}");
                    p = newP;
                }
            }

            return pixels;
        }

        private static void Plot8(List<PixelPoint> list,
            int cx, int cy, int x, int y, string log)
        {
            // 8symmetry
            string pts = $"8pts (±{x},±{y})(±{y},±{x})";
            list.Add(new PixelPoint(cx + x, cy + y, $"{pts}  {log}"));
            list.Add(new PixelPoint(cx - x, cy + y, ""));
            list.Add(new PixelPoint(cx + x, cy - y, ""));
            list.Add(new PixelPoint(cx - x, cy - y, ""));
            list.Add(new PixelPoint(cx + y, cy + x, ""));
            list.Add(new PixelPoint(cx - y, cy + x, ""));
            list.Add(new PixelPoint(cx + y, cy - x, ""));
            list.Add(new PixelPoint(cx - y, cy - x, ""));
        }

        public static List<PixelPoint> EllipseMidpoint(int cx, int cy, int rx, int ry)
        {
            var pixels = new List<PixelPoint>();

            long rx2 = (long)rx * rx;
            long ry2 = (long)ry * ry;

            double x = 0, y = ry;

            //region1
            double p1 = ry2 - rx2 * ry + 0.25 * rx2;
            Plot4(pixels, cx, cy, (int)Math.Round(x), (int)Math.Round(y),
                $"R1-Init p1={p1:F2}");

            while (2 * ry2 * x < 2 * rx2 * y)
            {
                x++;
                if (p1 < 0)
                {
                    p1 += 2 * ry2 * x + ry2;
                    Plot4(pixels, cx, cy, (int)Math.Round(x), (int)Math.Round(y),
                        $"R1 p1<0 → p1={p1:F1}");
                }
                else
                {
                    y--;
                    p1 += 2 * ry2 * x - 2 * rx2 * y + ry2;
                    Plot4(pixels, cx, cy, (int)Math.Round(x), (int)Math.Round(y),
                        $"R1 p1≥0 → y-- p1={p1:F1}");
                }
            }

            //region2 
            double p2 = ry2 * (x + 0.5) * (x + 0.5)
                      + rx2 * (y - 1)   * (y - 1)
                      - rx2 * ry2;

            Plot4(pixels, cx, cy, (int)Math.Round(x), (int)Math.Round(y),
                $"R2-Init p2={p2:F2}");

            while (y > 0)
            {
                y--;
                if (p2 > 0)
                {
                    p2 -= 2 * rx2 * y + rx2;
                    Plot4(pixels, cx, cy, (int)Math.Round(x), (int)Math.Round(y),
                        $"R2 p2>0 → y-- p2={p2:F1}");
                }
                else
                {
                    x++;
                    p2 += 2 * ry2 * x - 2 * rx2 * y + rx2;
                    Plot4(pixels, cx, cy, (int)Math.Round(x), (int)Math.Round(y),
                        $"R2 p2≤0 → x++ p2={p2:F1}");
                }
            }

            return pixels;
        }

        private static void Plot4(List<PixelPoint> list,
            int cx, int cy, int x, int y, string log)
        {
            string pts = $"4pts (±{x},±{y})";
            list.Add(new PixelPoint(cx + x, cy + y, $"{pts}  {log}"));
            list.Add(new PixelPoint(cx - x, cy + y, ""));
            list.Add(new PixelPoint(cx + x, cy - y, ""));
            list.Add(new PixelPoint(cx - x, cy - y, ""));
        }
    }
}
