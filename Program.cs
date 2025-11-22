using System;

namespace serie_Program
{
    class Program
    {
        const string Nombre = "Alexándra Pahola Zamora Chávez";
        const string Carne = "1790-25-29636";
        const string DPI = "3090313540609";
        const string FechaNac = "29/01/2006";

        static void Main(string[] args)
        {
            string repetir = "S";

            while (repetir.ToUpper() == "S")
            {
                Console.Clear();
                MostrarMenu();

                Console.Write("Seleccione una opción: ");
                int opcion = int.Parse(Console.ReadLine());

                Console.WriteLine();

                EjecutarOpcion(opcion);

                if (opcion == 6)
                    return;

                Console.Write("\n¿Desea realizar otra operación? (S/N): ");
                repetir = Console.ReadLine();
            }
        }

        
        //  Menú principal
        
        static void MostrarMenu()
        {
            Console.WriteLine(" MENÚ PRINCIPAL.....\n");
            Console.WriteLine("1. Mostrar Nombre Completo");
            Console.WriteLine("2. Mostrar Carné");
            Console.WriteLine("3. Mostrar DPI");
            Console.WriteLine("4. Mostrar Fecha de Nacimiento");
            Console.WriteLine("5. Calcular Factorial");
            Console.WriteLine("6. Salir\n");
        }

        
        //  Ejecuta una opción
        
        static void EjecutarOpcion(int opcion)
        {
            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Nombre Completo: {Nombre}");
                    break;

                case 2:
                    Console.WriteLine($"Carné: {Carne}");
                    break;

                case 3:
                    Console.WriteLine($"DPI: {DPI}");
                    break;

                case 4:
                    Console.WriteLine($"Fecha de Nacimiento: {FechaNac}");
                    break;

                case 5:
                    CalcularFactorialMenu();
                    break;

                case 6:
                    Console.WriteLine("Gracias por usar el sistema.");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }

        
        //  Pide número y calcula factorial
        
        static void CalcularFactorialMenu()
        {
            Console.Write("Ingrese un número entero positivo: ");
            int numero = int.Parse(Console.ReadLine());

            while (numero <= 0)
            {
                Console.Write("Número inválido. Ingrese un entero positivo: ");
                numero = int.Parse(Console.ReadLine());
            }

            int resultado = Factorial(numero);
            Console.WriteLine($"\nEl factorial del número {numero} es: {resultado}");
        }

        
        //  Función recursiva factorial
        
        static int Factorial(int n)
        {
            return (n == 1) ? 1 : n * Factorial(n - 1);
        }
    }
}