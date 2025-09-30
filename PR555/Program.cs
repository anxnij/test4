namespace PR555;
class Program
{ 
    public static void Main(string[] args)
    {
        double x = 100;
        double y = 20;
        Console.WriteLine(new Operations().Divide(x, y));
        Console.WriteLine(new Operations().Sqrt(x));
        Console.WriteLine(new StringCalculator().SumDigitsInString("Hello33"));
    }
}