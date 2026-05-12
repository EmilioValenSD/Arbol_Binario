using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_8
{
    internal class Program
    {
        public static Arbol arbol = new Arbol();
        static void Main(string[] args)
        {
            int op;
            do
            {
                Console.Clear();

                Console.WriteLine("\nÁRBOL BINARIO");
                Console.WriteLine("1. Insertar número");
                Console.WriteLine("2. Listar InOrden");
                Console.WriteLine("3. Listar PreOrden");
                Console.WriteLine("4. Listar PostOrden");
                Console.WriteLine("0. Salir");
                Console.Write("Digite opción: ");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        InsertarNumero();
                        break;

                    case 2:
                        arbol.ImprimirInOrden();
                        break;

                    case 3:
                        arbol.ImprimirPreOrden();
                        break;

                    case 4:
                        arbol.ImprimirPostOrden();
                        break;

                    case 0:
                        Console.WriteLine("Programa finalizado");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta");
                        break;
                }

                if (op != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (op != 0);
            Console.ReadKey();
        }
        static void InsertarNumero()
        {
            Console.Write("Ingrese sueldo: ");
            double sueldo = double.Parse(Console.ReadLine());
            arbol.Insertar(sueldo);
        }
    }
}
