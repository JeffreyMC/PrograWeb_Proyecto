using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Proyecto1.Models;

namespace Proyecto1.Controllers
{
    public class ProcedimientoController : Controller
    {
        private readonly HttpClient _httpClient;

        //inyecta el cliente de peticiones http
        public ProcedimientoController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<ActionResult> Index(int? Id)
        {
            // Obtiene la lista de procedimientos
            var lista = await listaProcedimientos();

            //valida que no sea nulo o vacio
            if (lista == null || !lista.Any())
            {
                return View(new List<Procedimiento>());
            }

            //filtra si se ingreso un id
            if (Id.HasValue)
            {
                lista = lista.Where(m => m.Id == Id.Value).ToList();
            }

            return View(lista);

        }


        public async Task<ActionResult> Details(int Id)
        {
            // llama a la api y si recibe un resultado valido quiere decir que existe
            string url = $"https://localhost:7193/api/Procedimientos/{Id}";

            // llama a la api para buscar la mascota
            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Procedimiento no encontrado");
                return RedirectToAction(nameof(Index));
            }

            //deserealiza el procedimiento
            var procedimiento = await respuesta.Content.ReadFromJsonAsync<Procedimiento>();

            return View(procedimiento);
        }


        public async Task<ActionResult> Create()
        {
            //se llena la lista con los tipos de procedimiento
            ViewBag.TiposConsulta = await tiposConsultas();
            //lista de estados de la consulta
            ViewBag.Estados = await listaEstados();

            //carga los datos de los clientes
            await CargarClientes();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Procedimiento procedimiento, int tipoSeleccionado)
        {
            if (!ModelState.IsValid) 
            {
                //se llena la lista con los tipos de procedimiento
                ViewBag.TiposConsulta = await tiposConsultas();
                //lista de estados de la consulta
                ViewBag.Estados = await listaEstados();

                //carga los datos de los clientes
                await CargarClientes();

                return View(procedimiento);
            }

            try
            {
                //encuentra el tipo de procedimiento
                string tipoUrl = "https://localhost:7193/api/Procedimientos/tipos";
                var respuesta = await _httpClient.GetAsync(tipoUrl);

                if (!respuesta.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "No se pudo obtener el tipo de consulta");
                    //se llena la lista con los tipos de procedimiento
                    ViewBag.TiposConsulta = await tiposConsultas();
                    //lista de estados de la consulta
                    ViewBag.Estados = await listaEstados();

                    //carga los datos de los clientes
                    await CargarClientes();

                    return View(procedimiento) ;
                }

                var procedimientoCompleto = new Procedimiento { 
                    ClienteId = procedimiento.ClienteId,
                    MascotaId = procedimiento.MascotaId,
                    TipoDeConsultaId = tipoSeleccionado,
                    Estado = procedimiento.Estado,
                
                };

                //guarda el procedimieto en la base de datos
                string urlApi = "https://localhost:7193/api/Procedimientos";
                var respuestaApi = await _httpClient.PostAsJsonAsync(urlApi, procedimientoCompleto);

                if (!respuestaApi.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "No se pudo guardar el procedimiento. Intente de nuevo");
                    //se llena la lista con los tipos de procedimiento
                    ViewBag.TiposConsulta = await tiposConsultas();
                    //lista de estados de la consulta
                    ViewBag.Estados = await listaEstados();

                    //carga los datos de los clientes
                    await CargarClientes();

                    return View(procedimiento);
                }

