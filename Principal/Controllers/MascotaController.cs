using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Proyecto1.Models;

namespace Proyecto1.Controllers
{
    public class MascotaController : Controller
    {
        private readonly HttpClient _httpClient;

        //inyecta el cliente de peticiones http
        public MascotaController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ActionResult> Index(int? Id)
        {
            //obtiene la lista de mascotas
            var lista = await listaMascotas();

            //valida que no sea nulo o vacio
            if(lista == null || !lista.Any())
            {
                return View(new List<Mascota>());
            }

            //filtra si se ingreso un id
            if (Id.HasValue)
            {
                lista = lista.Where(m => m.Id == Id.Value).ToList();
            }

            return View(lista);
        }

        [HttpGet]
        public async Task<ActionResult> Details(int Id)
        {
            // llama a la api y si recibe un resultado valido quiere decir que existe
            string url = $"https://localhost:7124/api/Mascotas/{Id}";

            // llama a la api para buscar la mascota
            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Mascota no encontrada");
                return RedirectToAction(nameof(Index));
            }

            //deserealiza la mascota
            var mascota = await respuesta.Content.ReadFromJsonAsync<Mascota>();

            return View(mascota);
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
            //se pasa la lista de especies
            var lista = await listaEspecies();
            //se pasa al viewbag para poblar el dropdown
            ViewBag.lista = lista;

            //se realiza una peticion a la lista de clientes
            string url = "https://localhost:7102/api/Clientes";

            var respuesta = await _httpClient.GetAsync(url);

            //valida si la lista existe, ya que no puede haber mascota si no hay clientes primero
            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "No hay clientes registrados. Registra uno primero");
                return RedirectToAction(nameof(Index));
            }

            //deserealiza la lista de clientes para poblar el dropdown
            var clientes = await respuesta.Content.ReadFromJsonAsync<List<Cliente>>();
            ViewBag.clientes = new SelectList(clientes, "Identificacion", "NombreCompleto");

            return View();
        }

        // POST: MascotaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Mascota mascota)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Si hay errores, recarga la lista de especies
                    ViewBag.lista = await listaEspecies();
                    await CargarClientes();

                    return View(mascota);
                }

                //url de mascotas
                string url = "https://localhost:7124/api/Mascotas";
                //hace la peticion
                var respuesta = await _httpClient.PostAsJsonAsync(url, mascota);

                //valida la respuesta si no es correcta
                if (!respuesta.IsSuccessStatusCode) 
                {
                    ModelState.AddModelError("", "Hubo un error al guardar la mascota");
                    ViewBag.lista = await listaEspecies();
                    await CargarClientes();
                   
                    //retorna la lista
                    return View(mascota);
                }

                //si todo esta correcto
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex) 
            {
                //Si ocurre un error inesperado, muestra el error
                ModelState.AddModelError("", $"Ocurrió un error inesperado: {ex.Message}");
                ViewBag.lista = await listaEspecies();
                await CargarClientes();
               
                return View(mascota);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int Id)
        {
            string url = $"https://localhost:7124/api/Mascotas/{Id}";

            // llama a la api para buscar a la mascota
            var mascotaEncontrada = await _httpClient.GetAsync(url);

            if (mascotaEncontrada.IsSuccessStatusCode)
            {
                // Si existe la mascota lo deserealiza y lo pasa a una variable
                var mascota = await mascotaEncontrada.Content.ReadFromJsonAsync<Mascota>();
                // Llenar la lista de especies
                var especies = await listaEspecies();

                ViewBag.lista = especies;
                await CargarClientes();

                return View(mascota);

            }

            ModelState.AddModelError("", "Mascota no encontrado");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Mascota mascota)
        {
            string url = $"https://localhost:7124/api/Mascotas/{mascota.Id}";

            try
            {
                //solicitud put a editar la mascota
                var respuesta = await _httpClient.PutAsJsonAsync<Mascota>(url, mascota);

                //si la respuesta fue exitosa
                if (respuesta.IsSuccessStatusCode)
                {
                    //devuelve la vista de las mascotas
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Se envia un error
                    ModelState.AddModelError("", "Hubo un error al actualizar la mascota. Intenta nuevamente.");
                }
            }
            catch (Exception ex)
            {
                // Si hay algun error
                ModelState.AddModelError("", $"Ocurrió un error inesperado: {ex.Message}");
            }

            // Si algo sale mal recarga los tipos de especies y clientes
            ViewBag.lista = await listaEspecies();
            await CargarClientes();
            return View(mascota);
        }

        [HttpGet]
        public async Task <ActionResult> Delete(int Id)
        {
            string url = $"https://localhost:7124/api/Mascotas/{Id}";

            //se obtiene la respuesta de la mascota
            var respuesta = await _httpClient.GetAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                // deserealiza la mascota y la devuelve a la vista
                var mascota = await respuesta.Content.ReadFromJsonAsync<Mascota>();
                return View(mascota);
            }

            // Si la mascota no fue encontrada
            ModelState.AddModelError("", "Mascota no encontrada");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int Id)
        {
            string url = $"https://localhost:7124/api/Mascotas/{Id}";

            //se obtiene la respuesta de la mascota
            var respuesta = await _httpClient.DeleteAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            // Si hay algun error
            ModelState.AddModelError("", "Hubo un problema al eliminar la mascota.");

            return RedirectToAction(nameof(Index));
        }

        //envia la lista de mascotas
        private async Task<IEnumerable<Mascota>> listaMascotas()
        {
            string url = "https://localhost:7124/api/Mascotas";

            //obtiene la lista de preferencias
            var mascotas = await _httpClient.GetFromJsonAsync<IEnumerable<Mascota>>(url);

            var lista = mascotas == null || !mascotas.Any()
                ? new List<Mascota>()
                : mascotas.ToList();

            return lista;
        }

        //devuelve la lista de especies
        private async Task<IEnumerable<string>> listaEspecies()
        {
            //obtiene lista de clientes
            string url = "https://localhost:7124/api/Mascotas/especies";

            var especies = await _httpClient.GetFromJsonAsync<IEnumerable<string>>(url);

            return especies;
        }

        // Metodo privado para obtener la lista de clientes
        private async Task CargarClientes()
        {
            string urlCliente = "https://localhost:7102/api/Clientes";

            var respuestaClientes = await _httpClient.GetAsync(urlCliente);

            // Valida si la respuesta es exitosa
            if (!respuestaClientes.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "No hay clientes registrados. Registra uno primero");
                return;
            }

            // Deserializa la lista de clientes para poblar el dropdown
            var clientes = await respuestaClientes.Content.ReadFromJsonAsync<List<Cliente>>();
            ViewBag.clientes = new SelectList(clientes, "Identificacion", "NombreCompleto");
        }


    }
}
