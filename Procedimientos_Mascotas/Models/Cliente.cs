using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Procedimientos_Mascotas.Models
{
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Identificacion { get; set; }
        public String NombreCompleto { get; set; }
        public String Provincia { get; set; }
        public String Canton { get; set; }
        public String Distrito { get; set; }
        public String Direccion { get; set; }
        public int Telefono { get; set; }
        public String PreferenciaDeContacto { get; set; }
    }
}
