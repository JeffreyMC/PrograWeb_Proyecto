using System.ComponentModel.DataAnnotations;

namespace Procedimientos_Mascotas.Models
{
    public class TipoConsulta
    {
        [Key]
        public int Id { get; set; }
        public String Consulta { get; set; }
        public String Incluye { get; set; }
        public Double Precio { get; set; }
    }
}
