using Microsoft.AspNetCore.Mvc;
using Reportes.Models;

namespace Reportes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteController : Controller
    {
        private readonly HttpClient _httpClient;

        public ReporteController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        //devuelve la lista de todos los clientes que tienen vacunacion anual
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Procedimiento>>> GetReportes()
        {
            string url = "https://localhost:7193/api/Procedimientos/clientes-vacunacion";
            //obtiene la lista de clientes que deben realizar vacunacion la semana entrante
            var clientesProcedimiento = await _httpClient.GetFromJsonAsync<IEnumerable<Procedimiento>>(url);

            // Verifica si la respuesta fue nula o vacía
            if (clientesProcedimiento == null || !clientesProcedimiento.Any())
            {
                return NotFound("No se encontraron clientes.");
            }

            return Ok(clientesProcedimiento);
        }
    }
}
