double a = -1.5;
double b = 2.1;
double y;
double z = 2 * Math.Cos(a) * Math.Cos(a) - 1;
double c = z + b * 2;
double d = Math.Sin(b) * Math.Cos(a) + Math.Cos(b) * Math.Sin(a);
double e = b * d;
double f = a * Math.Cos(a);

y = (f + e) / c;

Console.WriteLine(y);