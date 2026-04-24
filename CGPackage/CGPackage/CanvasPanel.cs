using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CGPackage
{
    /// <summary>
    /// Custom Panel that draws a coordinate grid and exposes
    /// math-coordinate pixel plotting (origin at centre, Y-up).
    /// </summary>
    public class CanvasPanel : Panel
    {
        private Bitmap _buffer;
        private Graphics _bufG;

        public int CX => Width  / 2;
        public int CY => Height / 2;

        public CanvasPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            InitBuffer();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            InitBuffer();
        }

        private void InitBuffer()
        {
            if (Width <= 0 || Height <= 0) return;
            _buffer?.Dispose();
            _bufG?.Dispose();
            _buffer = new Bitmap(Width, Height);
            _bufG = Graphics.FromImage(_buffer);
            DrawGrid(_bufG);
        }

        // ── GRID ──────────────────────────────────────
        public void ClearAndDrawGrid()
        {
            if (_bufG == null) return;
            DrawGrid(_bufG);
            Invalidate();
        }

        private void DrawGrid(Graphics g)
        {
            g.Clear(Color.White);

            using (var gridPen  = new Pen(Color.FromArgb(220, 220, 235), 1))
            using (var axisPen  = new Pen(Color.FromArgb(160, 160, 180), 1))
            using (var font     = new Font("Courier New", 7))
            using (var brush    = new SolidBrush(Color.FromArgb(160, 160, 180)))
            {
                // Grid lines every 20px
                for (int x = 0; x <= Width;  x += 20) g.DrawLine(gridPen, x, 0, x, Height);
                for (int y = 0; y <= Height; y += 20) g.DrawLine(gridPen, 0, y, Width, y);

                // Axes
                g.DrawLine(axisPen, 0, CY, Width, CY);
                g.DrawLine(axisPen, CX, 0, CX, Height);

                // Tick labels every 40px
                for (int i = -600; i <= 600; i += 40)
                {
                    if (i == 0) continue;
                    // X axis labels
                    int sx = CX + i, sy = CY;
                    if (sx > 5 && sx < Width - 5)
                        g.DrawString(i.ToString(), font, brush, sx - 8, sy + 3);
                    // Y axis labels
                    int ax = CX, ay = CY - i;
                    if (ay > 5 && ay < Height - 5)
                        g.DrawString(i.ToString(), font, brush, ax + 3, ay - 6);
                }
                g.DrawString("0", font, brush, CX + 3, CY + 3);
            }
        }

        // ── PIXEL ─────────────────────────────────────
        /// <summary>Plot one 2×2 pixel at math coord (x,y).</summary>
        public void SetPixel(int x, int y, Color color)
        {
            if (_bufG == null) return;
            int sx = CX + x;
            int sy = CY - y;
            if (sx < 0 || sy < 0 || sx >= Width || sy >= Height) return;
            using (var b = new SolidBrush(color))
                _bufG.FillRectangle(b, sx, sy, 2, 2);
        }

        // ── DRAW BITMAP (for transforms) ──────────────
        /// <summary>Blit a bitmap so its centre aligns with the math origin.</summary>
        public void DrawBitmapAtOrigin(Bitmap bmp, float alpha = 1f)
        {
            if (_bufG == null || bmp == null) return;
            int sx = CX - bmp.Width  / 2;
            int sy = CY - bmp.Height / 2;

            if (Math.Abs(alpha - 1f) < 0.01f)
            {
                _bufG.DrawImage(bmp, sx, sy);
            }
            else
            {
                // Draw with opacity using ColorMatrix
                var cm = new System.Drawing.Imaging.ColorMatrix();
                cm.Matrix33 = alpha;
                var ia = new System.Drawing.Imaging.ImageAttributes();
                ia.SetColorMatrix(cm);
                _bufG.DrawImage(bmp,
                    new Rectangle(sx, sy, bmp.Width, bmp.Height),
                    0, 0, bmp.Width, bmp.Height,
                    GraphicsUnit.Pixel, ia);
            }
        }

        // ── PAINT ─────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            if (_buffer != null)
                e.Graphics.DrawImage(_buffer, 0, 0);
        }

        // ── COORD CONVERSION ──────────────────────────
        public Point ScreenToMath(Point screen)
            => new Point(screen.X - CX, CY - screen.Y);
    }
}
