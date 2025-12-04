using Microsoft.AspNetCore.Mvc;
using Proyecto1.Models;

namespace Principal.Controllers
{
    public class ReporteController : Controller
    {
        private readonly HttpClient _httpClient;

        //inyecta el cliente de peticiones http
        public ReporteController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            //url de la api de reportes
            string url = "https://localhost:7146/api/Reporte";

            //se hace la peticion
            var respuesta = await _httpClient.GetAsync(url);

            //se valida la respuesta
            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "No hay clientes para la siguiente semana");
                return RedirectToAction(nameof(Index));
            }

            //se deserealiza el objeto json
            var procedimientos = await respuesta.Content.ReadFromJsonAsync<IEnumerable<Procedimiento>>();
            
            return View(procedimientos);
        }
    }
}
