using Ejercicio9Cafetera;
class Program
{
    static void Main(string[] args)
    { Cafetera cafetera1 = new Cafetera(1000, 200);
        cafetera1.llenarCafetera();
        Console.WriteLine("Cafetera 1 (llena): " + cafetera1.CantidadActual + " ml.");

        Cafetera cafetera2 = new Cafetera(600, 500);
        cafetera2.servirTaza(150);
        Console.WriteLine("Cafetera 2 (luego de servir): " + cafetera2.CantidadActual + " ml.");
    }
}