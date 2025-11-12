namespace byt3_calculator
{
    public class Calculator
    {
        private readonly double A;
        private readonly double B;
        private readonly char Operation;

        public Calculator(double a, double b, char operation)
        {
            A = a;
            B = b;
            Operation = operation;
        }

        public double Calculate()
        {
            switch (Operation)
            {
                case '+': return A + B;
                case '-': return A - B;
                case '*': return A * B;
                case '/':
                    if (B == 0)
                        throw new DivideByZeroException("Cannot divide by zero.");
                    return A / B;
                default:
                    throw new InvalidOperationException($"Invalid operation: {Operation}");
            }
        }
    }
}