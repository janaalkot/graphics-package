using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CGPackageV2
{
    public class MainForm : Form
    {
        private CanvasPanel  _canvas;
        private RichTextBox  _log;
        private DataGridView _table;
        private Label        _coordLabel;

        private Panel        _sidebar;
        private Button       _activeBtn;
        private Panel        _inputArea;
        private Label[]      _inputLabels = new Label[5];
        private TextBox[]    _inputs      = new TextBox[5];
        private Label        _noteLabel;
        private Button       _btnDraw, _btnClear;

        private string _algo = "dda";

        private readonly List<Button> _algoBtns = new List<Button>();

        static readonly Color C_DARK   = Color.FromArgb(28, 34, 50);
        static readonly Color C_PANEL  = Color.FromArgb(36, 44, 62);
        static readonly Color C_ACCENT = Color.FromArgb(52, 152, 219);
        static readonly Color C_TEXT   = Color.FromArgb(220, 230, 245);
        static readonly Color C_DIM    = Color.FromArgb(110, 125, 150);
        static readonly Color C_GREEN  = Color.FromArgb(46, 204, 113);
        static readonly Color C_ORANGE = Color.FromArgb(230, 126, 34);
        static readonly Color C_PURPLE = Color.FromArgb(155, 89, 182);
        static readonly Color C_RED    = Color.FromArgb(231, 76,  60);
        static readonly Color C_YELLOW = Color.FromArgb(241, 196,  15);

        struct AlgoCfg
        {
            public string[] Labels;
            public string[] Defaults;
            public string   Note;
        }

        static readonly Dictionary<string, AlgoCfg> Configs =
            new Dictionary<string, AlgoCfg>
        {
            ["dda"]  = new AlgoCfg { Labels=new[]{"x0","y0","x1","y1"},    Defaults=new[]{"-0.8","-0.5","0.9","0.7"},  Note="" },
            ["bres"] = new AlgoCfg { Labels=new[]{"x0","y0","x1","y1"},    Defaults=new[]{"-0.7","0.4","0.8","-0.3"},  Note="" },
            ["circ"] = new AlgoCfg { Labels=new[]{"cx","cy","r"},           Defaults=new[]{"0","0","0.8"},              Note="" },
            ["elli"] = new AlgoCfg { Labels=new[]{"cx","cy","rx","ry"},     Defaults=new[]{"0","0","0.9","0.5"},        Note="" },
            ["tran"] = new AlgoCfg { Labels=new[]{"tx","ty"},               Defaults=new[]{"0.4","0.3"},                Note="" },
            ["rota"] = new AlgoCfg { Labels=new[]{"angle°"},                Defaults=new[]{"45"},                      Note="about origin" },
            ["scal"] = new AlgoCfg { Labels=new[]{"sx","sy"},               Defaults=new[]{"1.5","1.5"},                Note="" },
            ["refl"] = new AlgoCfg { Labels=new[]{"axis"},                  Defaults=new[]{"x"},                       Note="x , y , origin" },
            ["shea"] = new AlgoCfg { Labels=new[]{"shx","shy"},             Defaults=new[]{"0.3","0"},                  Note="" },
            };

        public MainForm()
        {
            Text          = "Graphics Package";
            Size          = new Size(1200, 720);
            MinimumSize   = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = C_DARK;
            Font          = new Font("Segoe UI", 9f);
            BuildUI();
            SelectAlgo("dda", _algoBtns[0]);
        }

        void BuildUI()
        {
            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = C_PANEL };
            var hdrLbl = new Label
            {
                Text = "  GRAPHICS PACKAGE",
                ForeColor = C_ACCENT, Font = new Font("Consolas", 12f, FontStyle.Bold),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            };
            hdr.Controls.Add(hdrLbl);

            var outer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1
            };
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));  // sidebar
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,  100));  // canvas+results
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));  // log

            _sidebar = new Panel { Dock = DockStyle.Fill, BackColor = C_PANEL, AutoScroll = true };
            var flow  = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, AutoScroll = true
            };

            flow.Controls.Add(SectionLbl("LINE DRAWING"));
            flow.Controls.Add(MakeBtn("DDA Line",        "dda"));
            flow.Controls.Add(MakeBtn("Bresenham Line",  "bres"));
            flow.Controls.Add(SectionLbl("CURVES"));
            flow.Controls.Add(MakeBtn("Circle",          "circ"));
            flow.Controls.Add(MakeBtn("Ellipse",         "elli"));
            flow.Controls.Add(SectionLbl("2D TRANSFORMATIONS"));
            flow.Controls.Add(MakeBtn("Translation",     "tran"));
            flow.Controls.Add(MakeBtn("Rotation",        "rota"));
            flow.Controls.Add(MakeBtn("Scaling",         "scal"));
            flow.Controls.Add(MakeBtn("Reflection",      "refl"));
            flow.Controls.Add(MakeBtn("Shearing",        "shea"));

            flow.Controls.Add(SectionLbl("PARAMETERS"));
            _inputArea  = new Panel { Width = 200, Height = 200, BackColor = C_PANEL };
            _noteLabel  = new Label { Width = 200, Height = 30, ForeColor = C_YELLOW,
                                      Font = new Font("Segoe UI", 8f, FontStyle.Italic),
                                      Padding = new Padding(4,2,0,0) };
            flow.Controls.Add(_inputArea);
            flow.Controls.Add(_noteLabel);

            _btnDraw = new Button
            {
                Text = "DRAW", Width = 200, Height = 36,
                BackColor = C_ACCENT, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 10f, FontStyle.Bold)
            };
            _btnDraw.FlatAppearance.BorderSize = 0;
            _btnDraw.Click += (s, e) => RunAlgo();

            _btnClear = new Button
            {
                Text = "CLEAR", Width = 200, Height = 26,
                BackColor = C_PANEL, ForeColor = C_DIM,
                FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.5f)
            };
            _btnClear.FlatAppearance.BorderColor = C_DIM;
            _btnClear.Click += (s, e) =>
            {
                _canvas.ClearCanvas();
                _log.Clear();
                _table.Rows.Clear();
            };

            flow.Controls.Add(_btnDraw);
            flow.Controls.Add(_btnClear);
            _sidebar.Controls.Add(flow);

            var centre = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2
            };
            centre.RowStyles.Add(new RowStyle(SizeType.Percent,  65));
            centre.RowStyles.Add(new RowStyle(SizeType.Percent,  35));

            var canvasWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(18, 22, 34), Padding = new Padding(6) };
            _canvas = new CanvasPanel { Dock = DockStyle.Fill };
            _canvas.MouseMove += (s, e) =>
            {
                var m = _canvas.ScreenToMath(e.Location);
                _coordLabel.Text = $"x: {m.X}   y: {m.Y}";
            };
            canvasWrap.Controls.Add(_canvas);

            _coordLabel = new Label
            {
                Dock = DockStyle.Bottom, Height = 20,
                ForeColor = C_DIM, Font = new Font("Consolas", 8f),
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.FromArgb(18, 22, 34)
            };
            canvasWrap.Controls.Add(_coordLabel);

            var tableWrap = new Panel { Dock = DockStyle.Fill, BackColor = C_DARK, Padding = new Padding(6, 0, 6, 6) };
            var tblTitle  = new Label
            {
                Text = "  COMPUTED PIXEL COORDINATES",
                Dock = DockStyle.Top, Height = 26,
                ForeColor = C_ACCENT, Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                BackColor = C_DARK
            };

            _table = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(22, 28, 42),
                GridColor = Color.FromArgb(40, 50, 70),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                Font = new Font("Consolas", 8.5f),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(36, 44, 62),
                    ForeColor = C_ACCENT,
                    Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                    Padding = new Padding(4, 2, 4, 2)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(22, 28, 42),
                    ForeColor = C_TEXT,
                    SelectionBackColor = Color.FromArgb(52, 152, 219, 80),
                    SelectionForeColor = Color.White,
                    Padding = new Padding(4, 1, 4, 1)
                },
                RowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(22, 28, 42)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(28, 36, 54)
                }
            };
            _table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _table.ColumnHeadersHeight = 26;

            tableWrap.Controls.Add(_table);
            tableWrap.Controls.Add(tblTitle);

            centre.Controls.Add(canvasWrap,  0, 0);
            centre.Controls.Add(tableWrap,   0, 1);

            var logWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(14, 18, 28) };
            var logTitle = new Label
            {
                Text = "  STEP-BY-STEP LOG",
                Dock = DockStyle.Top, Height = 26,
                BackColor = Color.FromArgb(20, 26, 40),
                ForeColor = C_ACCENT, Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _log = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(14, 18, 28),
                ForeColor = C_GREEN,
                Font = new Font("Consolas", 8f),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                WordWrap = false,
                ScrollBars = RichTextBoxScrollBars.Both
            };
            logWrap.Controls.Add(_log);
            logWrap.Controls.Add(logTitle);

            outer.Controls.Add(_sidebar, 0, 0);
            outer.Controls.Add(centre,   1, 0);
            outer.Controls.Add(logWrap,  2, 0);

            Controls.Add(outer);
            Controls.Add(hdr);
        }

        Label SectionLbl(string t) => new Label
        {
            Text = t, Width = 200, Height = 24,
            BackColor = Color.FromArgb(22, 28, 44),
            ForeColor = C_DIM, Font = new Font("Consolas", 7.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0), Margin = new Padding(0)
        };

        Button MakeBtn(string text, string algo)
        {
            var btn = new Button
            {
                Text = text, Width = 200, Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = C_PANEL, ForeColor = C_TEXT,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0), Margin = new Padding(0),
                Font = new Font("Segoe UI", 9f)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => SelectAlgo(algo, btn);
            _algoBtns.Add(btn);
            return btn;
        }

        void SelectAlgo(string algo, Button btn)
        {
            _algo = algo;
            foreach (var b in _algoBtns)
            { b.BackColor = C_PANEL; b.ForeColor = C_TEXT; b.Font = new Font("Segoe UI", 9f); }
            btn.BackColor = C_ACCENT;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _activeBtn = btn;
            BuildInputs();
        }

        void BuildInputs()
        {
            _inputArea.Controls.Clear();
            var cfg = Configs[_algo];
            int n   = cfg.Labels.Length;
            _inputArea.Height = 10 + n * 34 + 10;

            for (int i = 0; i < 5; i++)
            {
                _inputLabels[i]?.Dispose();
                _inputs[i]?.Dispose();
            }

            for (int i = 0; i < n; i++)
            {
                _inputLabels[i] = new Label
                {
                    Text = cfg.Labels[i],
                    Left = 4, Top = 8 + i * 34, Width = 55, Height = 24,
                    ForeColor = C_DIM, Font = new Font("Consolas", 8.5f),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                _inputs[i] = new TextBox
                {
                    Text = cfg.Defaults[i],
                    Left = 62, Top = 8 + i * 34, Width = 126, Height = 24,
                    BackColor = Color.FromArgb(22, 28, 44),
                    ForeColor = C_GREEN,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Consolas", 9.5f)
                };
                _inputArea.Controls.Add(_inputLabels[i]);
                _inputArea.Controls.Add(_inputs[i]);
            }

            _noteLabel.Text = cfg.Note;
        }

        float GF(int i)
        {
            if (i >= Configs[_algo].Labels.Length) return 0;
            return float.TryParse(_inputs[i]?.Text, out float v) ? v : 0;
        }
        string GS(int i) => _inputs[i]?.Text.Trim() ?? "";

        void LogHead(string t)
        {
            _log.SelectionColor = C_ACCENT;
            _log.SelectionFont  = new Font("Consolas", 9f, FontStyle.Bold);
            _log.AppendText("══ " + t + " ══\n");
        }
        void LogLine(string t, Color? col = null)
        {
            _log.SelectionColor = col ?? C_GREEN;
            _log.SelectionFont  = new Font("Consolas", 8f);
            _log.AppendText(t + "\n");
            _log.ScrollToCaret();
        }
        void LogMatrix(string t) => LogLine(t, C_PURPLE);
        void LogCalc(string t)   => LogLine(t, Color.FromArgb(100, 200, 255));
        void LogResult(string t) { _log.SelectionColor = C_YELLOW; _log.SelectionFont = new Font("Consolas",8.5f,FontStyle.Bold); _log.AppendText("▶ " + t + "\n"); }

        void SetupLineTable()
        {
            _table.Columns.Clear();
            _table.Rows.Clear();
            _table.Columns.Add("step", "Step");
            _table.Columns.Add("x",    "X (pixel)");
            _table.Columns.Add("y",    "Y (pixel)");
            _table.Columns.Add("info", "Computation");
            _table.Columns[0].Width = 50;
            _table.Columns[1].Width = 75;
            _table.Columns[2].Width = 75;
            _table.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        void SetupCurveTable()
        {
            _table.Columns.Clear();
            _table.Rows.Clear();
            _table.Columns.Add("step", "Step");
            _table.Columns.Add("x",    "X");
            _table.Columns.Add("y",    "Y");
            _table.Columns.Add("info", "Decision Parameter");
            _table.Columns[0].Width = 50;
            _table.Columns[1].Width = 70;
            _table.Columns[2].Width = 70;
            _table.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        void SetupTransformTable()
        {
            _table.Columns.Clear();
            _table.Rows.Clear();
            _table.Columns.Add("pt",   "Point");
            _table.Columns.Add("xin",  "X in");
            _table.Columns.Add("yin",  "Y in");
            _table.Columns.Add("xout", "X out");
            _table.Columns.Add("yout", "Y out");
            foreach (DataGridViewColumn c in _table.Columns) c.Width = 70;
            _table.Columns[0].Width = 55;
        }

        void RunAlgo()
        {
            _canvas.ClearCanvas();
            _log.Clear();
            _table.Rows.Clear();

            switch (_algo)
            {
                case "dda":  RunDDA();       break;
                case "bres": RunBres();      break;
                case "circ": RunCircle();    break;
                case "elli": RunEllipse();   break;
                case "tran": RunTranslate(); break;
                case "rota": RunRotate();    break;
                case "scal": RunScale();     break;
                case "refl": RunReflect();   break;
                case "shea": RunShear();     break;
            }
        }

        void RunDDA()
        {
            int x0=(int)GF(0), y0=(int)GF(1), x1=(int)GF(2), y1=(int)GF(3);
            SetupLineTable();
            LogHead($"DDA LINE  ({x0},{y0}) → ({x1},{y1})");

            int dx = x1-x0, dy = y1-y0;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            float xi = (float)dx/steps, yi = (float)dy/steps;

            LogCalc($"  dx={dx}  dy={dy}  steps={steps}");
            LogCalc($"  xIncrement = dx/steps = {dx}/{steps} = {xi:F4}");
            LogCalc($"  yIncrement = dy/steps = {dy}/{steps} = {yi:F4}");
            LogLine("");

            var pixels = Algorithms.LineDDA(x0, y0, x1, y1);
            int row = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, C_ACCENT);
                if (row < 200)
                    _table.Rows.Add(row, p.X, p.Y, p.StepLog);
                if (!string.IsNullOrEmpty(p.StepLog))
                    LogLine("  " + p.StepLog, C_GREEN);
                row++;
            }
            _canvas.Invalidate();
            LogResult($"Total pixels plotted: {pixels.Count}");
        }

        void RunBres()
        {
            int x0=(int)GF(0), y0=(int)GF(1), x1=(int)GF(2), y1=(int)GF(3);
            SetupLineTable();
            LogHead($"BRESENHAM LINE  ({x0},{y0}) → ({x1},{y1})");

            int dx = Math.Abs(x1-x0), dy = Math.Abs(y1-y0);
            int p0 = 2*dy - dx;
            LogCalc($"  |dx|={dx}  |dy|={dy}");
            LogCalc($"  p0 = 2·dy - dx = 2·{dy} - {dx} = {p0}");
            LogCalc($"  2·dy = {2*dy}   2·(dy-dx) = {2*(dy-dx)}");
            LogLine("");

            var pixels = Algorithms.LineBres(x0, y0, x1, y1);
            int row = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, C_ORANGE);
                if (row < 200)
                    _table.Rows.Add(row, p.X, p.Y, p.StepLog);
                if (!string.IsNullOrEmpty(p.StepLog))
                    LogLine("  " + p.StepLog, C_GREEN);
                row++;
            }
            _canvas.Invalidate();
            LogResult($"Total pixels plotted: {pixels.Count}");
        }

        void RunCircle()
        {
            int cx=(int)GF(0), cy=(int)GF(1), r=(int)GF(2);
            SetupCurveTable();
            LogHead($"CIRCLE  center=({cx},{cy})  r={r}");
            LogCalc($"  p0 = 1 - r = 1 - {r} = {1-r}");
            LogLine("");

            var pixels = Algorithms.CircleMidpoint(cx, cy, r);
            int row = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, C_GREEN);
                if (row < 400)
                    _table.Rows.Add(row, p.X, p.Y, p.StepLog);
                if (!string.IsNullOrEmpty(p.StepLog))
                    LogLine("  " + p.StepLog, C_GREEN);
                row++;
            }
            _canvas.Invalidate();
            LogResult($"Total pixels plotted: {pixels.Count}");
        }

        void RunEllipse()
        {
            int cx=(int)GF(0), cy=(int)GF(1), rx=(int)GF(2), ry=(int)GF(3);
            SetupCurveTable();
            LogHead($"ELLIPSE  center=({cx},{cy})  rx={rx}  ry={ry}");
            LogCalc($"  rx²={rx*rx}  ry²={ry*ry}");
            LogCalc($"  p1 (Region 1) = ry² - rx²·ry + rx²/4 = {ry*ry - (long)rx*rx*ry + 0.25*rx*rx:F2}");
            LogLine("");

            var pixels = Algorithms.EllipseMidpoint(cx, cy, rx, ry);
            int row = 0;
            foreach (var p in pixels)
            {
                _canvas.SetPixel(p.X, p.Y, C_PURPLE);
                if (row < 400)
                    _table.Rows.Add(row, p.X, p.Y, p.StepLog);
                if (!string.IsNullOrEmpty(p.StepLog))
                    LogLine("  " + p.StepLog, C_GREEN);
                row++;
            }
            _canvas.Invalidate();
            LogResult($"Total pixels plotted: {pixels.Count}");
        }

        void RunTransform(Matrix3x3 mat, string title, string extraLog = null)
        {
            SetupTransformTable();
            LogHead(title);
            LogMatrix(mat.ToDisplayString("Matrix:"));
            if (extraLog != null) LogCalc(extraLog);
            LogLine("");

            var shape = Transforms.DefaultShape();
            var steps = Transforms.ApplyToPolygon(mat, shape);

            var origPts = new List<(int, int)>();
            foreach (var s in steps)
            {
                origPts.Add(((int)Math.Round(s.Xin), (int)Math.Round(s.Yin)));
                _canvas.DrawDot((int)Math.Round(s.Xin), (int)Math.Round(s.Yin),
                    Color.FromArgb(60, 80, 100));
            }
            _canvas.DrawPolygon(origPts, Color.FromArgb(60, 80, 110));

            var newPts = new List<(int, int)>();
            foreach (var s in steps)
            {
                int nx = (int)Math.Round(s.Xout);
                int ny = (int)Math.Round(s.Yout);
                newPts.Add((nx, ny));
                _canvas.DrawDot(nx, ny, C_RED);
            }
            _canvas.DrawPolygon(newPts, C_ACCENT);
            _canvas.Invalidate();

            foreach (var s in steps)
            {
                _table.Rows.Add(s.Label,
                    s.Xin, s.Yin,
                    s.Xout, s.Yout);
                LogLine($"  {s.Label}: ({s.Xin},{s.Yin}) → ({s.Xout},{s.Yout})", C_GREEN);
            }
            LogResult("Done.  Blue=original  Cyan=transformed");
        }

        void RunTranslate()
        {
            float tx=GF(0), ty=GF(1);
            var m = Transforms.Translation(tx, ty);
            RunTransform(m, $"TRANSLATION  tx={tx}  ty={ty}",
                $"  x' = x + {tx}\n  y' = y + {ty}");
        }

        void RunRotate()
        {
            float deg = GF(0);
            double rad = deg * Math.PI / 180.0;
            var m = Transforms.Rotation(deg);
            RunTransform(m, $"ROTATION  {deg}°",
                $"  cos({deg}°)={Math.Cos(rad):F4}   sin({deg}°)={Math.Sin(rad):F4}\n" +
                $"  x' = x·cos - y·sin\n  y' = x·sin + y·cos");
        }

        void RunScale()
        {
            float sx=GF(0), sy=GF(1);
            var m = Transforms.Scaling(sx, sy);
            RunTransform(m, $"SCALING  sx={sx}  sy={sy}",
                $"  x' = {sx}·x\n  y' = {sy}·y");
        }

        void RunReflect()
        {
            string axis = GS(0);
            var m = Transforms.Reflection(axis);
            RunTransform(m, $"REFLECTION  axis={axis}");
        }

        void RunShear()
        {
            float shx=GF(0), shy=GF(1);
            var m = Transforms.Shearing(shx, shy);
            RunTransform(m, $"SHEARING  shx={shx}  shy={shy}",
                $"  x' = x + {shx}·y\n  y' = {shy}·x + y");
        }
    }
}
