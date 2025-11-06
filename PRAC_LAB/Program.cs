using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRAC_LAB
{
    internal class Program
    {
        static void Main(string[] args)
        {

            LIBRERIA e = new LIBRERIA();
            byte opcion;
            
            do
            {
                Console.Clear();
                Console.WriteLine("\n===== MENÚ LIBRERÍA =====");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Mostrar libros");
                Console.WriteLine("3. Modificar libro");
                Console.WriteLine("4. Eliminar libro");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!byte.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nIngrese una opción válida.\n");
                    continue;
                }

                switch (opcion)
                {
                    case 0: return;
                    case 1: e.registrar(); break;
                    case 2: e.mostrar(); break;
                    case 3: e.modificar(); break;
                    case 4: e.eliminar(); break;
                    default: Console.WriteLine("\nOpción no válida."); break;
                }

            } while (opcion != 5);
        }
    }
}

