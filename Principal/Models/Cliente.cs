using System.ComponentModel.DataAnnotations;

namespace Proyecto1.Models
{
    public class Cliente
    {
        [Required(ErrorMessage = "Por favor, ingrese una identificacion")]
        public int Identificacion { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese el nombre completo")]
        public String NombreCompleto { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese una provincia")]
        public String Provincia { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese un canton")]
        public String Canton { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese un distrito")]
        public String Distrito { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese una direccion")]
        public String Direccion { get; set; }
        [Required(ErrorMessage = "Por favor, ingrese un numero telefonico")]
        public int Telefono { get; set; }
        [Required(ErrorMessage = "Por favor, seleccione la preferencia de contacto")]
        public String PreferenciaDeContacto { get; set; }

        public Cliente (){}
    }
}
