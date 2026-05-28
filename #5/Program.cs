using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Вариант 1");
        Console.WriteLine("Введите x: ");
        double x = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c: ");
        double c = Convert.ToDouble(Console.ReadLine());
        double L = Math.Sqrt(Math.Exp(x) - Math.Pow(Math.Cos(Math.Pow(x, 2) * Math.Pow(a, 3)), 4) - Math.Pow(Math.Atan(a - Math.Pow(x, 5)), 4)) / Math.Exp(Math.Sqrt(Math.Abs(a + x * Math.Pow(c, 4))));
        Console.WriteLine($"L = {L}");

        Console.WriteLine("Вариант 2");
        Console.WriteLine("Введите c1: ");
        double c1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x1: ");
        double x1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите t: ");
        double t = Convert.ToDouble(Console.ReadLine());
        double L1 = Math.Pow(1.0 / Math.Tan(c1), 2) + (2 * Math.Pow(x1, 2) + 5) / Math.Sqrt(c1 + t);
        Console.WriteLine($"L = {L1}");

        Console.WriteLine("Вариант 3");
        Console.WriteLine("Введите y: ");
        double y = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите h: ");
        double h = Convert.ToDouble(Console.ReadLine());
        double A = (Math.Tan(Math.Pow(y, 3) - Math.Pow(h, 4)) + Math.Pow(h, 2)) / (Math.Pow(Math.Sin(h), 3) + y);
        Console.WriteLine($"A = {A}");

        Console.WriteLine("Вариант 4");
        Console.WriteLine("Введите y1: ");
        double y1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x2: ");
        double x2 = Convert.ToDouble(Console.ReadLine());
        double F = Math.Sqrt(Math.Pow(2 + y1, 2) + Math.Pow(Math.Sin(y1 + 5), 1.0 / 7.0)) / (Math.Log(x2 + 1) - Math.Pow(y1, 3));
        Console.WriteLine($"F = {F}");

        Console.WriteLine("Вариант 5");
        Console.WriteLine("Введите x3: ");
        double x3 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите z: ");
        double z = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y2: ");
        double y2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c2: ");
        double c2 = Convert.ToDouble(Console.ReadLine());
        double G = (Math.Tan(Math.Pow(x3, 4) - 6) - Math.Pow(Math.Cos(z + x3 * y2), 2)) / (Math.Pow(Math.Cos(Math.Pow(x3, 3)), 4) * Math.Pow(c2, 2));
        Console.WriteLine($"G = {G}");

        Console.WriteLine("Вариант 6");
        Console.WriteLine("Введите x4: ");
        double x4 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a1: ");
        double a1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y3: ");
        double y3 = Convert.ToDouble(Console.ReadLine());
        double K = Math.Sqrt(x4 + b - a1) + Math.Log(y3) / Math.Atan(b + a1);
        Console.WriteLine($"K = {K}");

        Console.WriteLine("Вариант 7");
        Console.WriteLine("Введите x5: ");
        double x5 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y4: ");
        double y4 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a2: ");
        double a2 = Convert.ToDouble(Console.ReadLine());
        double D = (Math.Cos(Math.Pow(x5, 3) + 6)) - Math.Sin(y4 - a2) / (Math.Log(Math.Pow(x5, 4)) - 2 * Math.Pow(Math.Sin(x5), 5));
        Console.WriteLine($"D = {D}");

        Console.WriteLine("Вариант 8");
        Console.WriteLine("Введите a3: ");
        double a3 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y5: ");
        double y5 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c3: ");
        double c3 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x6: ");
        double x6 = Convert.ToDouble(Console.ReadLine());
        double P = (Math.Pow(a3, 5) + Math.Pow(Math.Sin(y5 - c3), 4)) / (Math.Pow(Math.Sin(x6 + y5), 3) + Math.Abs(x6 - y5));
        Console.WriteLine($"P = {P}");

        Console.WriteLine("Вариант 9");
        Console.WriteLine("Введите y6: ");
        double y6 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите d: ");
        double d = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x7: ");
        double x7 = Convert.ToDouble(Console.ReadLine());
        double R = (Math.Pow(Math.Cos(y6), 3) + 2 * d) / (Math.Exp(y6) + Math.Log(Math.Pow(Math.Sin(x7), 2) + 7.4));
        Console.WriteLine($"R = {R}");

        Console.WriteLine("Вариант 10");
        Console.WriteLine("Введите x8: ");
        double x8 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y7: ");
        double y7 = Convert.ToDouble(Console.ReadLine());
        double U = (Math.Exp(x8) + Math.Pow(Math.Cos(x8 - 4), 2)) / (Math.Atan(x8) + 5.2 * y7);
        Console.WriteLine($"U = {U}");

        Console.WriteLine("Вариант 11");
        Console.WriteLine("Введите y8: ");
        double y8 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x9: ");
        double x9 = Convert.ToDouble(Console.ReadLine());
        double I = (2.33 * Math.Log(Math.Sqrt(1 + Math.Pow(Math.Cos(y8), 2)))) / (Math.Exp(y8) + Math.Pow(Math.Sin(x9), 2));
        Console.WriteLine($"I = {I}");

        Console.WriteLine("Вариант 12");
        Console.WriteLine("Введите y9: ");
        double y9 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x10: ");
        double x10 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a5: ");
        double a5 = Convert.ToDouble(Console.ReadLine());
        double G1 = (Math.Pow(Math.Cos(Math.Abs(y9 + x10)), 3) - (x10 + y9)) / (Math.Pow(Math.Atan(x10 + a5), 4) * Math.Pow(x10, 5));
        Console.WriteLine($"G = {G1}");

        Console.WriteLine("Вариант 13");
        Console.WriteLine("Введите a6: ");
        double a6 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x11: ");
        double x11 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b1: ");
        double b1 = Convert.ToDouble(Console.ReadLine());
        double R1 = a6 / (x11 - a6) + (Math.Pow(b1, x11) + Math.Pow(Math.Cos(x11), 3)) / (Math.Pow(Math.Log10(a6), 3) + 4.5);
        Console.WriteLine($"R = {R1}");

        Console.WriteLine("Вариант 14");
        Console.WriteLine("Введите x12: ");
        double x12 = Convert.ToDouble(Console.ReadLine());
        double R2 = (Math.Pow(Math.Sin(Math.Pow(x12, 2) + 4), 3) + 4.3) / Math.Pow(Math.Sin(Math.Pow(x12, 4)), 3);
        Console.WriteLine($"R = {R2}");

        Console.WriteLine("Вариант 15");
        Console.WriteLine("Введите m: ");
        double m = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y10: ");
        double y10 = Convert.ToDouble(Console.ReadLine());
        double N = (Math.Pow(m, 2) + 2.8 * m + 0.355) / (Math.Cos(2 * y10) + 3.6);
        Console.WriteLine($"N = {N}");

        Console.WriteLine("Вариант 16");
        Console.WriteLine("Введите x13: ");
        double x13 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y11: ");
        double y11 = Convert.ToDouble(Console.ReadLine());
        double P1 = (Math.Pow(Math.Sin(x13), 3) + Math.Log(2 * y11 + 3 * x13)) / (Math.Exp(x13) + Math.Sqrt(x13));
        Console.WriteLine($"P = {P1}");

        Console.WriteLine("Вариант 17");
        Console.WriteLine("Введите x14: ");
        double x14 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b2: ");
        double b2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a7: ");
        double a7 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y12: ");
        double y12 = Convert.ToDouble(Console.ReadLine());
        double I1 = (Math.Sqrt(x14 + b2 - a7 + Math.Log(y12))) / Math.Atan(b2 + a7);
        Console.WriteLine($"I = {I1}");

        Console.WriteLine("Вариант 18");
        Console.WriteLine("Введите y13: ");
        double y13 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите t1: ");
        double t1 = Convert.ToDouble(Console.ReadLine());
        double S = (4.351 * Math.Pow(y13, 3) + 2 * t1 * Math.Log(t1)) / Math.Sqrt(Math.Cos(2 * y13) + 4.351);
        Console.WriteLine($"S = {S}");

        Console.WriteLine("Вариант 19");
        Console.WriteLine("Введите K: ");
        double K19 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a8: ");
        double a8 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x15: ");
        double x15 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b6: ");
        double b6 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y14: ");
        double y14 = Convert.ToDouble(Console.ReadLine());
        double D19 = (Math.Pow(K19, -Math.Asin(x15)) - a8 * Math.Sqrt(6) - Math.Cos(3 * a8 * b6)) / Math.Pow(Math.Sin(a8 * Math.Asin(x15) + Math.Log(y14)), 2);
        Console.WriteLine($"D = {D19}");

        Console.WriteLine("Вариант 20");
        Console.WriteLine("Введите y15: ");
        double y15 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x16: ");
        double x16 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b3: ");
        double b3 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c4: ");
        double c4 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a9: ");
        double a9 = Convert.ToDouble(Console.ReadLine());
        double U1 = (Math.Pow(Math.Tan(y15), 3) + Math.Pow(Math.Sin(x16), 5) * Math.Sqrt(b3 - c4)) / Math.Sqrt(a9 - b3 + c4);
        Console.WriteLine($"U = {U1}");

        Console.WriteLine("Вариант 21");
        Console.WriteLine("Введите z1: ");
        double z1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x17: ");
        double x17 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a10: ");
        double a10 = Convert.ToDouble(Console.ReadLine());
        double N1 = Math.Sqrt(z1 + Math.Sqrt(z1 * x17)) / (Math.Exp(x17) + Math.Pow(a10, 5) * Math.Atan(x17));
        Console.WriteLine($"N = {N1}");

        Console.WriteLine("Вариант 22");
        Console.WriteLine("Введите x18: ");
        double x18 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y16: ");
        double y16 = Convert.ToDouble(Console.ReadLine());
        double F1 = Math.Cos(Math.Pow(x18, 2) + 2) + (3.5 * Math.Pow(x18, 2) + 1) / Math.Pow(Math.Cos(y16), 2);
        Console.WriteLine($"F = {F1}");

        Console.WriteLine("Вариант 23");
        Console.WriteLine("Введите x19: ");
        double x19 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите z2: ");
        double z2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите b4: ");
        double b4 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a11: ");
        double a11 = Convert.ToDouble(Console.ReadLine());
        double F2 = (Math.Sqrt(Math.Abs(x19) + Math.Pow(Math.Cos(x19), 3) + Math.Pow(z2, 4))) / (Math.Log(x19) - Math.Asin(b4 * x19 - a11));
        Console.WriteLine($"F = {F2}");

        Console.WriteLine("Вариант 24");
        Console.WriteLine("Введите b5: ");
        double b5 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x20: ");
        double x20 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите a12: ");
        double a12 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите z3: ");
        double z3 = Convert.ToDouble(Console.ReadLine());
        double f1 = (Math.Pow(Math.Cos(b5 * Math.Pow(x20, 5)), 7) - (Math.Pow(Math.Sin(a12), 2) + Math.Pow(Math.Cos(x20), 3) + Math.Pow(z3, 5) - Math.Pow(a12, 2))) / (Math.Asin(Math.Pow(a12, 2)) + Math.Acos(Math.Pow(x20, 7) - Math.Pow(a12, 2)));
        Console.WriteLine($"f = {f1}");

        Console.WriteLine("Вариант 25");
        Console.WriteLine("Введите a13: ");
        double a13 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y17: ");
        double y17 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите z4: ");
        double z4 = Convert.ToDouble(Console.ReadLine());
        double J = (Math.Pow(1.0 / Math.Tan(Math.Pow(a13, 3)), 3) + Math.Pow(Math.Atan(a13), 2)) / Math.Sqrt(Math.Pow(y17, 3) * z4);
        Console.WriteLine($"J = {J}");

        Console.WriteLine("Вариант 26");
        Console.WriteLine("Введите x21: ");
        double x21 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y18: ");
        double y18 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите k: ");
        double k = Convert.ToDouble(Console.ReadLine());
        double U2 = (Math.Log(Math.Pow(x21, 3) + y18) - Math.Pow(y18, 4)) / (Math.Exp(y18) + 5.4 * Math.Pow(k, 3));
        Console.WriteLine($"U = {U2}");

        Console.WriteLine("Вариант 27");
        Console.WriteLine("Введите a14: ");
        double a14 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x22: ");
        double x22 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y19: ");
        double y19 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c5: ");
        double c5 = Convert.ToDouble(Console.ReadLine());
        double P2 = (Math.Pow(a14, 5) + Math.Acos(a14 + Math.Pow(x22, 3)) - Math.Pow(Math.Sin(y19 - c5), 4)) / (Math.Pow(Math.Sin(x22 + y19), 3) + Math.Abs(x22 - y19));
        Console.WriteLine($"P = {P2}");

        Console.WriteLine("Вариант 28");
        Console.WriteLine("Введите x23: ");
        double x23 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите z5: ");
        double z5 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите y20: ");
        double y20 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите c6: ");
        double c6 = Convert.ToDouble(Console.ReadLine());
        double G2 = (Math.Tan(Math.Pow(x23, 4) - 6) - Math.Pow(Math.Cos(x23), 3 * x23) * (z5 + Math.Pow(x23, 3)) * y20) / Math.Pow(Math.Cos(Math.Pow(x23, 3) * c6), 2);
        Console.WriteLine($"G = {G2}");

        Console.WriteLine("Вариант 29");
        Console.WriteLine("Введите y21: ");
        double y21 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите d1: ");
        double d1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите x24: ");
        double x24 = Convert.ToDouble(Console.ReadLine());
        double R3 = (Math.Pow(Math.Cos(y21), 2) + 2.4 * d1) / (Math.Exp(y21) + Math.Log(Math.Pow(Math.Sin(x24), 2) + 6));
        Console.WriteLine($"R = {R3}");

        Console.WriteLine("Вариант 30");
        Console.WriteLine("Введите x25: ");
        double x25 = Convert.ToDouble(Console.ReadLine());
        double K1 = Math.Sqrt(Math.Pow(3 + x25, 6) - Math.Log(x25)) / (Math.Exp(0) + Math.Asin(6 * Math.Pow(x25, 2)));
        Console.WriteLine($"K = {K1}");
    }
}