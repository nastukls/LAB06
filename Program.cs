
using LAB06;

Fraction f1 = new Fraction(12, 345);
Fraction f2 = new Fraction(3, 210);
Fraction f3 = new Fraction(5, 7);
Fraction f4 = new Fraction(7);

Console.WriteLine(f1);
Console.WriteLine(f2);
Console.WriteLine(f3);
Console.WriteLine(f4);

f3.FractionalPart = 25;
Console.WriteLine(f3);

Fraction f5 = f1 + f2;
Console.WriteLine(f5);

Fraction f6 = f1 - f2;
Console.WriteLine(f6);

Fraction f7 = f1 * f2;
Console.WriteLine(f7);

Fraction f8 = f1 / f2;
Console.WriteLine(f8);

