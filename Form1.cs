namespace Calculator;

public partial class Form1 : Form
{
    private readonly TextBox txtA = new()
    {
        Left = 20,
        Top = 20,
        Width = 120
    };

    private readonly TextBox txtB = new()
    {
        Left = 160,
        Top = 20,
        Width = 120
    };

    private readonly Label lblResult = new()
    {
        Left = 20,
        Top = 110,
        Width = 300,
        Text = "Result:"
    };

    public Form1()
    {
        InitializeComponent();

        Text = "SimpleCalculator";
        ClientSize = new Size(320, 150);

        Controls.AddRange(new Control[]
        {
            txtA, txtB, lblResult
        });

        // Create addition and subtraction buttons
        AddButton("+", 20, (a, b) => a + b);
        AddButton("-", 90, (a, b) => a - b);

        AddButton("×", 160, (a, b) => a * b);
        AddButton("÷", 230, (a, b) => b == 0 ? throw new DivideByZeroException() : a / b);
        // Find the Help.txt file
        string path = System.IO.Path.Combine(
            AppContext.BaseDirectory, "Help.txt");

        // Display the help message
        if (System.IO.File.Exists(path))
        {
            MessageBox.Show(System.IO.File.ReadAllText(path));
        }
        else
        {
            MessageBox.Show("Help.txt is missing.");
        }
    }

    // Create a calculator button
    private void AddButton(string text, int left,
        Func<double, double, double> operation)
    {
        var button = new Button
        {
            Text = text,
            Left = left,
            Top = 60,
            Width = 60
        };

        button.Click += (_, _) => Calculate(operation);
        Controls.Add(button);
    }

    // Validate input and calculate the result
    private void Calculate(Func<double, double, double> operation)
    {
        if (!double.TryParse(txtA.Text, out double a) ||
            !double.TryParse(txtB.Text, out double b))
        {
            lblResult.Text = "Please enter two valid numbers.";
            return;
        }

        try
        {
            lblResult.Text = "Result: " + operation(a, b);
        }
        catch (DivideByZeroException)
        {
            lblResult.Text = "Cannot divide by zero.";
        }
    }
}