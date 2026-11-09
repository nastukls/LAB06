using System;
using System.Collections.Generic;
using System.Text;

namespace LAB06
{
    public class Fraction
    {
        private int integerPart;
        private int fractionalPart;

        public int IntegerPart
        {
            get { return this.integerPart; }
            set
            {
                this.integerPart = value;
            }
        }

        public int FractionalPart
        {
            get { return this.fractionalPart; }
            set
            {
                if (value < 0 || value > 999)
                {
                    throw new ArgumentException(
                        "Fractional part must be from 0 to 999");
                }

                this.fractionalPart = value;
            }
        }

        public Fraction(int integerPart, int fractionalPart)
        {
            IntegerPart = integerPart;
            FractionalPart = fractionalPart;
        }

        public Fraction(int integerPart)
        {
            IntegerPart = integerPart;
            FractionalPart = 0;
        }

        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            int newIntegerPart = f1.IntegerPart + f2.IntegerPart;
            int newFractionalPart = f1.FractionalPart + f2.FractionalPart;

            if (newFractionalPart >= 1000)
            {
                newIntegerPart++;
                newFractionalPart -= 1000;
            }

            return new Fraction(newIntegerPart, newFractionalPart);
        }

        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            int newIntegerPart = f1.IntegerPart - f2.IntegerPart;
            int newFractionalPart = f1.FractionalPart - f2.FractionalPart;

            if (newFractionalPart < 0)
            {
                newIntegerPart--;
                newFractionalPart += 1000;
            }

            return new Fraction(newIntegerPart, newFractionalPart);
        }

        public static Fraction operator *(Fraction f1, Fraction f2)
        {
            int a = f1.IntegerPart * 1000 + f1.FractionalPart;
            int b = f2.IntegerPart * 1000 + f2.FractionalPart;

            int result = a * b / 1000;

            int newIntegerPart = result / 1000;
            int newFractionalPart = result % 1000;

            return new Fraction(newIntegerPart, newFractionalPart);
        }

        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            int a = f1.IntegerPart * 1000 + f1.FractionalPart;
            int b = f2.IntegerPart * 1000 + f2.FractionalPart;

            if (b == 0)
            {
                throw new DivideByZeroException(
                    "Division by zero is not allowed");
            }

            int result = a * 1000 / b;

            int newIntegerPart = result / 1000;
            int newFractionalPart = result % 1000;

            return new Fraction(newIntegerPart, newFractionalPart);
        }
 
        public override string ToString()
        {
            return $"{IntegerPart}.{FractionalPart:D3}";
        }
    }
}
