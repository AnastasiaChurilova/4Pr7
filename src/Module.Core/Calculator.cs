namespace Module.Core;

public class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Subtract(int a, int b) => a - b;
    public int Multiply(int a, int b) => a + b; // ошибка
    public double Divide(int a, int b) => (double)(a / b); // целочисленное деление
}