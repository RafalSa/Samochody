using System;

namespace VehiclesApp
{
    public class Vehicles
    {
        protected string name;
        protected string manufacturer;
        protected string id;
        protected double mileage;
        protected int years;

        public void read()
        {
            Console.WriteLine("\n--- Wprowadzanie danych podstawowych pojazdu ---");
            Console.Write("Podaj nazwę (model): ");
            name = Console.ReadLine();

            Console.Write("Podaj producenta (markę): ");
            manufacturer = Console.ReadLine();

            Console.Write("Podaj ID (np. numer rejestracyjny lub VIN): ");
            id = Console.ReadLine();

            Console.Write("Podaj przebieg (w km): ");
            double.TryParse(Console.ReadLine(), out mileage);

            Console.Write("Podaj wiek (w latach): ");
            int.TryParse(Console.ReadLine(), out years);
        }

        public void show()
        {
            Console.WriteLine("\n--- Dane pojazdu ---");
            Console.WriteLine($"Nazwa:       {name}");
            Console.WriteLine($"Producent:   {manufacturer}");
            Console.WriteLine($"ID:          {id}");
            Console.WriteLine($"Przebieg:    {mileage} km");
            Console.WriteLine($"Wiek:        {years} lat(a)");
        }
    }

    public class Cars : Vehicles
    {
        protected string engine;
        protected string color;

        public void read1()
        {
            read();

            Console.WriteLine("--- Wprowadzanie dodatkowych danych samochodu ---");
            Console.Write("Podaj silnik (np. 1.9 TDI): ");
            engine = Console.ReadLine();

            Console.Write("Podaj kolor: ");
            color = Console.ReadLine();
        }

        public void show1()
        {
            show();

            Console.WriteLine("--- Dodatkowe dane samochodu ---");
            Console.WriteLine($"Silnik:      {engine}");
            Console.WriteLine($"Kolor:       {color}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine(" SYSTEM ZARZĄDZANIA POJAZDAMI");
            Console.WriteLine("=================================");

            Cars myCar = new Cars();

            myCar.read1();
            myCar.show1();

            Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
            Console.ReadKey();
        }
    }
}