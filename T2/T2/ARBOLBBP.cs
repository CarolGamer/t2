using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class ARBOLBBP
    {
        private NodoP Primero { get; set; }

        public ARBOLBBP()
        {
            Primero = null;
        }

        public void Agrega(Empleado empleado)
        {
            if (empleado == null)
            {
                return;
            }
            NodoP nuevo = new NodoP(empleado);
            if (Primero == null)
            {
                Primero = nuevo;
                return;
            }
            NodoP actual = Primero;
            while (true)
            {
                if (empleado.codigo < actual.Valor.codigo)
                {
                    if (actual.Izqu == null)
                    {
                        actual.Izqu = nuevo;
                        break;
                    }
                    actual = actual.Izqu;
                }
                else
                {
                    if (actual.Dere == null)
                    {
                        actual.Dere = nuevo;
                        return;
                    }
                    actual = actual.Dere;
                }
            }
        }


        public void MuestraInCodigo()
        {
            if (Primero == null)
            {
                Console.WriteLine("Árbol vacío.");
                return;
            }
            InOrden(Primero);
        }

        private void InOrden(NodoP nodo)
        {
            if (nodo == null) return;
            InOrden(nodo.Izqu);
            Console.WriteLine(nodo.Valor);
            InOrden(nodo.Dere);
        }

        public void MuestraPosAntiguedad()
        {
            if (Primero == null)
            {
                Console.WriteLine("Árbol vacío.");
                return;
            }
            PosOrden(Primero);
        }

        private void PosOrden(NodoP nodo)
        {
            if (nodo == null) return;
            PosOrden(nodo.Izqu);
            PosOrden(nodo.Dere);

            Console.WriteLine(nodo.Valor);
        }


        public int MayoresA(int Antiguedad)
        {
            return ContarMayores(Primero, Antiguedad);
        }

        private int ContarMayores(NodoP nodo, int antig)
        {
            if (nodo == null) return 0;
            int count = 0;
            if (nodo.Valor != null && nodo.Valor.Antiguedad > antig) count = 1;
            return count + ContarMayores(nodo.Izqu, antig) + ContarMayores(nodo.Dere, antig);
        }
       
        public string Penultimo()
        {
            if (Primero == null)
            {
                return "Árbol vacío.";
            }

            NodoP padre = null;
            NodoP actual = Primero;

          
            while (actual.Dere != null)
            {
                padre = actual;
                actual = actual.Dere;
            }

            
            if (actual.Izqu != null)
            {
                NodoP p = actual.Izqu;
                while (p.Dere != null)
                {
                    p = p.Dere;
                }
                return p.Valor?.ToString() ?? "El lugar que queda Penultimo esta vacio";
            }

          
            if (padre != null)
            {
                return padre.Valor?.ToString() ?? "El lugar que queda Penultimo esta vacio";
            }

            return "No existe penúltimo (solo un empleado).";
        }
    
}

}

