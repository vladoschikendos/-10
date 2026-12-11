using System;

namespace FractionApp
{
    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть нулём.");
            Numerator = numerator;
            Denominator = denominator;
        }

        public static bool operator ==(Fraction f1, Fraction f2)
        {
            return f1.Numerator * f2.Denominator == f2.Numerator * f1.Denominator;
        }

        public static bool operator !=(Fraction f1, Fraction f2) => !(f1 == f2);

        public static bool operator <(Fraction f1, Fraction f2)
        {
            return f1.Numerator * f2.Denominator < f2.Numerator * f1.Denominator;
        }

        public static bool operator >(Fraction f1, Fraction f2) => f2 < f1;
        public static bool operator <=(Fraction f1, Fraction f2) => !(f1 > f2);
        public static bool operator >=(Fraction f1, Fraction f2) => !(f1 < f2);

        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            int num = f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator;
            int den = f1.Denominator * f2.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            int num = f1.Numerator * f2.Denominator - f2.Numerator * f1.Denominator;
            int den = f1.Denominator * f2.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator ++(Fraction f)
        {
            return new Fraction(f.Numerator + f.Denominator, f.Denominator);
        }

        public static Fraction operator --(Fraction f)
        {
            return new Fraction(f.Numerator - f.Denominator, f.Denominator);
        }

        public static Fraction operator *(Fraction f1, Fraction f2)
        {
            return new Fraction(f1.Numerator * f2.Numerator, f1.Denominator * f2.Denominator);
        }

        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            if (f2.Numerator == 0) throw new DivideByZeroException();
            return new Fraction(f1.Numerator * f2.Denominator, f1.Denominator * f2.Numerator);
        }

        public static Fraction operator %(Fraction f1, Fraction f2)
        {
            Fraction div = f1 / f2;
            int wholePart = div.Numerator / div.Denominator;
            return f1 - (f2 * new Fraction(wholePart, 1));
        }

        public static implicit operator float(Fraction f)
        {
            return (float)f.Numerator / f.Denominator;
        }

        public static implicit operator Fraction(int number)
        {
            return new Fraction(number, 1);
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction other) return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return Numerator.GetHashCode() ^ Denominator.GetHashCode();
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Fraction a = new Fraction(1, 2);
            Fraction b = new Fraction(1, 3);
            Fraction c = new Fraction(2, 4);

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = {c}\n");

            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");

            a++;
            Console.WriteLine($"\na++ = {a}");
            b--;
            Console.WriteLine($"b-- = {b}\n");

            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a == c: {a == c}");
            Console.WriteLine($"a < b: {a < b}");
            Console.WriteLine($"a >= c: {a >= c}\n");

            float floatValue = (float)c;
            Console.WriteLine($"Дробь {c} как float: {floatValue}");

            Fraction fromInt = 5;
            Console.WriteLine($"Целое число 5 как дробь: {fromInt}");

            Console.ReadKey();
        }
    }
}
