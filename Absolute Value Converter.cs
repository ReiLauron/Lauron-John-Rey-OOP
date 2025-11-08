using System;

public class AbsoluteValueConverter
{
    private double number;

    public AbsoluteValueConverter(double number)
    {
        this.number = number;
    }

    public double GetAbsoluteValue()
    {
        return number < 0 ? -number : number;
    }
}

class Program
{
    static void Main()
    {
        AbsoluteValueConverter converter1 = new AbsoluteValueConverter(-12.5);
        Console.WriteLine("Absolute Value: " + converter1.GetAbsoluteValue());

        AbsoluteValueConverter converter2 = new AbsoluteValueConverter(42.7);
        Console.WriteLine("Absolute Value: " + converter2.GetAbsoluteValue());
    }
}