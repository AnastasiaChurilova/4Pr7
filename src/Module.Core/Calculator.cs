namespace Module.Core;

public class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Subtract(int a, int b) => b - a; // ошибка знака
    public int Multiply(int a, int b) => a * b;
    public double Divide(int a, int b) => (double)a / b; // нет проверки деления на 0
}