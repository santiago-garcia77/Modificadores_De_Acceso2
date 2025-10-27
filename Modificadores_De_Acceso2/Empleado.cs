using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Modificadores_De_Acceso2
{
    public class Empleado
    {
        private string nombre;
        private string cargo;
        private double salario;

        public Empleado(string nombre, string cargo, double salario)
        {
            this.nombre = nombre;
            this.cargo = cargo;
            this.salario = salario;
        }

        // Propiedades públicas para acceso de solo lectura
        public string Nombre
        {
            get { return nombre; }
        }

        public string Cargo
        {
            get { return cargo; }
        }

        // El salario solo tiene get público, no set
        public double Salario
        {
            get { return salario; }
        }

        // Método público para mostrar información general
        public void MostrarInformacionGeneral()
        {
            Console.WriteLine($"Empleado: {nombre}");
            Console.WriteLine($"Cargo: {cargo}");
            Console.WriteLine($"Salario Base: ${salario:F2}");
        }

        // Método privado para modificar salario (solo área administrativa)
        private void ModificarSalario(double nuevoSalario)
        {
            if (nuevoSalario > 0)
            {
                salario = nuevoSalario;
                Console.WriteLine($"Salario actualizado a: ${salario:F2}");
            }
            else
            {
                Console.WriteLine("Error: El salario debe ser mayor a 0.");
            }
        }

        // Método público que usa el método privado (simula área administrativa)
        public void ActualizarSalario(double nuevoSalario, string claveAdmin)
        {
            if (claveAdmin == "ADMIN123")
            {
                ModificarSalario(nuevoSalario);
            }
            else
            {
                Console.WriteLine("Error: No tiene permisos para modificar salarios.");
            }
        }

        // Método protegido para consultar salario desde subclases
        protected double ObtenerSalario()
        {
            return salario;
        }

        // Método virtual para cálculo de bono (puede ser sobrescrito)
        public virtual double CalcularBono()
        {
            // Bono base del 5% del salario
            return salario * 0.05;
        }
    }

    // Subclase Gerente que hereda de Empleado
    public class Gerente : Empleado
    {
        private string departamento;

        // Constructor
        public Gerente(string nombre, string cargo, double salario, string departamento)
            : base(nombre, cargo, salario)
        {
            this.departamento = departamento;
        }

        //propiedades para departamento
        public string Departamento
        {
            get { return departamento; }
        }

        // Sobrescribir método para mostrar información
        public new void MostrarInformacionGeneral()
        {
            base.MostrarInformacionGeneral();
            Console.WriteLine($"Departamento: {departamento}");
            Console.WriteLine($"Tipo: Gerente");
        }

        // Sobrescribir método para cálculo de bono con bono adicional
        public override double CalcularBono()
        {
            // Usa el método protegido para obtener el salario
            double salarioBase = ObtenerSalario();
            // Bono de gerente: 15% del salario + bono fijo por departamento
            double bonoBase = salarioBase * 0.15;
            double bonoDepartamento = 500; // Bono fijo adicional

            return bonoBase + bonoDepartamento;
        }

        // Método específico para gerentes
        public void MostrarInformacionCompleta()
        {
            MostrarInformacionGeneral();
            Console.WriteLine($"Bono Gerencial: ${CalcularBono():F2}");
            Console.WriteLine($"Salario Total: ${ObtenerSalario() + CalcularBono():F2}");
        }
    }
}


