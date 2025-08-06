using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HERENCIA1.CLASES;

namespace HERENCIA1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empleado empleado = new Empleado(1, "0926624966", "Danny Javier", "Oleas Potes", 33, "Mestizo", "Estudiante", 900);
            Console.WriteLine("Empleado");
            Console.WriteLine("id: " + empleado.Id);
            Console.WriteLine("cedula: " + empleado.Cedula);
            Console.WriteLine("Nombres: " + empleado.Nombre);
            Console.WriteLine("Apellidos: " + empleado.Apellido);
            Console.WriteLine("Edad: " + empleado.Edad);
            Console.WriteLine("Color: " + empleado.Color);
            Console.WriteLine("Cargo: " + empleado.Cargo);
            Console.WriteLine("Salario: " + empleado.Salario);
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(1, "0926624966", "Danny Javier", "Oleas Potes", 33, "Mestizo", "Programador", 10);
            Console.WriteLine("Estudiante");
            Console.WriteLine("id: " + estudiante.Id);
            Console.WriteLine("cedula: " + estudiante.Cedula);
            Console.WriteLine("Nombres: " + estudiante.Nombre);
            Console.WriteLine("Apellidos: " + estudiante.Apellido);
            Console.WriteLine("Edad: " + empleado.Edad);
            Console.WriteLine("Color: " + empleado.Color);
            Console.WriteLine("Carrera: " + estudiante.Carrera);
            Console.WriteLine("Promedio: " + estudiante.Promedio);
            Console.ReadKey();





        }
    }
}