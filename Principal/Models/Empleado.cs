using System.ComponentModel.DataAnnotations;

namespace Proyecto1.Models
{
    public class Empleado
    {
        [Required(ErrorMessage = "Por favor, ingrese un numero de cedula")]
        public int Cedula { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese una fecha valida")]
        public DateOnly FechaNacimiento { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese una fecha valida")]
        public DateOnly FechaIngreso { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese una fecha valida")]
        public DateOnly FechaRetiro { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese el salario por dia")]
        public Double SalarioXDia { get; set; }
        [Required(ErrorMessage = "Por favor, seleccione una opcion valida")]
        public String TipoDeEmpleado { get; set; }

        //constructor
        public Empleado() { }
    }
}
