namespace Proyecto1.Models
{
    public class TipoConsulta
    {
        public int Id { get; set; }
        public String Consulta { get; set; }
        public String Incluye { get; set; }
        public Double Precio { get; set; }

        public TipoConsulta() { }
    }
}
