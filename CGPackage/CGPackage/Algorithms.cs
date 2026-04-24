using System;
using System.Collections.Generic;
using System.Drawing;

namespace CGPackage
{
    // Holds a pixel coordinate and optional log message
    public class PixelStep
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Log { get; set; }
    }

    public static class Algorithms
    {
        // ─────────────────────────────────────────────
        //  DDA LINE
        // ─────────────────────────────────────────────
        public static List<PixelStep> LineDDA(int x0, int y0, int xEnd, int yEnd)
        {
            var steps = new List<PixelStep>();

            int dx = xEnd - x0;
            int dy = yEnd - y0;
            int numSteps = Math.Max(Math.Abs(dx), Math.Abs(dy));

            float xIncrement = (float)dx / numSteps;
            float yIncrement = (float)dy / numSteps;

            float x = x0;
            float y = y0;

            steps.Add(new PixelStep
            {
                X = (int)Math.Round(x),
                Y = (int)Math.Round(y),
                Log = $"[Start]  setPixel({(int)Math.Round(x)}, {(int)Math.Round(y)})"
            });

            for (int k = 0; k < numSteps; k++)
            {
                x += xIncrement;
                y += yIncrement;

                int px = (int)Math.Round(x);
                int py = (int)Math.Round(y);

                steps.Add(new PixelStep
                {
                    X = px,
                    Y = py,
                    Log = $"k={k + 1,-4}  x={x:F3,-8}  y={y:F3,-8}  setPixel({px}, {py})"
                });
            }

            return steps;
        }

        // ─────────────────────────────────────────────
        //  BRESENHAM LINE
        // ─────────────────────────────────────────────
        public static List<PixelStep> LineBres(int x0, int y0, int xEnd, int yEnd)
        {
            var steps = new List<PixelStep>();

            int dx = Math.Abs(xEnd - x0);
            int dy = Math.Abs(yEnd - y0);
            int sx = x0 < xEnd ? 1 : -1;
            int sy = y0 < yEnd ? 1 : -1;

            int p = 2 * dy - dx;
            int twoDy = 2 * dy;
            int twoDyMinusDx = 2 * (dy - dx);

            int x = x0, y = y0;

            steps.Add(new PixelStep
            {
                X = x, Y = y,
                Log = $"[Start]  setPixel({x}, {y})  p={p}"
            });

            while (x != xEnd || y != yEnd)
            {
                int e2 = 2 * (dy - dx); // reuse general form
                // General Bresenham for any octant
                int err = dx - dy;
                // Use full general Bresenham below
                break;
            }

            // General Bresenham (all octants)
            int ex = x0, ey = y0;
            int error = dx - dy;
            steps.Clear();
            steps.Add(new PixelStep { X = ex, Y = ey, Log = $"[Start]  setPixel({ex}, {ey})  err={error}  |dx|={dx} |dy|={dy}" });

            while (true)
            {
                if (ex == xEnd && ey == yEnd) break;
                int e2 = 2 * error;
                if (e2 > -dy) { error -= dy; ex += sx; }
                if (e2 <  dx) { error += dx; ey += sy; }

                steps.Add(new PixelStep
                {
                    X = ex, Y = ey,
                    Log = $"setPixel({ex,-5}, {ey,-5})  err={error}"
                });
            }

            return steps;
        }

        // ─────────────────────────────────────────────
        //  CIRCLE — MIDPOINT ALGORITHM
        // ─────────────────────────────────────────────
        public static List<PixelStep> CircleMidpoint(int cx, int cy, int r)
        {
            var steps = new List<PixelStep>();

            int x = 0;
            int y = r;
            int p = 1 - r;

            Plot8Circle(steps, cx, cy, x, y, $"p={p}");

            while (x < y)
            {
                x++;
                if (p < 0)
                    p += 2 * x + 1;
                else
                {
                    y--;
                    p += 2 * (x - y) + 1;
                }
                Plot8Circle(steps, cx, cy, x, y, $"p={p}");
            }

            return steps;
        }

        private static void Plot8Circle(List<PixelStep> steps, int cx, int cy, int x, int y, string logExtra)
        {
            int[][] pts = {
                new[]{cx+x, cy+y}, new[]{cx-x, cy+y},
                new[]{cx+x, cy-y}, new[]{cx-x, cy-y},
                new[]{cx+y, cy+x}, new[]{cx-y, cy+x},
                new[]{cx+y, cy-x}, new[]{cx-y, cy-x}
            };

            foreach (var pt in pts)
                steps.Add(new PixelStep { X = pt[0], Y = pt[1], Log = $"setPixel({pt[0],-5}, {pt[1],-5})  {logExtra}" });
        }

        // ─────────────────────────────────────────────
        //  ELLIPSE — MIDPOINT ALGORITHM
        // ─────────────────────────────────────────────
        public static List<PixelStep> EllipseMidpoint(int cx, int cy, int rx, int ry)
        {
            var steps = new List<PixelStep>();

            long rx2 = (long)rx * rx;
            long ry2 = (long)ry * ry;

            double x = 0, y = ry;

            // Region 1
            double p1 = ry2 - rx2 * ry + 0.25 * rx2;
            Plot4Ellipse(steps, cx, cy, (int)Math.Round(x), (int)Math.Round(y), $"R1 p={p1:F1}");

            while (2 * ry2 * x < 2 * rx2 * y)
            {
                x++;
                if (p1 < 0)
                    p1 += 2 * ry2 * x + ry2;
                else
                {
                    y--;
                    p1 += 2 * ry2 * x - 2 * rx2 * y + ry2;
                }
                Plot4Ellipse(steps, cx, cy, (int)Math.Round(x), (int)Math.Round(y), $"R1 p={p1:F1}");
            }

            // Region 2
            double p2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2;
            while (y >= 0)
            {
                Plot4Ellipse(steps, cx, cy, (int)Math.Round(x), (int)Math.Round(y), $"R2 p={p2:F1}");
                y--;
                if (p2 > 0)
                    p2 -= 2 * rx2 * y + rx2;
                else
                {
                    x++;
                    p2 += 2 * ry2 * x - 2 * rx2 * y + rx2;
                }
            }

            return steps;
        }

        private static void Plot4Ellipse(List<PixelStep> steps, int cx, int cy, int x, int y, string logExtra)
        {
            int[][] pts = {
                new[]{cx+x, cy+y}, new[]{cx-x, cy+y},
                new[]{cx+x, cy-y}, new[]{cx-x, cy-y}
            };
            foreach (var pt in pts)
                steps.Add(new PixelStep { X = pt[0], Y = pt[1], Log = $"setPixel({pt[0],-5}, {pt[1],-5})  {logExtra}" });
        }
    }
}
