namespace Assignment4._1._2
{
    public partial class Form1 : Form
    {
        private ICalculator calculator = new MathCalculator();

        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnSubtract.Click += btnSubtract_Click;
            btnMultiply.Click += btnMultiply_Click;
            btnDivide.Click += btnDivide_Click;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                lblResult.Text = "Result: " + calculator.Add(a, b);
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                lblResult.Text = "Result: " + calculator.Subtract(a, b);
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                lblResult.Text = "Result: " + calculator.Multiply(a, b);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                try
                {
                    lblResult.Text = "Result: " + calculator.Divide(a, b);
                }
                catch (DivideByZeroException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool TryGetNumbers(out double a, out double b)
        {
            bool validA = double.TryParse(txtNumber1.Text, out a);
            bool validB = double.TryParse(txtNumber2.Text, out b);

            if (!validA || !validB)
            {
                MessageBox.Show("Please enter valid numbers.");
                return false;
            }
            return true;
        }
    }
}

public interface ICalculator
{
    double Add(double a, double b);
    double Subtract(double a, double b);
    double Multiply(double a, double b);
    double Divide(double a, double b);
}

public class MathCalculator : ICalculator
{
    public double Add(double a, double b)
    {
        return a + b;
    }
    public double Subtract(double a, double b)
    {
        return a - b;
    }

    public double Multiply(double a, double b)
    {
        return a * b;
    }

    public double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero.");
        return a / b;
    }
}