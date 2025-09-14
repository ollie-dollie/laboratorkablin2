Console.WriteLine("Введите кооринаты для точки A(x1;y1)");
double x1 = Convert.ToDouble(Console.ReadLine());
double y1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите кооринаты для точки B(x2;y2)");
double x2 = Convert.ToDouble(Console.ReadLine());
double y2 = Convert.ToDouble(Console.ReadLine());
double d1 = Convert.ToDouble(Math.Sqrt(x1 * x1 + y1 * y1));
double d2 = Convert.ToDouble(Math.Sqrt(x2 * x2 + y2 * y2));
if (d1 > d2)
{
    Console.WriteLine("Точка B ближе к началу координат");
}
else if (d1 < d2)
{
    Console.WriteLine("Точка A ближе к началу координат");
}
else
{
    Console.WriteLine("Точки равноудалены");
}
