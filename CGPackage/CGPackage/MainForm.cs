using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CGPackage
{
    public class MainForm : Form
    {
        // ── UI CONTROLS ───────────────────────────────
        private Panel       _sidebar;
        private CanvasPanel _canvas;
        private RichTextBox _log;
        private Label       _coordLabel;

        // Algo buttons
        private Button _btnDDA, _btnBres, _btnCircle, _btnEllipse;
        private Button _btnTranslate, _btnRotate, _btnScale, _btnReflect, _btnShear;
        private Button _activeBtn;

        // Parameter inputs (up to 4 params)
        private Label[]  _paramLabels  = new Label[4];
        private TextBox[] _paramInputs = new TextBox[4];
        private Panel    _paramPanel;

        private Button _btnDraw, _btnClear, _btnLoadImg;
        private Label  _imgLabel;

        // State
        private string  _currentAlgo = "dda";
        private Bitmap  _uploadedImage = null;

        // ─────────────────────────────────────────────
        public MainForm()
        {
            Text            = "CG Graphics Package";
            Size            = new Size(1100, 680);
            MinimumSize     = new Size(900, 580);
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 9f);
            BackColor       = Color.FromArgb(240, 242, 245);

            BuildUI();
            SelectAlgo("dda", _btnDDA);
        }

        // ─────────────────────────────────────────────
        //  BUILD UI
        // ─────────────────────────────────────────────
        private void BuildUI()
        {
            // ── HEADER ──────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(26, 26, 46) };
            var headerLabel = new Label
            {
                Text = "  CG Graphics Package   —   Line · Circle · Ellipse · 2D Transformations",
                ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            };
            header.Controls.Add(headerLabel);

            // ── MAIN LAYOUT ─────────────────────────
            var main = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
            };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));  // sidebar
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,  100));  // canvas
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270));  // log

            // ── SIDEBAR ─────────────────────────────
            _sidebar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
            };
            _sidebar.Padding = new Padding(0);

            var sideInner = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0),
            };

            sideInner.Controls.Add(SectionLabel("LINE DRAWING"));
            _btnDDA  = AlgoButton("DDA Line",        () => SelectAlgo("dda",  _btnDDA));
            _btnBres = AlgoButton("Bresenham Line",  () => SelectAlgo("bres", _btnBres));
            sideInner.Controls.Add(_btnDDA);
            sideInner.Controls.Add(_btnBres);

            sideInner.Controls.Add(SectionLabel("CURVES"));
            _btnCircle  = AlgoButton("Circle (Midpoint)",  () => SelectAlgo("circle",  _btnCircle));
            _btnEllipse = AlgoButton("Ellipse (Midpoint)", () => SelectAlgo("ellipse", _btnEllipse));
            sideInner.Controls.Add(_btnCircle);
            sideInner.Controls.Add(_btnEllipse);

            sideInner.Controls.Add(SectionLabel("2D TRANSFORMATIONS"));
            _btnTranslate = AlgoButton("Translation", () => SelectAlgo("translate", _btnTranslate));
            _btnRotate    = AlgoButton("Rotation",    () => SelectAlgo("rotate",    _btnRotate));
            _btnScale     = AlgoButton("Scaling",     () => SelectAlgo("scale",     _btnScale));
            _btnReflect   = AlgoButton("Reflection",  () => SelectAlgo("reflect",   _btnReflect));
            _btnShear     = AlgoButton("Shearing",    () => SelectAlgo("shear",     _btnShear));
            sideInner.Controls.Add(_btnTranslate);
            sideInner.Controls.Add(_btnRotate);
            sideInner.Controls.Add(_btnScale);
            sideInner.Controls.Add(_btnReflect);
            sideInner.Controls.Add(_btnShear);

            // Image upload
            sideInner.Controls.Add(SectionLabel("IMAGE (FOR TRANSFORMS)"));
            _btnLoadImg = new Button
            {
                Text = "📁  Load Photo...", Width = 210, Height = 30,
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(245, 245, 255),
                ForeColor = Color.FromArgb(50, 50, 100),
                Margin = new Padding(0), Font = new Font("Segoe UI", 8.5f)
            };
            _btnLoadImg.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 200);
            _btnLoadImg.Click += (s, e) => LoadImage();
            _imgLabel = new Label
            {
                Text = "No image loaded", Width = 210, Height = 18,
                ForeColor = Color.Gray, Font = new Font("Segoe UI", 7.5f),
                Padding = new Padding(4, 0, 0, 0)
            };
            sideInner.Controls.Add(_btnLoadImg);
            sideInner.Controls.Add(_imgLabel);

            // Param area
            sideInner.Controls.Add(SectionLabel("PARAMETERS"));
            _paramPanel = new Panel { Width = 210, Height = 170, BackColor = Color.White };
            BuildParamPanel();
            sideInner.Controls.Add(_paramPanel);

            _btnDraw = new Button
            {
                Text = "▶  DRAW", Width = 210, Height = 34,
                BackColor = Color.FromArgb(26, 26, 46), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Margin = new Padding(0)
            };
            _btnDraw.FlatAppearance.BorderSize = 0;
            _btnDraw.Click += (s, e) => RunAlgo();

            _btnClear = new Button
            {
                Text = "Clear Canvas", Width = 210, Height = 26,
                BackColor = Color.White, ForeColor = Color.FromArgb(180, 60, 60),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f),
                Margin = new Padding(0)
            };
            _btnClear.FlatAppearance.BorderColor = Color.FromArgb(220, 180, 180);
            _btnClear.Click += (s, e) => { _canvas.ClearAndDrawGrid(); AppendLog("Canvas cleared.", Color.Gray); };

            sideInner.Controls.Add(_btnDraw);
            sideInner.Controls.Add(_btnClear);

            _sidebar.Controls.Add(sideInner);

            // ── CANVAS ──────────────────────────────
            var canvasWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(225, 228, 235), Padding = new Padding(8) };
            _canvas = new CanvasPanel { Dock = DockStyle.Fill };
            _canvas.MouseMove += (s, e) =>
            {
                var m = _canvas.ScreenToMath(e.Location);
                _coordLabel.Text = $"x: {m.X}   y: {m.Y}";
            };
            canvasWrap.Controls.Add(_canvas);

            _coordLabel = new Label
            {
                Text = "x: 0   y: 0",
                Dock = DockStyle.Bottom, Height = 20,
                ForeColor = Color.Gray, Font = new Font("Courier New", 8f),
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.FromArgb(225, 228, 235)
            };
            canvasWrap.Controls.Add(_coordLabel);

            // ── LOG ─────────────────────────────────
            var logWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(26, 26, 46), Padding = new Padding(0) };
            var logTitle = new Label
            {
                Text = "  COMPUTATION LOG",
                Dock = DockStyle.Top, Height = 28,
                BackColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.FromArgb(100, 160, 200),
                Font = new Font("Courier New", 8f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _log = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(26, 26, 46),
                ForeColor = Color.FromArgb(180, 220, 200),
                Font = new Font("Courier New", 8f),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = false
            };
            logWrap.Controls.Add(_log);
            logWrap.Controls.Add(logTitle);

            // ── ASSEMBLE ────────────────────────────
            main.Controls.Add(_sidebar,    0, 0);
            main.Controls.Add(canvasWrap,  1, 0);
            main.Controls.Add(logWrap,     2, 0);

            Controls.Add(main);
            Controls.Add(header);
        }

        // ── HELPER: section label ──────────────────
        private Label SectionLabel(string text) => new Label
        {
            Text = text, Width = 210, Height = 24,
            BackColor = Color.FromArgb(232, 234, 240),
            ForeColor = Color.FromArgb(100, 100, 130),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0),
            Margin = new Padding(0)
        };

        // ── HELPER: algo button ────────────────────
        private Button AlgoButton(string text, Action onClick)
        {
            var btn = new Button
            {
                Text = text, Width = 210, Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(40, 40, 60),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Margin = new Padding(0),
                Font = new Font("Segoe UI", 9f)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 255, 255);
            btn.Click += (s, e) => onClick();
            return btn;
        }

        // ─────────────────────────────────────────────
        //  PARAM PANEL
        // ─────────────────────────────────────────────
        private static readonly Dictionary<string, (string[] labels, string[] defaults, string note)> Configs =
            new Dictionary<string, (string[], string[], string)>
            {
                ["dda"]       = (new[]{"x0","y0","x1","y1"},           new[]{"-100","-80","120","100"},  null),
                ["bres"]      = (new[]{"x0","y0","x1","y1"},           new[]{"-120","60","100","-50"},   null),
                ["circle"]    = (new[]{"cx","cy","r"},                  new[]{"0","0","90"},              null),
                ["ellipse"]   = (new[]{"cx","cy","rx","ry"},            new[]{"0","0","130","70"},        null),
                ["translate"] = (new[]{"tx","ty"},                      new[]{"80","50"},                 "Image must be loaded"),
                ["rotate"]    = (new[]{"angle (deg)"},                  new[]{"45"},                     "Image must be loaded"),
                ["scale"]     = (new[]{"sx","sy"},                      new[]{"1.5","1.5"},               "Image must be loaded"),
                ["reflect"]   = (new[]{"axis"},                         new[]{"x"},                      "axis: x / y / origin"),
                ["shear"]     = (new[]{"shx","shy"},                    new[]{"0.4","0"},                 "Image must be loaded"),
            };

        private void BuildParamPanel()
        {
            _paramPanel.Controls.Clear();
            var cfg = Configs[_currentAlgo];
            int n = cfg.labels.Length;

            for (int i = 0; i < 4; i++)
            {
                bool visible = i < n;

                _paramLabels[i] = new Label
                {
                    Text = visible ? cfg.labels[i] : "",
                    Left = 4, Top = 8 + i * 34, Width = 70, Height = 22,
                    ForeColor = Color.FromArgb(90, 90, 110),
                    Font = new Font("Courier New", 8.5f),
                    Visible = visible
                };
                _paramInputs[i] = new TextBox
                {
                    Text = visible ? cfg.defaults[i] : "",
                    Left = 78, Top = 8 + i * 34, Width = 120, Height = 22,
                    Font = new Font("Courier New", 9f),
                    BorderStyle = BorderStyle.FixedSingle,
                    Visible = visible
                };
                _paramPanel.Controls.Add(_paramLabels[i]);
                _paramPanel.Controls.Add(_paramInputs[i]);
            }

            if (cfg.note != null)
            {
                var note = new Label
                {
                    Text = "ℹ " + cfg.note,
                    Left = 4, Top = 8 + n * 34, Width = 200, Height = 30,
                    ForeColor = Color.FromArgb(140, 120, 50),
                    Font = new Font("Segoe UI", 7.5f, FontStyle.Italic)
                };
                _paramPanel.Controls.Add(note);
            }
        }

        // ─────────────────────────────────────────────
        //  SELECT ALGO
        // ─────────────────────────────────────────────
        private void SelectAlgo(string algo, Button btn)
        {
            _currentAlgo = algo;

            if (_activeBtn != null)
            {
                _activeBtn.BackColor = Color.White;
                _activeBtn.ForeColor = Color.FromArgb(40, 40, 60);
                _activeBtn.Font = new Font("Segoe UI", 9f);
            }
            btn.BackColor = Color.FromArgb(26, 26, 46);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _activeBtn = btn;

            BuildParamPanel();
        }

        // ─────────────────────────────────────────────
        //  LOAD IMAGE
        // ─────────────────────────────────────────────
        private void LoadImage()
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "Select an image",
                Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*"
            })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                _uploadedImage?.Dispose();
                _uploadedImage = new Bitmap(dlg.FileName);
                _imgLabel.Text = "✓ " + Path.GetFileName(dlg.FileName);
                _imgLabel.ForeColor = Color.FromArgb(30, 130, 60);
            }
        }

        // ─────────────────────────────────────────────
        //  GET PARAM
        // ─────────────────────────────────────────────
        private float GetF(int i)
        {
            if (i >= _paramInputs.Length || _paramInputs[i] == null || !_paramInputs[i].Visible) return 0;
            return float.TryParse(_paramInputs[i].Text, out float v) ? v : 0;
        }
        private string GetS(int i)
        {
            if (i >= _paramInputs.Length || _paramInputs[i] == null || !_paramInputs[i].Visible) return "";
            return _paramInputs[i].Text.Trim();
        }

        // ─────────────────────────────────────────────
        //  RUN
        // ─────────────────────────────────────────────
        private void RunAlgo()
        {
            _canvas.ClearAndDrawGrid();
            _log.Clear();

            switch (_currentAlgo)
            {
                case "dda":       RunDDA();       break;
                case "bres":      RunBres();      break;
                case "circle":    RunCircle();    break;
                case "ellipse":   RunEllipse();   break;
                case "translate": RunTranslate(); break;
                case "rotate":    RunRotate();    break;
                case "scale":     RunScale();     break;
                case "reflect":   RunReflect();   break;
                case "shear":     RunShear();     break;
            }

            _canvas.Invalidate();
        }

        // ─────────────────────────────────────────────
        //  LINE ALGORITHMS
        // ─────────────────────────────────────────────
        private void RunDDA()
        {
            int x0=(int)GetF(0), y0=(int)GetF(1), x1=(int)GetF(2), y1=(int)GetF(3);
            AppendHead($"DDA Line  ({x0},{y0}) → ({x1},{y1})");

            int dx = x1-x0, dy = y1-y0;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            float xi = (float)dx/steps, yi = (float)dy/steps;

            AppendLog($"  dx={dx}  dy={dy}  steps={steps}", Color.FromArgb(100, 200, 255));
            AppendLog($"  xInc={xi:F4}  yInc={yi:F4}", Color.FromArgb(100, 200, 255));
            AppendLog("", Color.White);

            var pixels = Algorithms.LineDDA(x0, y0, x1, y1);
            int shown = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, Color.FromArgb(30, 100, 220));
                if (shown < 40) AppendLog("  " + p.Log, Color.FromArgb(80, 200, 120));
                else if (shown == 40) AppendLog($"  ... ({pixels.Count - 40} more pixels)", Color.FromArgb(80, 80, 100));
                shown++;
            }
            AppendLog($"\n▶ Total pixels: {pixels.Count}", Color.Yellow);
        }

        private void RunBres()
        {
            int x0=(int)GetF(0), y0=(int)GetF(1), x1=(int)GetF(2), y1=(int)GetF(3);
            AppendHead($"Bresenham Line  ({x0},{y0}) → ({x1},{y1})");

            int dx = Math.Abs(x1-x0), dy = Math.Abs(y1-y0);
            AppendLog($"  |dx|={dx}  |dy|={dy}  p0={2*dy-dx}", Color.FromArgb(100, 200, 255));
            AppendLog("", Color.White);

            var pixels = Algorithms.LineBres(x0, y0, x1, y1);
            int shown = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, Color.FromArgb(220, 80, 30));
                if (shown < 40) AppendLog("  " + p.Log, Color.FromArgb(80, 200, 120));
                else if (shown == 40) AppendLog($"  ... ({pixels.Count - 40} more)", Color.FromArgb(80, 80, 100));
                shown++;
            }
            AppendLog($"\n▶ Total pixels: {pixels.Count}", Color.Yellow);
        }

        // ─────────────────────────────────────────────
        //  CURVES
        // ─────────────────────────────────────────────
        private void RunCircle()
        {
            int cx=(int)GetF(0), cy=(int)GetF(1), r=(int)GetF(2);
            AppendHead($"Circle  center=({cx},{cy})  r={r}");
            AppendLog($"  p0 = 1 - r = {1-r}", Color.FromArgb(100,200,255));
            AppendLog("", Color.White);

            var pixels = Algorithms.CircleMidpoint(cx, cy, r);
            int shown = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, Color.FromArgb(40, 160, 80));
                if (shown < 50) AppendLog("  " + p.Log, Color.FromArgb(80, 200, 120));
                else if (shown == 50) AppendLog($"  ... ({pixels.Count - 50} more)", Color.FromArgb(80,80,100));
                shown++;
            }
            AppendLog($"\n▶ Total pixels: {pixels.Count}", Color.Yellow);
        }

        private void RunEllipse()
        {
            int cx=(int)GetF(0), cy=(int)GetF(1), rx=(int)GetF(2), ry=(int)GetF(3);
            AppendHead($"Ellipse  center=({cx},{cy})  rx={rx}  ry={ry}");
            AppendLog($"  rx²={rx*rx}  ry²={ry*ry}", Color.FromArgb(100,200,255));
            AppendLog("", Color.White);

            var pixels = Algorithms.EllipseMidpoint(cx, cy, rx, ry);
            int shown = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, Color.FromArgb(140, 60, 200));
                if (shown < 50) AppendLog("  " + p.Log, Color.FromArgb(80,200,120));
                else if (shown == 50) AppendLog($"  ... ({pixels.Count-50} more)", Color.FromArgb(80,80,100));
                shown++;
            }
            AppendLog($"\n▶ Total pixels: {pixels.Count}", Color.Yellow);
        }

        // ─────────────────────────────────────────────
        //  TRANSFORMATIONS
        // ─────────────────────────────────────────────
        private bool EnsureImage()
        {
            if (_uploadedImage != null) return true;
            AppendLog("⚠  No image loaded. Click 'Load Photo...' first.", Color.FromArgb(255, 160, 60));
            return false;
        }

        private void ApplyAndDraw(double[,] mat, string head, string extraLog = null)
        {
            AppendHead(head);
            AppendLog(Transforms.MatrixToString(mat, "Matrix"), Color.FromArgb(180, 140, 255));
            if (extraLog != null) AppendLog(extraLog, Color.FromArgb(100, 200, 255));
            if (!EnsureImage()) return;

            // Draw original faded
            var ghost = new Bitmap(_uploadedImage, 200, 200);
            _canvas.DrawBitmapAtOrigin(ghost, 0.25f);

            // Draw transformed
            string log;
            var result = Transforms.ApplyTransformToBitmap(ghost, mat, out log);
            _canvas.DrawBitmapAtOrigin(result);
            AppendLog("\n" + log, Color.Yellow);
            _canvas.Invalidate();

            ghost.Dispose();
            result.Dispose();
        }

        private void RunTranslate()
        {
            float tx=GetF(0), ty=GetF(1);
            var mat = Transforms.TranslationMatrix(tx, ty);
            ApplyAndDraw(mat, $"Translation  tx={tx}  ty={ty}",
                $"  x' = x + {tx}\n  y' = y + {ty}");
        }

        private void RunRotate()
        {
            float deg = GetF(0);
            double rad = deg * Math.PI / 180.0;
            var mat = Transforms.RotationMatrix(deg);
            ApplyAndDraw(mat, $"Rotation  {deg}°",
                $"  cos({deg}°) = {Math.Cos(rad):F4}\n  sin({deg}°) = {Math.Sin(rad):F4}\n  x' = x·cos - y·sin\n  y' = x·sin + y·cos");
        }

        private void RunScale()
        {
            float sx=GetF(0), sy=GetF(1);
            var mat = Transforms.ScalingMatrix(sx, sy);
            ApplyAndDraw(mat, $"Scaling  sx={sx}  sy={sy}",
                $"  x' = {sx}·x\n  y' = {sy}·y");
        }

        private void RunReflect()
        {
            string axis = GetS(0);
            var mat = Transforms.ReflectionMatrix(axis);
            ApplyAndDraw(mat, $"Reflection  axis={axis}");
        }

        private void RunShear()
        {
            float shx=GetF(0), shy=GetF(1);
            var mat = Transforms.ShearingMatrix(shx, shy);
            ApplyAndDraw(mat, $"Shearing  shx={shx}  shy={shy}",
                $"  x' = x + {shx}·y\n  y' = {shy}·x + y");
        }

        // ─────────────────────────────────────────────
        //  LOG HELPERS
        // ─────────────────────────────────────────────
        private void AppendHead(string text)
        {
            _log.SelectionColor = Color.FromArgb(100, 200, 255);
            _log.SelectionFont  = new Font("Courier New", 8.5f, FontStyle.Bold);
            _log.AppendText("━━━ " + text + " ━━━\n");
            _log.SelectionFont  = new Font("Courier New", 8f);
        }

        private void AppendLog(string text, Color color)
        {
            _log.SelectionColor = color;
            _log.AppendText(text + "\n");
            _log.ScrollToCaret();
        }
    }
}
