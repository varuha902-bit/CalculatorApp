using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private TextBox display;
        private double firstNumber = 0;
        private string operation = "";
        private bool isNewNumber = true;

        public Form1()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Калькулятор";
            this.Size = new Size(300, 420);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            display = new TextBox
            {
                Location = new Point(15, 15),
                Size = new Size(255, 50),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                Text = "0"
            };
            this.Controls.Add(display);

            string[,] buttons = {
                { "7", "8", "9", "/" },
                { "4", "5", "6", "*" },
                { "1", "2", "3", "-" },
                { "C", "0", "=", "+" }
            };

            int btnSize = 60;
            int margin = 5;
            int startY = 80;

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Button btn = new Button
                    {
                        Text = buttons[row, col],
                        Size = new Size(btnSize, btnSize),
                        Location = new Point(15 + col * (btnSize + margin), startY + row * (btnSize + margin)),
                        Font = new Font("Segoe UI", 16, FontStyle.Bold)
                    };
                    btn.Click += OnButtonClick;
                    this.Controls.Add(btn);
                }
            }
        }

        private void OnButtonClick(object sender, EventArgs e)
        {
            string text = ((Button)sender).Text;

            if (char.IsDigit(text[0]))
            {
                if (isNewNumber)
                {
                    display.Text = text;
                    isNewNumber = false;
                }
                else
                {
                    display.Text = display.Text == "0" ? text : display.Text + text;
                }
            }
            else if (text == "C")
            {
                display.Text = "0";
                firstNumber = 0;
                operation = "";
                isNewNumber = true;
            }
            else if (text == "=")
            {
                Calculate();
                operation = "";
                isNewNumber = true;
            }
            else
            {
                if (!isNewNumber && operation != "")
                {
                    Calculate();
                }
                firstNumber = double.Parse(display.Text);
                operation = text;
                isNewNumber = true;
            }
        }

        private void Calculate()
        {
            double secondNumber = double.Parse(display.Text);
            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;
                case "/":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("На ноль делить нельзя!", "Ошибка");
                        display.Text = "0";
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;
            }

            display.Text = result.ToString();
        }
    }
}
