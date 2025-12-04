using System.ComponentModel.DataAnnotations;

namespace Procedimientos_Mascotas.Models
{
    public class Mascota
    {
        [Key]
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public string Nombre { get; set; }
        public String Especie { get; set; }
        public String Raza { get; set; }
        public String Color { get; set; }
        public DateOnly UltimaFechaAtencion { get; set; }
        public int TelefonoDueno { get; set; }
        public String EmailDueno { get; set; }
    }
}