                //si se guardo bien
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) 
            {
                ModelState.AddModelError("", "Ocurrio un error al intentar guardar el procedimiento: " + ex);
                //se llena la lista con los tipos de procedimiento
                ViewBag.TiposConsulta = await tiposConsultas();
                //lista de estados de la consulta
                ViewBag.Estados = await listaEstados();

                //carga los datos de los clientes
                await CargarClientes();
                return View(procedimiento);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                //obtiene el procedimiento
                string url = $"https://localhost:7193/api/Procedimientos/{id}";
                var respuesta = await _httpClient.GetAsync(url);

                if (!respuesta.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "No se pudo encontrar el procedimiento");
                    return RedirectToAction(nameof (Index));
                }

                //deserealiza el procedimiento
                var procedimiento = await respuesta.Content.ReadFromJsonAsync<Procedimiento>();

                if(procedimiento == null)
                {
                    ModelState.AddModelError("", "No se pudo encontrar el procedimiento");
                    return RedirectToAction(nameof(Index));
                }

                //carga los tipos de consulta
                ViewBag.TiposConsulta = await tiposConsultas();
                //lista de estados de la consulta
                ViewBag.Estados = await listaEstados();
                //carga los datos de los clientes
                await CargarClientes();

                //carga las mascotas
                string urlMascotas = "https://localhost:7124/api/Mascotas";
                var respuestaMascotas = await _httpClient.GetAsync(urlMascotas);
                var mascotas = respuestaMascotas.Content.ReadFromJsonAsync<IEnumerable<Mascota>>();

                ViewBag.Mascotas = mascotas;

                return View(procedimiento);
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", "Ocurrio un error al cargar el rpocedimiento: " + ex);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Procedimiento procedimiento, int tipoSeleccionado)
        {
            if (!ModelState.IsValid)
            {
                //carga los tipos de consulta
                ViewBag.TiposConsulta = await tiposConsultas();
                //lista de estados de la consulta
                ViewBag.Estados = await listaEstados();
                //carga los datos de los clientes
                await CargarClientes();

                return View(procedimiento);
            }

            try
            {
                //se toman los datos
                var procedimientoCompleto = new Procedimiento
                {
                    ClienteId = procedimiento.ClienteId,
                    MascotaId = procedimiento.MascotaId,
                    TipoDeConsultaId = tipoSeleccionado,
                    Estado = procedimiento.Estado,
                };

                //guarda el procedimiento en la base de datos
                string url = $"https://localhost:7193/api/Procedimientos/{procedimiento.Id}";
                var respuesta = await _httpClient.PutAsJsonAsync(url, procedimientoCompleto);

                if (!respuesta.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "No se pudo actualizar el procedimiento");

                    //carga los tipos de consulta
                    ViewBag.TiposConsulta = await tiposConsultas();
                    //lista de estados de la consulta
                    ViewBag.Estados = await listaEstados();
                    //carga los datos de los clientes
                    await CargarClientes();

                    return View(procedimiento);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrio un error: " +ex);

                //carga los tipos de consulta
                ViewBag.TiposConsulta = await tiposConsultas();
                //lista de estados de la consulta
                ViewBag.Estados = await listaEstados();
                //carga los datos de los clientes
                await CargarClientes();

                return View(procedimiento);
            }

        }

        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            // Obtiene el procedimiento
            string url = $"https://localhost:7193/api/Procedimientos/{id}";
            var respuesta = await _httpClient.GetAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                //deserealiza el procedimiento
                var procedimiento = await respuesta.Content.ReadFromJsonAsync<Procedimiento>();
                return View(procedimiento);
            }

            // Si la mascota no fue encontrada
            ModelState.AddModelError("", "Procedimiento no encontrado");
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            // Obtiene el procedimiento
            string url = $"https://localhost:7193/api/Procedimientos/{id}";
            var respuesta = await _httpClient.DeleteAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            // Si hay algun error
            ModelState.AddModelError("", "Hubo un problema al eliminar el procedimiento.");

            return RedirectToAction(nameof(Index));
        }



        //obtiene la lista de estados
        private async Task<IEnumerable<string>> listaEstados()
        {
            string url = "https://localhost:7193/api/Procedimientos/estados";

            var estados = await _httpClient.GetFromJsonAsync<IEnumerable<string>>(url);

            return estados;
        }

        //envia la lista de procedimientos
        private async Task<IEnumerable<Procedimiento>> listaProcedimientos()
        {
            string url = "https://localhost:7193/api/Procedimientos";

            //obtiene la lista de procedimientos
            var procedimientos = await _httpClient.GetFromJsonAsync<IEnumerable<Procedimiento>>(url);

            var lista = procedimientos == null || !procedimientos.Any()
                ? new List<Procedimiento>()
                : procedimientos.ToList();

            return lista;
        }

        //obtiene los tipos de consultas
        private async Task<IEnumerable<TipoConsulta>> tiposConsultas()
        {
            string url = "https://localhost:7193/api/Procedimientos/tipos";

            //obtiene la lista de tipos de consultas
            var consultas = await _httpClient.GetFromJsonAsync<IEnumerable<TipoConsulta>>(url);

            var lista = consultas == null || !consultas.Any()
                ? new List<TipoConsulta>()
                : consultas.ToList();

            return lista;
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
