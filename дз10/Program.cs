using System;

namespace ComplexApp
{
    public class Complex
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static Complex operator +(Complex c1, Complex c2)
        {
            return new Complex(c1.Real + c2.Real, c1.Imaginary + c2.Imaginary);
        }

        public static Complex operator -(Complex c1, Complex c2)
        {
            return new Complex(c1.Real - c2.Real, c1.Imaginary - c2.Imaginary);
        }

        public static Complex operator *(Complex c1, Complex c2)
        {
            double real = c1.Real * c2.Real - c1.Imaginary * c2.Imaginary;
            double imaginary = c1.Real * c2.Imaginary + c1.Imaginary * c2.Real;
            return new Complex(real, imaginary);
        }

        public static bool operator ==(Complex c1, Complex c2)
        {
            return c1.Real == c2.Real && c1.Imaginary == c2.Imaginary;
        }

        public static bool operator !=(Complex c1, Complex c2)
        {
            return !(c1 == c2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Complex c)
                return this == c;
            return false;
        }


        public override string ToString()
        {
            if (Imaginary >= 0)
                return $"{Real} + {Imaginary}i";
            else
                return $"{Real} - {Math.Abs(Imaginary)}i";
        }
    }

    class Program
    {
        static void Main()
        {
            Complex c1 = new Complex(2, 3);
            Complex c2 = new Complex(4, -1);

            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"Сложение: {c1 + c2}");
            Console.WriteLine($"Вычитание: {c1 - c2}");
            Console.WriteLine($"Умножение: {c1 * c2}");
            Console.WriteLine($"Равенство (c1 == c2): {c1 == c2}");
            Console.WriteLine($"Равенство (c1 == c1): {c1 == c1}");

            Console.ReadKey();
        }
    }
}