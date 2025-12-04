using Empleados.Data;
using Empleados.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Empleados.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        //usar e inyectar la base de datos en memoria
        private readonly EmpleadosContext _context;

        public EmpleadosController(EmpleadosContext context)
        {
            _context = context;
        }
        
        
        //obtener lista de empleados
        // GET: api/Empleados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            var empleados = await _context.Empleados.ToListAsync();

            return Ok(empleados);
        }

        //obtener empleado por cedula
        // GET api/Empleados/5
        [HttpGet("{cedula}")]
        public async Task<ActionResult<Empleado>> GetEmpleado(int cedula)
        {
            var empleado = await _context.Empleados.FindAsync(cedula);

            if (empleado == null) 
            {
                return NotFound();
            }

            return Ok(empleado);
        }

        // agregar nuevo empleado
        // POST api/Empleados
        [HttpPost]
        public async Task<ActionResult<Empleado>> PostEmpleados(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmpleado), new { cedula = empleado.Cedula }, empleado);
        }

        //editar empleado
        // PUT api/Empleados/5
        [HttpPut("{cedula}")]
        public async Task<ActionResult<Empleado>> PutEmpleado(int cedula, Empleado empleado)
        {
            //impide que se modifique la cedula
            if (cedula != empleado.Cedula)
            {
                return BadRequest();
            }

            _context.Entry(empleado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(cedula))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();


        }

        //eliminar un empleado
        // DELETE api/Empleados/5
        [HttpDelete("{cedula}")]
        public async Task<IActionResult> DeleteEmpleado(int cedula)
        {
            var empleado = await _context.Empleados.FindAsync(cedula);

            if (empleado == null) return NotFound();

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // obtiene los tipos de empleados
        [HttpGet("tipos")]
        public IActionResult ObtenerTiposEmpleados()
        {
            // Devuelve la lista de tipos de empleados como JSON
            return Ok(tiposEmpleados);
        }

        //lista de tipos de empleado
        private static readonly List<String> tiposEmpleados = new List<String>
        {
            "Veterinario", "Asistente", "Administrativo", "Mantenimiento", "Groomer"
        };

        //valida que exista el empleado
        private bool EmpleadoExists(int cedula)
        {
            return _context.Empleados.Any(e => e.Cedula == cedula);
        }
    }
}
