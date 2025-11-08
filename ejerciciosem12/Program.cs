using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejersemana12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Libreria lib = new Libreria();

            do
            {
                Console.Clear();
                Console.WriteLine("***** SISTEMA DE REGISTRO DE LIBROS *****\n");
                Console.WriteLine("*** Menú de opciones ***");
                Console.WriteLine("* 1. Registrar libro      *");
                Console.WriteLine("* 2. Mostrar libros       *");
                Console.WriteLine("* 3. Modificar libro      *");
                Console.WriteLine("* 4. Eliminar libro       *");
                Console.WriteLine("* 0. Salir                *");
                Console.WriteLine("***************************");

                int opc;
                while (true)
                {
                    Console.Write("\nIngrese una opción: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else
                        Console.WriteLine("Ingrese una opción válida entre 0 y 4.\n");
                }

                switch (opc)
                {
                    case 0: return;
                    case 1: lib.registrar(); break;
                    case 2: lib.mostrar(); break;
                    case 3: lib.modificar(); break;
                    case 4: lib.eliminar(); break;
                }

                while (true)
                {
                    Console.Write("\n¿Desea continuar? (s/n): ");
                    conti = Console.ReadLine().ToLower();
                    if (conti == "s" || conti == "n") break;
                    else Console.WriteLine("Ingrese solo 's' o 'n'!\n");
                }

            } while (conti == "s");
        }
    }
}
