using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
//
namespace CalculatorApp
{
    public partial class MainForm : Form
    {
        private TabControl tabControl;
        private TextBox historyLine;
        private TextBox display;
        private ListBox historyList;

        private string currentExpression = "";
        private double memoryValue = 0;
        private bool isNewNumber = true;
        private bool hasError = false;

        public MainForm()
        {
            SetupUI();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        private void SetupUI()
        {
            this.Text = "Калькулятор";
            this.Size = new Size(340, 560);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(243, 243, 243);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            TabPage calcPage = new TabPage("Калькулятор") { BackColor = Color.FromArgb(243, 243, 243) };
            TabPage historyPage = new TabPage("История") { BackColor = Color.FromArgb(243, 243, 243) };

            // Строка текущего выражения
            historyLine = new TextBox
            {
                Location = new Point(12, 10),
                Size = new Size(292, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(243, 243, 243),
                ForeColor = Color.DimGray
            };
            calcPage.Controls.Add(historyLine);

            // Основное поле вывода
            display = new TextBox
            {
                Location = new Point(12, 38),
                Size = new Size(292, 48),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BackColor = Color.White,
                Text = "0"
            };
            calcPage.Controls.Add(display);

            // Сетка кнопок по ТЗ
            string[,] buttons = {
                { "MC", "MR", "M+", "M-" },
                { "%", "CE", "C", "Back" },
                { "x²", "√x", "+/-", "/" },
                { "7", "8", "9", "*" },
                { "4", "5", "6", "-" },
                { "1", "2", "3", "+" },
                { "±", "0", ",", "=" }
            };

            int btnW = 69;
            int btnH = 50;
            int margin = 5;
            int startY = 98;

            for (int row = 0; row < 7; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    string label = buttons[row, col];
                    Button btn = new Button
                    {
                        Text = label,
                        Size = new Size(btnW, btnH),
                        Location = new Point(12 + col * (btnW + margin), startY + row * (btnH + margin)),
                        Font = new Font("Segoe UI", 12, char.IsDigit(label[0]) ? FontStyle.Bold : FontStyle.Regular),
                        FlatStyle = FlatStyle.Flat,
                        TabStop = false
                    };
                    btn.FlatAppearance.BorderColor = Color.LightGray;

                    // Цветовое разделение кнопок по ТЗ
                    if (label == "=")
                    {
                        btn.BackColor = Color.FromArgb(0, 120, 215);
                        btn.ForeColor = Color.White;
                    }
                    else if (char.IsDigit(label[0]) || label == "," || label == "±")
                    {
                        btn.BackColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(230, 230, 230);
                    }

                    btn.Click += (s, e) => ProcessInput(label);
                    calcPage.Controls.Add(btn);
                }
            }

            // Вторая страница: История вычислений
            historyList = new ListBox
            {
                Location = new Point(12, 12),
                Size = new Size(292, 420),
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };
            historyPage.Controls.Add(historyList);

            Button clearHistoryBtn = new Button
            {
                Text = "Очистить историю",
                Location = new Point(12, 440),
                Size = new Size(292, 38),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(230, 230, 230),
                FlatStyle = FlatStyle.Flat
            };
            clearHistoryBtn.Click += (s, e) => historyList.Items.Clear();
            historyPage.Controls.Add(clearHistoryBtn);

            tabControl.TabPages.Add(calcPage);
            tabControl.TabPages.Add(historyPage);
            this.Controls.Add(tabControl);
        }

        private void ProcessInput(string key)
        {
            if (hasError && key != "C") return;

            if (char.IsDigit(key[0]))
            {
                if (isNewNumber)
                {
                    display.Text = key;
                    isNewNumber = false;
                }
                else
                {
                    if (display.Text == "0") display.Text = key;
                    else display.Text += key;
                }
                return;
            }

            switch (key)
            {
                case ",":
                    if (isNewNumber)
                    {
                        display.Text = "0,";
                        isNewNumber = false;
                    }
                    else if (!display.Text.Contains(","))
                    {
                        display.Text += ",";
                    }
                    break;

                case "C":
                    display.Text = "0";
                    historyLine.Text = "";
                    currentExpression = "";
                    isNewNumber = true;
                    hasError = false;
                    break;

                case "CE":
                    display.Text = "0";
                    isNewNumber = true;
                    break;

                case "Back":
                    if (!isNewNumber && display.Text.Length > 0)
                    {
                        display.Text = display.Text.Substring(0, display.Text.Length - 1);
                        if (display.Text == "" || display.Text == "-")
                        {
                            display.Text = "0";
                            isNewNumber = true;
                        }
                    }
                    break;

                case "+/-":
                case "±":
                    if (double.TryParse(display.Text, out double valSign) && valSign != 0)
                    {
                        display.Text = (-valSign).ToString();
                    }
                    break;

                case "x²":
                    if (double.TryParse(display.Text, out double valSqr))
                    {
                        double res = valSqr * valSqr;
                        historyList.Items.Insert(0, $"{valSqr}² = {res}");
                        display.Text = res.ToString();
                        isNewNumber = true;
                    }
                    break;

                case "√x":
                    if (double.TryParse(display.Text, out double valSqrt))
                    {
                        if (valSqrt < 0)
                        {
                            TriggerError();
                            return;
                        }
                        double res = Math.Sqrt(valSqrt);
                        historyList.Items.Insert(0, $"√({valSqrt}) = {res}");
                        display.Text = res.ToString();
                        isNewNumber = true;
                    }
                    break;

                case "%":
                    if (double.TryParse(display.Text, out double valPct))
                    {
                        display.Text = (valPct / 100.0).ToString();
                        isNewNumber = true;
                    }
                    break;

                case "MC":
                    memoryValue = 0;
                    break;

                case "MR":
                    display.Text = memoryValue.ToString();
                    isNewNumber = true;
                    break;

                case "M+":
                    if (double.TryParse(display.Text, out double mPlus)) memoryValue += mPlus;
                    isNewNumber = true;
                    break;

                case "M-":
                    if (double.TryParse(display.Text, out double mMinus)) memoryValue -= mMinus;
                    isNewNumber = true;
                    break;

                case "+":
                case "-":
                case "*":
                case "/":
                    currentExpression += display.Text + " " + key + " ";
                    historyLine.Text = currentExpression;
                    isNewNumber = true;
                    break;

                case "=":
                    EvaluateExpression();
                    break;
            }
        }

        private void EvaluateExpression()
        {
            string fullExpr = currentExpression + display.Text;
            try
            {
                // Приводим запятые к точкам для корректного расчёта с приоритетом операций
                string normExpr = fullExpr.Replace(",", ".");
                var table = new DataTable();
                object rawResult = table.Compute(normExpr, string.Empty);
                double result = Convert.ToDouble(rawResult, CultureInfo.InvariantCulture);
                if (double.IsInfinity(result) || double.IsNaN(result))
                {
                    TriggerError();
                    return;
                }
                string resStr = result.ToString();
                historyList.Items.Insert(0, $"{fullExpr} = {resStr}");
                historyLine.Text = fullExpr + " =";
                display.Text = resStr;
                currentExpression = "";
                isNewNumber = true;
            }
            catch
            {
                TriggerError();
            }
        }
        private void TriggerError()
        {
            display.Text = "Ошибка";
            historyLine.Text = "";
            currentExpression = "";
            hasError = true;
            isNewNumber = true;
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift)
                ProcessInput((e.KeyCode - Keys.D0).ToString());
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
                ProcessInput((e.KeyCode - Keys.NumPad0).ToString());
            else if (e.KeyCode == Keys.Add || (e.KeyCode == Keys.Oemplus && e.Shift))
                ProcessInput("+");
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
                ProcessInput("-");
            else if (e.KeyCode == Keys.Multiply || (e.KeyCode == Keys.D8 && e.Shift))
                ProcessInput("*");
            else if (e.KeyCode == Keys.Divide || e.KeyCode == Keys.OemQuestion)
                ProcessInput("/");
            else if (e.KeyCode == Keys.Decimal || e.KeyCode == Keys.Oemcomma || e.KeyCode == Keys.OemPeriod)
                ProcessInput(",");
            else if (e.KeyCode == Keys.Back)
                ProcessInput("Back");
            else if (e.KeyCode == Keys.Escape)
                ProcessInput("C");
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ProcessInput("=");
            }
        }
    }
}