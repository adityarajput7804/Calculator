using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CalulatorApp;

public partial class Form1 : Form
{
    private decimal currentValue;
    private string pendingOperator = string.Empty;
    private bool waitingForOperand = true;

    public Form1()
    {
        InitializeComponent();
    }

    private void Number_Click(object sender, EventArgs e)
    {
        var button = (Button)sender;

        if (waitingForOperand || txtDisplay.Text == "0" || txtDisplay.Text == "Error")
        {
            txtDisplay.Text = button.Text;
            waitingForOperand = false;
            return;
        }

        txtDisplay.Text += button.Text;
    }

    private void Decimal_Click(object sender, EventArgs e)
    {
        if (waitingForOperand || txtDisplay.Text == "Error")
        {
            txtDisplay.Text = "0.";
            waitingForOperand = false;
            return;
        }

        if (!txtDisplay.Text.Contains('.'))
        {
            txtDisplay.Text += ".";
        }
    }

    private void Operation_Click(object sender, EventArgs e)
    {
        var button = (Button)sender;

        if (!decimal.TryParse(txtDisplay.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal operand))
        {
            return;
        }

        try
        {
            if (!string.IsNullOrEmpty(pendingOperator) && !waitingForOperand)
            {
                currentValue = Calculate(currentValue, operand, pendingOperator);
                txtDisplay.Text = FormatValue(currentValue);
            }
            else
            {
                currentValue = operand;
            }
        }
        catch (DivideByZeroException)
        {
            ShowError();
            return;
        }

        pendingOperator = button.Text;
        waitingForOperand = true;
    }

    private void Equals_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(pendingOperator) || waitingForOperand)
        {
            return;
        }

        if (!decimal.TryParse(txtDisplay.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal operand))
        {
            return;
        }

        try
        {
            currentValue = Calculate(currentValue, operand, pendingOperator);
        }
        catch (DivideByZeroException)
        {
            ShowError();
            return;
        }

        txtDisplay.Text = FormatValue(currentValue);
        pendingOperator = string.Empty;
        waitingForOperand = true;
    }

    private void Clear_Click(object sender, EventArgs e)
    {
        ResetCalculator();
    }

    private void Backspace_Click(object sender, EventArgs e)
    {
        if (waitingForOperand || txtDisplay.Text == "Error")
        {
            return;
        }

        if (txtDisplay.Text.Length <= 1)
        {
            txtDisplay.Text = "0";
            waitingForOperand = true;
            return;
        }

        txtDisplay.Text = txtDisplay.Text[..^1];

        if (txtDisplay.Text == "-" || txtDisplay.Text.Length == 0)
        {
            txtDisplay.Text = "0";
            waitingForOperand = true;
        }
    }

    private void ResetCalculator()
    {
        currentValue = 0m;
        pendingOperator = string.Empty;
        waitingForOperand = true;
        txtDisplay.Text = "0";
    }

    private void ShowError()
    {
        currentValue = 0m;
        pendingOperator = string.Empty;
        waitingForOperand = true;
        txtDisplay.Text = "Error";
    }

    private static decimal Calculate(decimal left, decimal right, string operation)
    {
        return operation switch
        {
            "+" => left + right,
            "-" => left - right,
            "*" => left * right,
            "/" when right != 0m => left / right,
            "/" => throw new DivideByZeroException(),
            _ => right,
        };
    }

    private static string FormatValue(decimal value)
    {
        return value.ToString(CultureInfo.CurrentCulture);
    }

    private Button CreateButton(string text, EventHandler clickHandler, Color backColor, Color foreColor)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point),
            BackColor = backColor,
            ForeColor = foreColor,
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += clickHandler;
        return button;
    }
}