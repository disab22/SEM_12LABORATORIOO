using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRAC_LAB
{
    internal class LIBRERIA
    {
        string[] nombres = new string[0];
        double[] precios = new double[0];
        int pos = 0;

        
        public void registrar()
        {
            string nom;
            double pre;

            while (true)
            {
                Console.Write("\nIngrese el nombre del libro: ");
                nom = Console.ReadLine();

                if (nom != "")
                    break;
                else
                    Console.WriteLine("El nombre no puede estar vacío!!!");
            }

            while (true)
            {
                Console.Write("Ingrese el precio del libro: ");
                if (double.TryParse(Console.ReadLine(), out pre) && pre > 0)
                    break;
                else
                    Console.WriteLine("Ingrese un precio válido (mayor que 0)!!!.");
            }

            
            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[pos] = nom;
            precios[pos] = pre;
            pos++;

            Console.WriteLine("\nLibro registrado correctamente :)))");
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }

        
        public void mostrar()
        {
            Console.WriteLine("\n=== LISTA DE LIBROS ===");
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            Console.WriteLine("POS\tNOMBRE\t\tPRECIO");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{i}\t{nombres[i]}\t\tS/ {precios[i]:0.00}");
            }
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }

      
        public void modificar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros para modificar.");
                return;
            }

            Console.Write("\nIngrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine();
            int indice = -1;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("\nEl libro no existe.");
                return;
            }

            Console.Write("Nuevo nombre (deje vacío si no desea cambiar): ");
            string nuevoNombre = Console.ReadLine();
            if (nuevoNombre != "")
                nombres[indice] = nuevoNombre;

            Console.Write("Nuevo precio (deje vacío si no desea cambiar): ");
            string entrada = Console.ReadLine();
            if (entrada != "" && double.TryParse(entrada, out double nuevoPrecio) && nuevoPrecio > 0)
                precios[indice] = nuevoPrecio;

            Console.WriteLine("\nLibro modificado correctamente.");
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }

        public void eliminar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros para eliminar.");
                return;
            }

            Console.Write("\nIngrese el nombre del libro a eliminar: ");
            string eli = Console.ReadLine();
            int indice = -1;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == eli.ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice != -1)
            {
                for (int j = indice; j < nombres.Length - 1; j++)
                {
                    nombres[j] = nombres[j + 1];
                    precios[j] = precios[j + 1];
                }

                Array.Resize(ref nombres, nombres.Length - 1);
                Array.Resize(ref precios, precios.Length - 1);
                pos--;

                Console.WriteLine("\nLibro eliminado correctamente.");
            }
            else
                Console.WriteLine("\nNo se puede eliminar porque el libro no existe.");
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}
