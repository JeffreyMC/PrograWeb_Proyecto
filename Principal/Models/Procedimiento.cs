namespace Proyecto1.Models
{
    public class Procedimiento
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Dueno { get; set; }

        public int MascotaId { get; set; }
        public Mascota? Mascota { get; set; }

        public int TipoDeConsultaId { get; set; }
        public TipoConsulta? TipoDeConsulta { get; set; }
        public String Estado { get; set; }
    }
}
