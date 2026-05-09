using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace CGPackageV2
{
    public class CanvasPanel : Panel
    {
        private Bitmap _buf;

        public int CX => Width  / 2;
        public int CY => Height / 2;

        private static readonly Color COLOR_BG   = Color.FromArgb(255, 255, 255);
        private static readonly Color COLOR_GRID = Color.FromArgb(228, 228, 238);
        private static readonly Color COLOR_AXIS = Color.FromArgb(150, 150, 180);
        private static readonly Color COLOR_TICK = Color.FromArgb(170, 170, 195);

        public CanvasPanel()
        {
            DoubleBuffered = true;
            BackColor      = Color.White;
            ResizeRedraw   = true;
        }

        protected override void OnHandleCreated(EventArgs e)
        { base.OnHandleCreated(e); RebuildBuffer(); }

        protected override void OnResize(EventArgs e)
        { base.OnResize(e); RebuildBuffer(); }

        private void RebuildBuffer()
        {
            if (Width <= 0 || Height <= 0) return;
            _buf?.Dispose();
            _buf = new Bitmap(Width, Height, PixelFormat.Format32bppArgb);
            DrawGrid();
        }

        private void RawSetPixel(int sx, int sy, Color c)
        {
            if (sx >= 0 && sy >= 0 && sx < Width && sy < Height)
                _buf.SetPixel(sx, sy, c);
        }

        private const int Scale = 250;

    public void SetPixel(int mx, int my, Color color)  
    {
        int sx = CX + mx;
        int sy = CY - my;
        RawSetPixel(sx,     sy,     color);
        RawSetPixel(sx + 1, sy,     color);
        RawSetPixel(sx,     sy + 1, color);
        RawSetPixel(sx + 1, sy + 1, color);
    }

    public void SetPixelUnit(double ux, double uy, Color color)
    {
        SetPixel((int)Math.Round(ux * Scale), (int)Math.Round(uy * Scale), color);
    }

        public void ClearCanvas() { DrawGrid(); Invalidate(); }

        private void DrawGrid()
        {
            if (_buf == null) return;

            for (int sy = 0; sy < Height; sy++)
                for (int sx = 0; sx < Width; sx++)
                    _buf.SetPixel(sx, sy, COLOR_BG);

            for (int gx = 0; gx < Width; gx += 20)
                for (int sy = 0; sy < Height; sy++)
                    RawSetPixel(gx, sy, COLOR_GRID);

            for (int gy = 0; gy < Height; gy += 20)
                for (int sx = 0; sx < Width; sx++)
                    RawSetPixel(sx, gy, COLOR_GRID);

            for (int sx = 0; sx < Width; sx++)
            {
                RawSetPixel(sx, CY,     COLOR_AXIS);
                RawSetPixel(sx, CY + 1, COLOR_AXIS);
            }

            for (int sy = 0; sy < Height; sy++)
            {
                RawSetPixel(CX,     sy, COLOR_AXIS);
                RawSetPixel(CX + 1, sy, COLOR_AXIS);
            }

            for (int i = -10; i <= 10; i++)
            {
                 if (i == 0) continue;

                int tx = CX + i * Scale / 10;
                if (tx > 0 && tx < Width - 1)
                    for (int d = -3; d <= 3; d++)
                        RawSetPixel(tx, CY + d, COLOR_AXIS);

                 int ty = CY - i * Scale / 10;
                if (ty > 0 && ty < Height - 1)
                {
                    for (int d = -3; d <= 3; d++)
                        RawSetPixel(CX + d, ty, COLOR_AXIS);
                }
            }

        for (int i = -10; i <= 10; i++)
            {
                if (i == 0) continue;
                int tx = CX + i * Scale / 10;
                if (tx > 12 && tx < Width - 12)
                    DrawText((i / 10.0).ToString("F1"), tx - 8, CY + 5, COLOR_TICK);
                int ty = CY - i * Scale / 10;
                if (ty > 8 && ty < Height - 8)
                    DrawText((i / 10.0).ToString("F1"), CX + 4, ty - 4, COLOR_TICK);
            }
            DrawText("0", CX + 4, CY + 5, COLOR_TICK);
        }

        private static readonly int[][] _font = new int[][]
{
    new int[]{ 0x0E, 0x11, 0x13, 0x15, 0x19, 0x11, 0x0E },
    new int[]{ 0x04, 0x0C, 0x04, 0x04, 0x04, 0x04, 0x0E },
    new int[]{ 0x0E, 0x11, 0x01, 0x02, 0x04, 0x08, 0x1F },
    new int[]{ 0x1F, 0x02, 0x04, 0x02, 0x01, 0x11, 0x0E },
    new int[]{ 0x02, 0x06, 0x0A, 0x12, 0x1F, 0x02, 0x02 },
    new int[]{ 0x1F, 0x10, 0x1E, 0x01, 0x01, 0x11, 0x0E },
    new int[]{ 0x06, 0x08, 0x10, 0x1E, 0x11, 0x11, 0x0E },
    new int[]{ 0x1F, 0x01, 0x02, 0x04, 0x08, 0x08, 0x08 },
    new int[]{ 0x0E, 0x11, 0x11, 0x0E, 0x11, 0x11, 0x0E },
    new int[]{ 0x0E, 0x11, 0x11, 0x0F, 0x01, 0x02, 0x0C }, 
    new int[]{ 0x00, 0x00, 0x00, 0x1F, 0x00, 0x00, 0x00 },
    new int[]{ 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x04 },
};

        private static int FontIndex(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c == '-') return 10;
            if (c == '.') return 11;
            return -1;
        }

        private void DrawText(string text, int sx, int sy, Color color)
        {
            int cx = sx;
            foreach (char ch in text)
            {
                int gi = FontIndex(ch);
                if (gi < 0 || gi >= _font.Length) { cx += 4; continue; }
                int[] glyph = _font[gi];
                for (int row = 0; row < 7; row++)
                {
                    int bits = glyph[row];
                    for (int col = 0; col < 5; col++)
                        if ((bits & (0x10 >> col)) != 0)
                            RawSetPixel(cx + col, sy + row, color);
                }
                cx += 6;
            }
        }

        public void DrawPixels(List<PixelPoint> pts, Color color)
        {
            foreach (var p in pts)
                SetPixel(p.X, p.Y, color);
            Invalidate();
        }

        public void DrawPolygon(List<(int x, int y)> pts, Color color)
        {
            for (int i = 0; i < pts.Count; i++)
            {
                var a = pts[i];
                var b = pts[(i + 1) % pts.Count];
                BresenhamLine(a.x, a.y, b.x, b.y, color);
            }
            Invalidate();
        }

        private void BresenhamLine(int x0, int y0, int x1, int y1, Color color)
        {
            int dx  = Math.Abs(x1 - x0), dy = Math.Abs(y1 - y0);
            int sx  = x0 < x1 ? 1 : -1,  sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;
            int x = x0, y = y0;
            while (true)
            {
                SetPixel(x, y, color);
                if (x == x1 && y == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x += sx; }
                if (e2 <  dx) { err += dx; y += sy; }
            }
        }

        public void DrawDot(int mx, int my, Color color, int r = 4)
        {
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                    if (dx * dx + dy * dy <= r * r)
                        SetPixel(mx + dx, my + dy, color);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (_buf != null)
                e.Graphics.DrawImage(_buf, 0, 0);
        }

        public Point ScreenToMath(Point p) =>
            new Point(p.X - CX, CY - p.Y);
    }
}
