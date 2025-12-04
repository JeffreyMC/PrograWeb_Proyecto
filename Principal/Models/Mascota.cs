using System.ComponentModel.DataAnnotations;

namespace Proyecto1.Models
{
    public class Mascota
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Por favor, selecciona un cliente")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }    

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "Por favor, selecciona una especie")]
        public String Especie { get; set; }
        public String Raza { get; set; }
        public String Color { get; set; }

        [Required(ErrorMessage = "Seleccione una fecha valida")]
        public DateOnly UltimaFechaAtencion { get; set; }
        public int TelefonoDueno { get; set; }

        [Required(ErrorMessage = "El campo correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido")]
        public String EmailDueno { get; set; }

        public Mascota() { }
    }
}
