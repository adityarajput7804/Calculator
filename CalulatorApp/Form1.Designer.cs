namespace CalulatorApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel tableLayoutPanel1 = null!;
    private TextBox txtDisplay = null!;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tableLayoutPanel1 = new TableLayoutPanel();
        txtDisplay = new TextBox();

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 520);
        MinimumSize = new Size(320, 480);
        BackColor = Color.FromArgb(24, 24, 28);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.WhiteSmoke;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Calculator";

        tableLayoutPanel1.ColumnCount = 4;
        tableLayoutPanel1.RowCount = 6;
        tableLayoutPanel1.Dock = DockStyle.Fill;
        tableLayoutPanel1.Padding = new Padding(12);
        tableLayoutPanel1.BackColor = Color.FromArgb(24, 24, 28);
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

        txtDisplay.Dock = DockStyle.Fill;
        txtDisplay.ReadOnly = true;
        txtDisplay.Text = "0";
        txtDisplay.TextAlign = HorizontalAlignment.Right;
        txtDisplay.BorderStyle = BorderStyle.FixedSingle;
        txtDisplay.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
        txtDisplay.BackColor = Color.FromArgb(34, 34, 40);
        txtDisplay.ForeColor = Color.White;
        txtDisplay.Margin = new Padding(0, 0, 0, 12);

        tableLayoutPanel1.Controls.Add(txtDisplay, 0, 0);
        tableLayoutPanel1.SetColumnSpan(txtDisplay, 4);

        var clearButton = CreateButton("C", Clear_Click, Color.FromArgb(80, 80, 92), Color.White);
        var backspaceButton = CreateButton("<-", Backspace_Click, Color.FromArgb(80, 80, 92), Color.White);
        var divideButton = CreateButton("/", Operation_Click, Color.FromArgb(53, 88, 140), Color.White);
        var multiplyButton = CreateButton("*", Operation_Click, Color.FromArgb(53, 88, 140), Color.White);

        var sevenButton = CreateButton("7", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var eightButton = CreateButton("8", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var nineButton = CreateButton("9", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var subtractButton = CreateButton("-", Operation_Click, Color.FromArgb(53, 88, 140), Color.White);

        var fourButton = CreateButton("4", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var fiveButton = CreateButton("5", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var sixButton = CreateButton("6", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var addButton = CreateButton("+", Operation_Click, Color.FromArgb(53, 88, 140), Color.White);

        var oneButton = CreateButton("1", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var twoButton = CreateButton("2", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var threeButton = CreateButton("3", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var equalsButton = CreateButton("=", Equals_Click, Color.FromArgb(229, 94, 63), Color.White);

        var zeroButton = CreateButton("0", Number_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);
        var decimalButton = CreateButton(".", Decimal_Click, Color.FromArgb(48, 48, 55), Color.WhiteSmoke);

        tableLayoutPanel1.Controls.Add(clearButton, 0, 1);
        tableLayoutPanel1.Controls.Add(backspaceButton, 1, 1);
        tableLayoutPanel1.Controls.Add(divideButton, 2, 1);
        tableLayoutPanel1.Controls.Add(multiplyButton, 3, 1);

        tableLayoutPanel1.Controls.Add(sevenButton, 0, 2);
        tableLayoutPanel1.Controls.Add(eightButton, 1, 2);
        tableLayoutPanel1.Controls.Add(nineButton, 2, 2);
        tableLayoutPanel1.Controls.Add(subtractButton, 3, 2);

        tableLayoutPanel1.Controls.Add(fourButton, 0, 3);
        tableLayoutPanel1.Controls.Add(fiveButton, 1, 3);
        tableLayoutPanel1.Controls.Add(sixButton, 2, 3);
        tableLayoutPanel1.Controls.Add(addButton, 3, 3);

        tableLayoutPanel1.Controls.Add(oneButton, 0, 4);
        tableLayoutPanel1.Controls.Add(twoButton, 1, 4);
        tableLayoutPanel1.Controls.Add(threeButton, 2, 4);
        tableLayoutPanel1.Controls.Add(equalsButton, 3, 4);

        tableLayoutPanel1.Controls.Add(zeroButton, 0, 5);
        tableLayoutPanel1.SetColumnSpan(zeroButton, 2);
        tableLayoutPanel1.Controls.Add(decimalButton, 2, 5);
        tableLayoutPanel1.SetColumnSpan(decimalButton, 2);

        Controls.Add(tableLayoutPanel1);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
