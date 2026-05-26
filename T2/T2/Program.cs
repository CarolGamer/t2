
using System;

namespace T2
{
    internal class Program
    {
        private static void Main()
        {
            ARBOLBBP arbolEmpleados = new ARBOLBBP();
            while (true)
            {
                Console.WriteLine("Menú:");
                Console.WriteLine("1) Agregar");
                Console.WriteLine("2) Listar1 (InOrden por código)");
                Console.WriteLine("3) Listar2 (PosOrden por antigüedad)");
                Console.WriteLine("4) Mayores de cierta Antiguedad");
                Console.WriteLine("5) Penultimo");
                Console.WriteLine("9) Fin");
                Console.Write("Opción: ");
                var opcion = Console.ReadLine()?.Trim();
                
                switch (opcion)
                {
                    case "1":
                        AgregarEmpleado(arbolEmpleados);
                        break; 
                    case "2":
                        Console.WriteLine("Listado (InOrden por el código):");
                        arbolEmpleados.MuestraInCodigo();
                       
                        break;
                    case "3":
                        Console.WriteLine("Listado (PosOrden por la antigüedad):");
                        arbolEmpleados.MuestraPosAntiguedad();
                        
                        break;
                    case "4":
                        Console.Write("Inserte la antiguedad (entero): ");
                        if (int.TryParse(Console.ReadLine(), out int antig))
                        {
                            int cantidad = arbolEmpleados.MayoresA(antig);
                            Console.WriteLine($"Cantidad de empleados con antiguedad > {antig}: {cantidad}");
                        }
                        else
                        {
                            Console.WriteLine("La Antiguedad no es correcta.");
                        }
                        
                        break;
                    case "5":
                        Console.WriteLine("El codigo indica el penultimo empleado:");
                        Console.WriteLine(arbolEmpleados.Penultimo());
                        
                        break;
                    case "9":
                        Console.WriteLine("Fin.");
                        return;
                    default:
                        Console.WriteLine("Alternativa no reconocida.");
                        
                        break;
                }
            }
        }

        private static void AgregarEmpleado(ARBOLBBP arbol)
        {
            Console.Write(" el Código (entero): ");
            if (!int.TryParse(Console.ReadLine(), out int codigo))
            {
                Console.WriteLine(" El Código no es correcto.");
               
                return;
            }

            Console.Write("Nombre: ");
            string? nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Antiguedad (entero): ");
            if (!int.TryParse(Console.ReadLine(), out int antiguedad))
            {
                Console.WriteLine("Antiguedad incorrecta.");
                
                return;
            }

            Empleado emp = new Empleado(codigo, nombre, antiguedad);
            arbol.Agrega(emp);
            Console.WriteLine("Empleado correctamente agregado.");
            
        }

     
        
    }
}   