using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_8
{
    internal class Nodo
    {
        public double dato;
        public Nodo izquierda, derecha;
        public Nodo(double dato)
        {
            this.dato = dato;
            izquierda = null;
            derecha = null;
        }
    }
}
