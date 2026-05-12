using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Semana_8
{
    internal class Arbol
    {
        Nodo raiz;
        public Arbol()
        {
            raiz = null;
        }
        public void Insertar(double info)
        {
            Nodo nuevo = new Nodo(info);
            nuevo.dato = info;
            nuevo.izquierda = null;
            nuevo.derecha = null;
            if(raiz == null)
            {
                raiz = nuevo;
            }
            else 
            {
                Nodo anterior = null;
                Nodo valor = raiz;

                while (valor != null)
                {
                    anterior = valor;
                    if (info < valor.dato)
                    {
                        valor = valor.izquierda;
                    }
                    else
                    {
                        valor = valor.derecha;
                    }
                }
                if (info < anterior.dato)
                {
                    anterior.izquierda = nuevo;
                }
                else anterior.derecha = nuevo;
            }
        }
        private void InOrden(Nodo valor)
        {
            if(valor != null)
            {
                InOrden(valor.izquierda);
                Console.Write(valor.dato + " ");
                InOrden(valor.derecha);
            }
        }
        public void ImprimirInOrden()
        {
            Console.WriteLine("\nRecorrido InOrden");
            InOrden(raiz);
            Console.WriteLine();
        }
        private void PreOrden(Nodo valor)
        {
            if(valor != null)
            {
                Console.Write(valor.dato + " ");
                PreOrden(valor.izquierda);
                PreOrden(valor.derecha);
            }
        }
        public void ImprimirPreOrden()
        {
            Console.WriteLine("\nRecorrido PreOrden:");
            PreOrden(raiz);
            Console.WriteLine();
        }
        private void PostOrden(Nodo valor)
        {
            if(valor != null)
            {
                PostOrden(valor.izquierda);
                PostOrden(valor.derecha);
                Console.Write(valor.dato + " ");
            }
        }
        public void ImprimirPostOrden()
        {
            Console.WriteLine("\nRecorrido PostOrden:");
            PostOrden(raiz);
            Console.WriteLine();
        }
    }
}
