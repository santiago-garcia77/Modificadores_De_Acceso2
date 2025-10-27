using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modificadores_De_Acceso2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Ejercicio 1:

            //Console.WriteLine("=== SISTEMA DE MANTENIMIENTO TRANSMOVIL S.A. ===\n");

            //// Crear objetos de vehículos
            //Vehiculo vehiculo1 = new Vehiculo("Toyota", "Hilux", 45000);
            //Vehiculo vehiculo2 = new Vehiculo("Nissan", "Frontier", 32000);

            //// Crear objeto camión
            //Camion camion1 = new Camion("Mercedes-Benz", "Actros", 85000, 15.5);

            //// Mostrar información de los vehículos
            //Console.WriteLine("--- INFORMACIÓN DE VEHÍCULOS ---");
            //vehiculo1.MostrarInformacion();
            //Console.WriteLine();
            //vehiculo2.MostrarInformacion();
            //Console.WriteLine();
            //camion1.MostrarInformacion();
            //Console.WriteLine();

            //// Mostrar costos de mantenimiento
            //Console.WriteLine("--- COSTOS DE MANTENIMIENTO ---");
            //Console.WriteLine($"Costo mantenimiento {vehiculo1.Marca} {vehiculo1.Modelo}: ${vehiculo1.ObtenerCostoMantenimiento():F2}");
            //Console.WriteLine($"Costo mantenimiento {vehiculo2.Marca} {vehiculo2.Modelo}: ${vehiculo2.ObtenerCostoMantenimiento():F2}");
            //Console.WriteLine($"Costo mantenimiento {camion1.Marca} {camion1.Modelo}: ${camion1.ObtenerCostoMantenimiento():F2}");

            //// Demostrar actualización de kilometraje
            //Console.WriteLine("\n--- ACTUALIZACIÓN DE KILOMETRAJE ---");
            //vehiculo1.ActualizarKilometraje(48000);

            //Console.WriteLine("\nPresione cualquier tecla para salir...");
            //Console.ReadKey();





            //----------------------------------------------------------------------

            //Ejercicio 2:
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE EMPLEADOS - TECHGLOBAL ===\n");

            // Actividad 5: Instanciar varios empleados
            Empleado empleado1 = new Empleado("María González", "Desarrollador", 3500);
            Empleado empleado2 = new Empleado("Carlos Rodríguez", "Diseñador", 3200);
            Empleado empleado3 = new Empleado("Ana López", "Analista", 3800);

            // Crear objeto gerente
            Gerente gerente1 = new Gerente("Roberto Silva", "Gerente de Proyectos", 6000, "Tecnología");

            // Mostrar información de los empleados
            Console.WriteLine("--- INFORMACIÓN DE EMPLEADOS ---");
            empleado1.MostrarInformacionGeneral();
            Console.WriteLine($"Bono: ${empleado1.CalcularBono():F2}");
            Console.WriteLine();

            empleado2.MostrarInformacionGeneral();
            Console.WriteLine($"Bono: ${empleado2.CalcularBono():F2}");
            Console.WriteLine();

            empleado3.MostrarInformacionGeneral();
            Console.WriteLine($"Bono: ${empleado3.CalcularBono():F2}");
            Console.WriteLine();

            // Mostrar información del gerente
            Console.WriteLine("--- INFORMACIÓN DEL GERENTE ---");
            gerente1.MostrarInformacionCompleta();
            Console.WriteLine();

            // Demostrar modificación de salario (área administrativa)
            Console.WriteLine("--- ACTUALIZACIÓN DE SALARIO ---");
            empleado1.ActualizarSalario(3700, "ADMIN123"); // Con clave correcta
            empleado1.ActualizarSalario(4000, "CLAVEERRONEA"); // Con clave incorrecta

            // Mostrar bonos comparativos
            Console.WriteLine("\n--- COMPARATIVA DE BONOS ---");
            Console.WriteLine($"Bono empleado regular: ${empleado1.CalcularBono():F2}");
            Console.WriteLine($"Bono gerente: ${gerente1.CalcularBono():F2}");
            Console.WriteLine($"Diferencia: ${gerente1.CalcularBono() - empleado1.CalcularBono():F2}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}

    