//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Modificadores_De_Acceso2
//{
//    // Clase base Vehiculo
//    public class Vehiculo
//    {
//        // Atributos privados
//        private string marca;
//        private string modelo;
//        private double kilometraje;

//        // Constructor
//        public Vehiculo(string marca, string modelo, double kilometraje)
//        {
//            this.marca = marca;
//            this.modelo = modelo;
//            this.kilometraje = kilometraje;
//        }

//        // Propiedades públicas para acceso de solo lectura
//        public string Marca
//        {
//            get { return marca; }
//        }

//        public string Modelo
//        {
//            get { return modelo; }
//        }

//        public double Kilometraje
//        {
//            get { return kilometraje; }
//        }

//        // Método público para mostrar información
//        public void MostrarInformacion()
//        {
//            Console.WriteLine($"Vehículo: {marca} {modelo}");
//            Console.WriteLine($"Kilometraje: {kilometraje} km");
//        }

//        // Método público que utiliza el método protegido
//        public virtual double ObtenerCostoMantenimiento()
//        {
//            return CalcularCostoMantenimiento();
//        }

//        // Método protegido para cálculo interno
//        protected virtual double CalcularCostoMantenimiento()
//        {
//            // Fórmula base: $0.10 por cada kilómetro
//            return kilometraje * 0.10;
//        }

//        // Método para modificar kilometraje (solo el sistema puede hacerlo)
//        public void ActualizarKilometraje(double nuevoKilometraje)
//        {
//            if (nuevoKilometraje >= kilometraje)
//            {
//                kilometraje = nuevoKilometraje;
//                Console.WriteLine($"Kilometraje actualizado a: {kilometraje} km");
//            }
//            else
//            {
//                Console.WriteLine("Error: El nuevo kilometraje no puede ser menor al actual.");
//            }
//        }
//    }

//    // Subclase Camion que hereda de Vehiculo
//    public class Camion : Vehiculo
//    {
//        // Atributo adicional para camiones
//        private double capacidadCarga; // en toneladas

//        // Constructor
//        public Camion(string marca, string modelo, double kilometraje, double capacidadCarga)
//            : base(marca, modelo, kilometraje)
//        {
//            this.capacidadCarga = capacidadCarga;
//        }

//        // Propiedad para capacidad de carga
//        public double CapacidadCarga
//        {
//            get { return capacidadCarga; }
//        }

//        // Sobrescribir el método para mostrar información
//        public new void MostrarInformacion()
//        {
//            base.MostrarInformacion();
//            Console.WriteLine($"Capacidad de carga: {capacidadCarga} toneladas");
//            Console.WriteLine($"Tipo: Camión");
//        }

//        // Sobrescribir el método protegido para cálculo específico de camiones
//        protected override double CalcularCostoMantenimiento()
//        {
//            // Para camiones: costo base + adicional por capacidad de carga
//            double costoBase = base.CalcularCostoMantenimiento();
//            double adicionalCarga = capacidadCarga * 25; // $25 por tonelada
//            return costoBase + adicionalCarga;
//        }
//    }
//}