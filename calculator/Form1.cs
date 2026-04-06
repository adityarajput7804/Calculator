using System;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        string operation = "";

        public Form1()
        {
            InitializeComponent();
        }

        // NUMBER BUTTON CLICK (0–9)
        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtDisplay.Text += btn.Text;
        }

        // OPERATOR BUTTON CLICK (+, -, *, /)
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            firstNumber = double.Parse(txtDisplay.Text);
            operation = btn.Text;
            txtDisplay.Clear();
        }

        // EQUAL BUTTON (=)
        private void btnEqual_Click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(txtDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "*":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber != 0)
                        result = firstNumber / secondNumber;
                    else
                    {
                        MessageBox.Show("Cannot divide by zero");
                        return;
                    }
                    break;
            }

            txtDisplay.Text = result.ToString();
        }

        // CLEAR BUTTON (C)
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
        }
    }
}