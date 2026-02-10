using System;
using Atividade_trinagulo;

class Program
{
    static void Main()
    {
        Triangulo x, y;
        x = new Triangulo();
        y = new Triangulo();
        Console.WriteLine("Entre com os valores de X");
        x.A = int.Parse(Console.ReadLine());
        x.B = int.Parse(Console.ReadLine());
        x.C = int.Parse(Console.ReadLine());


        Console.WriteLine("Entre com os valores de y");
        y.A = int.Parse(Console.ReadLine());
        y.B = int.Parse(Console.ReadLine());
        y.C = int.Parse(Console.ReadLine());

        double areaX = x.Area();
        double areaY = y.Area();

        Console.WriteLine("valor da area x:" + areaX);
        Console.WriteLine("valor da area y:" + areaY);
        if (areaX > areaY)
        {
            Console.WriteLine("Area x é maior");
        }
        else
        {
            Console.WriteLine("Area do Y é maior");
        }
    }
}