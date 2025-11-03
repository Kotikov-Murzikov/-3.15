
Console.Write("Введите номер ячейки: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = 1 + (y / 150);
double p = Math.Round(o, 0);
double n;
n = y - (p - 1) * 150;
double x;
x = (n / 15);
double b = Math.Round(x, 0);

Console.WriteLine($"Номер секции: {p}. Номер яруса: {b}.");