using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsCalculator
{
    public class Calculator : Form
    {
        // ── UI Controls ──────────────────────────────────────────────
        private TextBox displayBox;
        private Label  expressionLabel;
        private Button[] numberButtons   = new Button[10];
        private Button   btnAdd, btnSub, btnMul, btnDiv;
        private Button   btnEquals, btnClear, btnClearEntry, btnBackspace;
        private Button   btnDecimal, btnPlusMinus, btnPercent;
        private Button   btnSqrt, btnSquare, btnInverse;

        // ── State ─────────────────────────────────────────────────────
        private double  currentValue   = 0;
        private double  previousValue  = 0;
        private string  currentOperator = "";
        private bool    isNewEntry      = true;
        private string  expressionText  = "";

        // ── Palette ───────────────────────────────────────────────────
        private readonly Color BG         = Color.FromArgb(32,  32,  32);
        private readonly Color DisplayBG  = Color.FromArgb(20,  20,  20);
        private readonly Color NumBG      = Color.FromArgb(55,  55,  55);
        private readonly Color OpBG       = Color.FromArgb(80,  80,  80);
        private readonly Color EqBG       = Color.FromArgb(0,  120, 212);   // accent blue
        private readonly Color FnBG       = Color.FromArgb(45,  45,  45);
        private readonly Color FG         = Color.White;
        private readonly Color SubFG      = Color.FromArgb(180, 180, 180);
        private readonly Font  DisplayFont = new Font("Segoe UI", 28, FontStyle.Light);
        private readonly Font  ExprFont    = new Font("Segoe UI", 11, FontStyle.Regular);
        private readonly Font  BtnFont     = new Font("Segoe UI", 16, FontStyle.Regular);
        private readonly Font  SmallFont   = new Font("Segoe UI", 13, FontStyle.Regular);

        // ─────────────────────────────────────────────────────────────
        public Calculator()
        {
            InitializeForm();
            BuildDisplay();
            BuildButtons();
            WireKeyboard();
        }

        // ── Form setup ────────────────────────────────────────────────
        private void InitializeForm()
        {
            Text            = "Calculator";
            Size            = new Size(360, 580);
            MinimumSize     = new Size(360, 580);
            MaximumSize     = new Size(360, 580);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = BG;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            Font            = BtnFont;
        }

        // ── Display ───────────────────────────────────────────────────
        private void BuildDisplay()
        {
            // Expression / history label
            expressionLabel = new Label
            {
                Bounds    = new Rectangle(0, 10, 340, 28),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = SubFG,
                BackColor = Color.Transparent,
                Font      = ExprFont,
                Text      = ""
            };

            // Main number display
            displayBox = new TextBox
            {
                Bounds        = new Rectangle(0, 40, 340, 60),
                ReadOnly      = true,
                BorderStyle   = BorderStyle.None,
                BackColor     = DisplayBG,
                ForeColor     = FG,
                Font          = DisplayFont,
                TextAlign     = HorizontalAlignment.Right,
                Text          = "0",
                Padding       = new Padding(10, 0, 10, 0)
            };

            Panel displayPanel = new Panel
            {
                Bounds    = new Rectangle(0, 0, 360, 110),
                BackColor = DisplayBG
            };
            displayPanel.Controls.Add(expressionLabel);
            displayPanel.Controls.Add(displayBox);

            Controls.Add(displayPanel);
        }

        // ── Button grid ───────────────────────────────────────────────
        private void BuildButtons()
        {
            int left = 5, top = 120, w = 83, h = 60, gap = 5;

            // Row 0 – Function buttons
            btnClearEntry = MakeBtn("CE",   FnBG,  left + 0*(w+gap), top,           w, h, SmallFont);
            btnClear      = MakeBtn("C",    FnBG,  left + 1*(w+gap), top,           w, h, SmallFont);
            btnBackspace  = MakeBtn("⌫",    FnBG,  left + 2*(w+gap), top,           w, h, SmallFont);
            btnDiv        = MakeBtn("÷",    OpBG,  left + 3*(w+gap), top,           w, h, BtnFont);

            // Row 1
            btnSqrt       = MakeBtn("√",    FnBG,  left + 0*(w+gap), top + 1*(h+gap), w, h, SmallFont);
            btnSquare     = MakeBtn("x²",   FnBG,  left + 1*(w+gap), top + 1*(h+gap), w, h, SmallFont);
            btnInverse    = MakeBtn("1/x",  FnBG,  left + 2*(w+gap), top + 1*(h+gap), w, h, SmallFont);
            btnMul        = MakeBtn("×",    OpBG,  left + 3*(w+gap), top + 1*(h+gap), w, h, BtnFont);

            // Row 2 – 7 8 9 –
            numberButtons[7] = MakeBtn("7", NumBG, left + 0*(w+gap), top + 2*(h+gap), w, h, BtnFont);
            numberButtons[8] = MakeBtn("8", NumBG, left + 1*(w+gap), top + 2*(h+gap), w, h, BtnFont);
            numberButtons[9] = MakeBtn("9", NumBG, left + 2*(w+gap), top + 2*(h+gap), w, h, BtnFont);
            btnSub           = MakeBtn("−", OpBG,  left + 3*(w+gap), top + 2*(h+gap), w, h, BtnFont);

            // Row 3 – 4 5 6 +
            numberButtons[4] = MakeBtn("4", NumBG, left + 0*(w+gap), top + 3*(h+gap), w, h, BtnFont);
            numberButtons[5] = MakeBtn("5", NumBG, left + 1*(w+gap), top + 3*(h+gap), w, h, BtnFont);
            numberButtons[6] = MakeBtn("6", NumBG, left + 2*(w+gap), top + 3*(h+gap), w, h, BtnFont);
            btnAdd           = MakeBtn("+", OpBG,  left + 3*(w+gap), top + 3*(h+gap), w, h, BtnFont);

            // Row 4 – 1 2 3 =
            numberButtons[1] = MakeBtn("1", NumBG, left + 0*(w+gap), top + 4*(h+gap), w, h, BtnFont);
            numberButtons[2] = MakeBtn("2", NumBG, left + 1*(w+gap), top + 4*(h+gap), w, h, BtnFont);
            numberButtons[3] = MakeBtn("3", NumBG, left + 2*(w+gap), top + 4*(h+gap), w, h, BtnFont);
            btnEquals        = MakeBtn("=", EqBG,  left + 3*(w+gap), top + 4*(h+gap), w, h, BtnFont);

            // Row 5 – +/– 0 .
            btnPlusMinus     = MakeBtn("+/−", FnBG, left + 0*(w+gap), top + 5*(h+gap), w, h, SmallFont);
            numberButtons[0] = MakeBtn("0",   NumBG, left + 1*(w+gap), top + 5*(h+gap), w, h, BtnFont);
            btnDecimal       = MakeBtn(".",   NumBG, left + 2*(w+gap), top + 5*(h+gap), w, h, BtnFont);
            btnPercent       = MakeBtn("%",   FnBG,  left + 3*(w+gap), top + 5*(h+gap), w, h, SmallFont);

            // Wire events
            for (int i = 0; i <= 9; i++) { int n = i; numberButtons[n].Click += (s,e) => AppendDigit(n.ToString()); }
            btnAdd.Click       += (s,e) => SetOperator("+");
            btnSub.Click       += (s,e) => SetOperator("−");
            btnMul.Click       += (s,e) => SetOperator("×");
            btnDiv.Click       += (s,e) => SetOperator("÷");
            btnEquals.Click    += (s,e) => Calculate();
            btnClear.Click     += (s,e) => Clear();
            btnClearEntry.Click+= (s,e) => ClearEntry();
            btnBackspace.Click += (s,e) => Backspace();
            btnDecimal.Click   += (s,e) => AppendDecimal();
            btnPlusMinus.Click += (s,e) => ToggleSign();
            btnPercent.Click   += (s,e) => ApplyPercent();
            btnSqrt.Click      += (s,e) => ApplyFunction("√");
            btnSquare.Click    += (s,e) => ApplyFunction("x²");
            btnInverse.Click   += (s,e) => ApplyFunction("1/x");

            // Hover effects
            foreach (Control c in Controls) ApplyHover(c);
        }

        private Button MakeBtn(string text, Color bg, int x, int y, int w, int h, Font f)
        {
            var btn = new Button
            {
                Text      = text,
                Bounds    = new Rectangle(x, y, w, h),
                BackColor = bg,
                ForeColor = FG,
                FlatStyle = FlatStyle.Flat,
                Font      = f,
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.MouseOverBackColor  = Lighten(bg, 25);
            btn.FlatAppearance.MouseDownBackColor  = Lighten(bg, 10);
            Controls.Add(btn);
            return btn;
        }

        private Color Lighten(Color c, int amount) =>
            Color.FromArgb(Math.Min(c.R + amount, 255),
                           Math.Min(c.G + amount, 255),
                           Math.Min(c.B + amount, 255));

        private void ApplyHover(Control c)
        {
            // Already handled via FlatAppearance; no extra work needed.
        }

        // ── Keyboard support ──────────────────────────────────────────
        private void WireKeyboard()
        {
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
                    AppendDigit(((int)(e.KeyCode - Keys.D0)).ToString());
                else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
                    AppendDigit(((int)(e.KeyCode - Keys.NumPad0)).ToString());
                else if (e.KeyCode == Keys.Add      || (e.Shift && e.KeyCode == Keys.Oemplus)) SetOperator("+");
                else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)             SetOperator("−");
                else if (e.KeyCode == Keys.Multiply || (e.Shift && e.KeyCode == Keys.D8))      SetOperator("×");
                else if (e.KeyCode == Keys.Divide   || e.KeyCode == Keys.OemQuestion)          SetOperator("÷");
                else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return)                  Calculate();
                else if (e.KeyCode == Keys.Back)     Backspace();
                else if (e.KeyCode == Keys.Escape)   Clear();
                else if (e.KeyCode == Keys.Decimal || e.KeyCode == Keys.OemPeriod) AppendDecimal();
                else if (e.KeyCode == Keys.Delete)   ClearEntry();
            };
        }

        // ── Calculator Logic ──────────────────────────────────────────
        private void AppendDigit(string digit)
        {
            if (isNewEntry)
            {
                displayBox.Text = digit;
                isNewEntry = false;
            }
            else
            {
                if (displayBox.Text == "0") displayBox.Text = digit;
                else                        displayBox.Text += digit;
            }
            AdjustFontSize();
        }

        private void AppendDecimal()
        {
            if (isNewEntry) { displayBox.Text = "0."; isNewEntry = false; return; }
            if (!displayBox.Text.Contains(".")) displayBox.Text += ".";
        }

        private void SetOperator(string op)
        {
            if (!isNewEntry) { previousValue = double.Parse(displayBox.Text); }
            currentOperator = op;
            expressionLabel.Text = $"{previousValue} {op}";
            isNewEntry = true;
        }

        private void Calculate()
        {
            if (currentOperator == "") return;
            currentValue = double.Parse(displayBox.Text);
            expressionLabel.Text = $"{previousValue} {currentOperator} {currentValue} =";

            double result = 0;
            bool   error  = false;
            switch (currentOperator)
            {
                case "+": result = previousValue + currentValue; break;
                case "−": result = previousValue - currentValue; break;
                case "×": result = previousValue * currentValue; break;
                case "÷":
                    if (currentValue == 0) { error = true; }
                    else result = previousValue / currentValue;
                    break;
            }

            displayBox.Text    = error ? "Cannot divide by zero" : FormatResult(result);
            previousValue      = error ? 0 : result;
            currentOperator    = "";
            isNewEntry         = true;
            AdjustFontSize();
        }

        private void ApplyFunction(string fn)
        {
            double val = double.Parse(displayBox.Text);
            double result;
            bool   error = false;
            string expr  = "";

            switch (fn)
            {
                case "√":
                    if (val < 0) { error = true; }
                    else { result = Math.Sqrt(val); expr = $"√({val})"; displayBox.Text = FormatResult(result); }
                    break;
                case "x²":
                    result = val * val;
                    expr = $"sqr({val})";
                    displayBox.Text = FormatResult(result);
                    break;
                case "1/x":
                    if (val == 0) { error = true; }
                    else { result = 1 / val; expr = $"1/({val})"; displayBox.Text = FormatResult(result); }
                    break;
                default:
                    return;
            }

            if (error)
            {
                expressionLabel.Text = fn == "√" ? "Invalid input" : "Cannot divide by zero";
                displayBox.Text = "Error";
            }
            else
            {
                expressionLabel.Text = expr;
                previousValue = double.Parse(displayBox.Text);
            }
            isNewEntry = true;
            AdjustFontSize();
        }

        private void ToggleSign()
        {
            if (double.TryParse(displayBox.Text, out double val))
                displayBox.Text = FormatResult(-val);
        }

        private void ApplyPercent()
        {
            if (double.TryParse(displayBox.Text, out double val))
            {
                double result = previousValue != 0
                    ? (previousValue * val / 100)
                    : val / 100;
                displayBox.Text = FormatResult(result);
                isNewEntry = true;
            }
        }

        private void Backspace()
        {
            if (isNewEntry) return;
            if (displayBox.Text.Length <= 1 || displayBox.Text == "-0")
            { displayBox.Text = "0"; isNewEntry = true; return; }
            displayBox.Text = displayBox.Text[..^1];
            AdjustFontSize();
        }

        private void Clear()
        {
            displayBox.Text  = "0";
            expressionLabel.Text = "";
            previousValue    = 0;
            currentValue     = 0;
            currentOperator  = "";
            isNewEntry       = true;
            AdjustFontSize();
        }

        private void ClearEntry()
        {
            displayBox.Text = "0";
            isNewEntry = true;
            AdjustFontSize();
        }

        // ── Helpers ───────────────────────────────────────────────────
        private string FormatResult(double val)
        {
            if (double.IsInfinity(val) || double.IsNaN(val)) return "Error";
            // Up to 10 significant digits, strip trailing zeros
            return val.ToString("G10");
        }

        private void AdjustFontSize()
        {
            int len = displayBox.Text.Length;
            float size = len > 16 ? 16f : len > 12 ? 20f : 28f;
            if (displayBox.Font.Size != size)
                displayBox.Font = new Font("Segoe UI", size, FontStyle.Light);
        }

        // ── Entry point ───────────────────────────────────────────────
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Calculator());
        }
    }
}