using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejersemana12
{
    internal class Libreria
    {
        string[] nombres = new string[0];
        decimal[] precios = new decimal[0];
        int pos = 0;

        public void registrar()
        {
            string nom;
            decimal prec;

            while (true)
            {
                Console.Write("\nIngrese el nombre del libro: ");
                nom = Console.ReadLine();

                if (nom == null || nom.Trim() == "")
                {
                    Console.WriteLine("El nombre no puede estar vacío.\n");
                    continue;
                }

                bool existe = false;
                for (int i = 0; i < pos; i++)
                {
                    if (nombres[i].ToLower() == nom.ToLower())
                    {
                        existe = true;
                        break;
                    }
                }

                if (existe)
                    Console.WriteLine("El libro ya existe, ingrese otro nombre.\n");
                else
                    break;
            }

            while (true)
            {
                Console.Write("Ingrese el precio del libro: ");
                if (decimal.TryParse(Console.ReadLine(), out prec) && prec > 0 && prec <= 1000)
                    break;
                else
                    Console.WriteLine("Ingrese un precio válido (mayor que 0 y menor o igual a 1000).\n");
            }

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);
            nombres[pos] = nom.Trim();
            precios[pos] = prec;
            pos++;

            Console.WriteLine("\nLibro registrado correctamente!");
        }

        public void mostrar()
        {
            if (pos == 0)
            {
                Console.WriteLine("\nNo hay libros registrados.");
                return;
            }

            Console.WriteLine("\nPOS\tNOMBRE\t\tPRECIO");
            for (int i = 0; i < pos; i++)
            {
                Console.WriteLine($"{i + 1}\t{nombres[i]}\t\tS/ {precios[i]:0.00}");
            }
        }

        public void modificar()
        {
            if (pos == 0)
            {
                Console.WriteLine("\nNo hay libros para modificar.");
                return;
            }

            Console.Write("\nIngrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < pos; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("\nLibro no encontrado.");
                return;
            }

            string nuevoNom;
            decimal nuevoPrecio;

            while (true)
            {
                Console.Write("Ingrese el nuevo nombre del libro: ");
                nuevoNom = Console.ReadLine();

                if (nuevoNom == null || nuevoNom.Trim() == "")
                {
                    Console.WriteLine("El nombre no puede estar vacío.\n");
                    continue;
                }

                bool duplicado = false;
                for (int i = 0; i < pos; i++)
                {
                    if (i != indice && nombres[i].ToLower() == nuevoNom.ToLower())
                    {
                        duplicado = true;
                        break;
                    }
                }

                if (duplicado)
                    Console.WriteLine("Ya existe un libro con ese nombre.\n");
                else
                    break;
            }

            while (true)
            {
                Console.Write("Ingrese el nuevo precio: ");
                if (decimal.TryParse(Console.ReadLine(), out nuevoPrecio) && nuevoPrecio > 0 && nuevoPrecio <= 1000)
                    break;
                else
                    Console.WriteLine("Ingrese un precio válido (mayor que 0 y menor o igual a 1000).\n");
            }

            nombres[indice] = nuevoNom.Trim();
            precios[indice] = nuevoPrecio;

            Console.WriteLine("\nLibro modificado correctamente!");
        }
        public void eliminar()
        {
            if (pos == 0)
            {
                Console.WriteLine("\nNo hay libros para eliminar.");
                return;
            }

            Console.Write("\nIngrese el nombre del libro a eliminar: ");
            string eli = Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < pos; i++)
            {
                if (nombres[i].ToLower() == eli.ToLower())
                {
                    indice = i;
                    break;
                }
            }
            if (indice == -1)
            {
                Console.WriteLine("\nLibro no encontrado.");
                return;
            }
            for (int i = indice; i < pos - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }
            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);
            pos--;

            Console.WriteLine("\nLibro eliminado correctamente!");
        }
    }
}
