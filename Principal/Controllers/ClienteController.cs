using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto1.Models;

namespace Proyecto1.Controllers
{
    public class ClienteController : Controller
    {
        private readonly HttpClient _httpClient;

        //inyecta el cliente de peticiones http
        public ClienteController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        //muestra la lista de clientes
        public async Task<ActionResult> Index(int? buscarCliente)
        {
            //obtiene la lista de clientes
            var lista = await listaClientes();

            //valida que el resultado no sea vacio
            if(lista == null || !lista.Any())
            {
                return View(new List<Cliente>());
            }

            // Filtra si se ingreso un numero de cedula
            if (buscarCliente.HasValue)
            {
                lista = lista.Where(m => m.Identificacion == buscarCliente.Value).ToList();
            }

            return View(lista);
        }

        //ve detalles del cliente
        [HttpGet]
        public async Task<ActionResult> Details(int Identificacion)
        {
            // llama a la api y si recibe un resultado valido quiere decir que existe
            string url = $"https://localhost:7102/api/Clientes/{Identificacion}";

            // llama a la api para buscar al cliente
            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Cliente no encontrado");
                return RedirectToAction(nameof(Index));
            }

            // deserealiza el cliente
            var cliente = await respuesta.Content.ReadFromJsonAsync<Cliente>();

            return View(cliente);
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
            //se pasa la lista de preferencias de contacto
            ViewBag.lista = await listaPreferencias();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Cliente cliente)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Si hay errores, recarga la lista de preferencia de contacto
                    ViewBag.lista = await listaPreferencias();

                    return View(cliente);
                }

                //verifica que el cliente no exista
                string urlVerifica = $"https://localhost:7102/api/Clientes/{cliente.Identificacion}";

                //busca el cliente
                var respuestaVerifica = await _httpClient.GetAsync(urlVerifica);

                if (respuestaVerifica.IsSuccessStatusCode)
                {
                    // Si existe
                    ModelState.AddModelError("Identificacion", "El cliente ya existe.");
                    ViewBag.lista = await listaPreferencias();
                    return View(cliente);
                }

                //se procede a enviar la peticion de creacion a la api
                //url de la api
                string urlCliente = "https://localhost:7102/api/Clientes";

                //realiza la llamada a la API para agregar el nuevo cliente
                var respuesta = await _httpClient.PostAsJsonAsync<Cliente>(urlCliente, cliente);

                //si la llamada no fue exitosa se devuelve el cliente
                if (!respuesta.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "Hubo un error al guardar el nuevo cliente");
                    ViewBag.lista = await listaPreferencias();
                    return View(cliente);
                }

                //si todo esta correcto
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex) 
            {
                    //Si ocurre un error inesperado, muestra el error
                    ModelState.AddModelError("", $"Ocurrió un error inesperado: {ex.Message}");
                    ViewBag.lista = await listaPreferencias();
                    return View(cliente);
             }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int Identificacion)
        {
            // llama a la api y si recibe un resultado valido quiere decir que existe
            string url = $"https://localhost:7102/api/Clientes/{Identificacion}";

            // llama a la api para buscar al cliente
            var respuesta = await _httpClient.GetAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                // Si existe el empleado lo deserealiza y lo pasa a una variable
                var cliente = await respuesta.Content.ReadFromJsonAsync<Cliente>();

                //llena la lista de tipos de empleados
                ViewBag.lista = await listaPreferencias();

                return View(cliente);
            }

            ModelState.AddModelError("", "Cliente no encontrado");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Cliente cliente)
        {
           //url que hace la peticion de edicion
            string url = $"https://localhost:7102/api/Clientes/{cliente.Identificacion}";

            try
            {
                // hace la solicitud put para editar el cliente
                var respuesta = await _httpClient.PutAsJsonAsync(url, cliente);

                //si la respuesta fue exitosa
                if (respuesta.IsSuccessStatusCode)
                {
                    // devuelve la lista de clientes a la vista
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Se envia un error
                    ModelState.AddModelError("", "Hubo un error al actualizar el cliente. Intenta nuevamente.");
                }
            }
            catch (Exception ex)
            {
                // Si hay algun error
                ModelState.AddModelError("", $"Ocurrió un error inesperado: {ex.Message}");
            }

            // Si algo sale mal recarga los tipos de empleado
            ViewBag.lista = await listaPreferencias();
            return View(cliente);
        }

        [HttpGet]
        public async Task<ActionResult> Delete(int Identificacion)
        {
            string url = $"https://localhost:7102/api/Clientes/{Identificacion}";

            //se obtiene el cliente
            var respuesta = await _httpClient.GetAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                // deserealiza el cliente
                var cliente = await respuesta.Content.ReadFromJsonAsync<Cliente>();
                return View(cliente);
            }

            // Si el cliente no fue encontrado
            ModelState.AddModelError("", "Cliente no encontrado");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int Identificacion)
        {
            string url = $"https://localhost:7102/api/Clientes/{Identificacion}";

            // hace la peticion para borrar al cliente
            var respuesta = await _httpClient.DeleteAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                // Si la respuesta es exitosa
                return RedirectToAction(nameof(Index));
            }

            // Si hay algun error
            ModelState.AddModelError("", "Hubo un problema al eliminar el cliente.");

            return RedirectToAction(nameof(Index));
        }

        //lista de preferencias de contacto
        private async Task<IEnumerable<string>> listaPreferencias()
        {
            string url = "https://localhost:7102/api/Clientes/preferencias";

            //obtiene la lista de preferencias
            var lista = await _httpClient.GetFromJsonAsync<IEnumerable<string>>(url);

            return lista;
        }

        //devuelve la lista de clientes
        private async Task<List<Cliente>> listaClientes()
        {
            //obtiene lista de clientes
            string url = "https://localhost:7102/api/Clientes";

            var clientes = await _httpClient.GetFromJsonAsync<IEnumerable<Cliente>>(url);

            var lista = clientes == null || !clientes.Any()
                ? new List<Cliente>()
                : clientes.ToList();

            return lista;
        }
    }
}
