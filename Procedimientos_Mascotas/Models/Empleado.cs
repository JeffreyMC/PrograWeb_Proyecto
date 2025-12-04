using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Procedimientos_Mascotas.Models
{
    public class Empleado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Cedula { get; set; }
        public DateOnly FechaNacimiento { get; set; }
        public DateOnly FechaIngreso { get; set; }
        public DateOnly FechaRetiro { get; set; }
        public Double SalarioXDia { get; set; }
        public String TipoDeEmpleado { get; set; }
    }
}
