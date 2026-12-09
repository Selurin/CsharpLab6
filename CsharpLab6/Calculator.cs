namespace CsharpLab6
{
    public delegate int MathOperation(int a, int b);

    public class Calculator
    {
        public int Add(int a, int b) => checked(a + b);

        public int Subtract(int a, int b) => checked(a - b);

        public int Multiply(int a, int b) => checked(a * b);

        public int Calculate(int a, int b, MathOperation op)
        {
            ArgumentNullException.ThrowIfNull(op);
            return op(a, b);
        }
    }
}