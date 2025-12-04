namespace Reportes.Models
{
    public class Mascota
    {
        public int Id { get; set; }
        public int CedulaDueno { get; set; }
        public string Nombre { get; set; }
        public String Especie { get; set; }
        public String Raza { get; set; }
        public String Color { get; set; }
        public DateOnly UltimaFechaAtencion { get; set; }
        public int TelefonoDueno { get; set; }
        public String EmailDueno { get; set; }
    }
}
