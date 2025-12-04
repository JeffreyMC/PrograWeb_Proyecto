using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto1.Models;
using System.Threading.Tasks;

namespace Proyecto1.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly HttpClient _httpClient;

        public EmpleadoController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<ActionResult> Index(int? cedulaBuscar)
        {
            //obtiene la lista de empleados
            var lista = await listaEmpleados();

            //valida que el resultado no sea vaci[o ni nulo
            if(lista == null || !lista.Any())
            {
                return View(new List<Empleado>());
            }

            // Filtra si se ingreso un numero de cedula
            if (cedulaBuscar.HasValue)
            {
                lista = lista.Where(m => m.Cedula == cedulaBuscar.Value).ToList();
            }

            return View(lista);
        }

        [HttpGet]
        public async Task<ActionResult> Details(int Cedula)
        {
            // llama a la api y si recibe un resultado valido quiere decir que existe
            string url = $"https://localhost:7217/api/Empleados/{Cedula}";

            // llama a la api para buscar al empleado
            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Empleado no encontrado");
                return RedirectToAction(nameof(Index));
            }

            // deserealiza el cliente
            var empleado = await respuesta.Content.ReadFromJsonAsync<Empleado>();

            return View(empleado);
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
           //se pasa los tipos de empleados para luego pasarlos a lavista en un dropdown
            ViewBag.lista = await tiposEmpleados();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Empleado empleado)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Si hay errores, recarga la lista de tipos de empleado
                    ViewBag.lista = await tiposEmpleados();

                    return View(empleado);
                }

                // Verifica si el empleado ya existe
                // llama a la api y si recibe un resultado valido quiere decir que existe
                string urlVerificarCedula = $"https://localhost:7217/api/Empleados/{empleado.Cedula}"; 

                // llama a la api para buscar al empleado
                var respuestaVerificar = await _httpClient.GetAsync(urlVerificarCedula);

                if (respuestaVerificar.IsSuccessStatusCode)
                {
                    // Si existe
                    ModelState.AddModelError("Cedula", "El empleado con esta cédula ya existe.");
                    ViewBag.lista = await tiposEmpleados();
                    return View(empleado);
                }

                //url de la api
                string url = "https://localhost:7217/api/Empleados";

                //realiza la llamada a la API para agregar el nuevo empleado
                var respuesta = await _httpClient.PostAsJsonAsync<Empleado>(url, empleado);

                //si la llamada no fue exitosa se devuelve el empleado
                if (!respuesta.IsSuccessStatusCode)
                {
                    ModelState.AddModelError("", "Hubo un error al guardar el nuevo empleado");
                    ViewBag.lista = await tiposEmpleados();
                    return View(empleado);
                }

                //si todo esta correcto
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                //Si ocurre un error inesperado, muestra el error
                ModelState.AddModelError("", $"Ocurrió un error inesperado: {ex.Message}");
                ViewBag.lista = await tiposEmpleados();
                return View(empleado);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int Cedula)
        {
            string url = $"https://localhost:7217/api/Empleados/{Cedula}";

            // llama a la api para buscar al empleado
            var empleadoEncontrado = await _httpClient.GetAsync(url);


            if (empleadoEncontrado.IsSuccessStatusCode)
            {
                // Si existe el empleado lo deserealiza y lo pasa a una variable
                var empleado = await empleadoEncontrado.Content.ReadFromJsonAsync<Empleado>();

                //llena la lista de tipos de empleados
                ViewBag.lista = await tiposEmpleados();

                return View(empleado);

            }

            ModelState.AddModelError("", "Empleado no encontrado");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Empleado empleado)
        {
           // URL para buscar editar al empleado
           string url = $"https://localhost:7217/api/Empleados/{empleado.Cedula}";

            try
            {
                // hace la solicitud put para editar el empleado
                var respuesta = await _httpClient.PutAsJsonAsync(url, empleado);

                //si la respuesta fue exitosa
                if (respuesta.IsSuccessStatusCode)
                {
                    // devuelve la lista de empleados a la vista
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Se envia un error
                    ModelState.AddModelError("", "Hubo un error al actualizar el empleado. Intenta nuevamente.");
                }
            }
            catch (Exception ex)
            {
                // Si hay algun error
                ModelState.AddModelError("", $"Ocurrió un error inesperado: {ex.Message}");
            }

            // Si algo sale mal recarga los tipos de empleado
            ViewBag.lista = await tiposEmpleados();
            return View(empleado);
        }

        [HttpGet]
        public async Task<ActionResult> Delete(int Cedula)
        {
           string url = $"https://localhost:7217/api/Empleados/{Cedula}";

           //se obtiene el empleado
           var respuesta = await _httpClient.GetAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                // deserealiza el empleado
                var empleado = await respuesta.Content.ReadFromJsonAsync<Empleado>();
                return View(empleado);
            }

            // Si el empleado no fue encontrado
            ModelState.AddModelError("", "Empleado no encontrado");
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int Cedula)
        {

            string url = $"https://localhost:7217/api/Empleados/{Cedula}";

            // hace la peticion para borrar al empleado
            var respuesta = await _httpClient.DeleteAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                // Si la respuesta es exitosa
                return RedirectToAction(nameof(Index));
            }

            // Si hay algun error
            ModelState.AddModelError("", "Hubo un problema al eliminar el empleado.");

            return RedirectToAction(nameof(Index));
        }

        //metodo que devuelve la lista de empleados
        private async Task<List<Empleado>> listaEmpleados() 
        {
            //obtiene lisya de empleados
            string url = "https://localhost:7217/api/Empleados";

            var empleados =  await _httpClient.GetFromJsonAsync<IEnumerable<Empleado>>(url);

            var lista = empleados == null || !empleados.Any()
                ? new List<Empleado>()
                : empleados.ToList();

            return lista;
        }

        //metodo para obtener la lista de tipos de empleados
        private async Task<IEnumerable<string>> tiposEmpleados()
        {
            string url = "https://localhost:7217/api/Empleados/tipos";

            //obtiene la lista de empleados
            var tiposEmpleados = await _httpClient.GetFromJsonAsync<IEnumerable<string>>(url);

            return tiposEmpleados;
        }

    }
}
