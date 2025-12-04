using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Procedimientos_Mascotas.Data;
using Procedimientos_Mascotas.Models;

namespace Procedimientos_Mascotas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProcedimientosController : ControllerBase
    {
        private readonly ProcedimientosContext _context;

        public ProcedimientosController(ProcedimientosContext context)
        {
            _context = context;
        }

        // GET: api/Procedimientos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Procedimiento>>> GetProcedimientos()
        {
            //envia todos los datos con sus relaciones
            var procedimientos = await _context.Procedimientos
             .Include(p => p.Dueno)
            .Include(p => p.Mascota)
            .Include(p => p.TipoDeConsulta)
             .ToListAsync();

            return procedimientos;

            //return await _context.Procedimientos.ToListAsync();
        }

        // GET: api/Procedimientos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Procedimiento>> GetProcedimiento(int id)
        {
            var procedimiento = await _context.Procedimientos
                 .Include(p => p.Dueno)
                .Include(p => p.Mascota)
                .Include(p => p.TipoDeConsulta)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (procedimiento == null)
            {
                return NotFound();
            }

            return procedimiento;
        }

        // PUT: api/Procedimientos/5
        [HttpPut("{id}")]
        // uso dtos para guardar solos los ids de las calses relacionadas
        public async Task<IActionResult> PutProcedimiento(int id, Procedimiento procedimiento)
        {

            var procedimientoEncontrado = await _context.Procedimientos.FindAsync(id);
            if (procedimientoEncontrado == null) return NotFound();

            procedimientoEncontrado.ClienteId = procedimiento.ClienteId;
            procedimientoEncontrado.MascotaId = procedimiento.MascotaId;
            procedimientoEncontrado.TipoDeConsultaId = procedimiento.TipoDeConsultaId;
            procedimientoEncontrado.Estado = procedimiento.Estado;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Procedimientos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Procedimiento>> PostProcedimiento(Procedimiento procedimiento)
        {
            _context.Procedimientos.Add(procedimiento);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProcedimiento", new { id = procedimiento.Id }, procedimiento);
        }

        // DELETE: api/Procedimientos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProcedimiento(int id)
        {
            var procedimiento = await _context.Procedimientos.FindAsync(id);
            if (procedimiento == null)
            {
                return NotFound();
            }

            _context.Procedimientos.Remove(procedimiento);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //devuelve la lista de clientes que deben realizar vacunacion de acuerdo a la proyeccion de su ultima vacunacion
        [HttpGet("clientes-vacunacion")]
        public async Task<ActionResult<IEnumerable<Procedimiento>>> GetClientesVacunacion()
        {
            //obtiene la fecha de hoy
            var hoy = DateTime.Now;

            //calcula el siguiente lunes (partiendo de hoy)
            var diasHastaLunes = ((int)DayOfWeek.Monday - (int)hoy.DayOfWeek + 7) % 7;
            var siguienteLunes = hoy.AddDays(diasHastaLunes).Date;

            //calcula el siguiente domingo
            var siguienteDomingo = siguienteLunes.AddDays(6);

            // Pasa las fechas a DateOnly para compararlas con la FechaConsulta
            var siguienteLunesDateOnly = DateOnly.FromDateTime(siguienteLunes);
            var siguienteDomingoDateOnly = DateOnly.FromDateTime(siguienteDomingo);

            //obtengo la lista de procedimientos que el tipo de consulta sea 14 (vacunacion)
            //y que su fecha de ultima consulta haya sido hace un anio
            var procedimientos = await _context.Procedimientos
                .Include(p => p.TipoDeConsulta)
                .Include(p => p.Dueno)
                .Include(p => p.Mascota)
                .Where(p => p.TipoDeConsultaId == 14)
                // Calcula si la proxima vacunacion es la proxima semana (FechaConsulta + 1 año)
                .Where(p =>
                         p.Mascota.UltimaFechaAtencion.AddYears(1) >= siguienteLunesDateOnly &&
                         p.Mascota.UltimaFechaAtencion.AddYears(1) <= siguienteDomingoDateOnly
                         ).ToListAsync();

            return Ok(procedimientos);
        }

        private bool ProcedimientoExists(int id)
        {
            return _context.Procedimientos.Any(e => e.Id == id);
        }

        //devuelve los estados del procedimiento
        [HttpGet("estados")]
        public IActionResult GetEstados()
        {
            // Devuelve la lista de estados
            return Ok(listaEstados);
        }

        //lista de tipos de estados
        private static readonly List<String> listaEstados = new List<String>
        {
            "En Proceso", "Facturado", "Agendado"
        };

        //envia los tipos de consultas
        [HttpGet("tipos")]
        public async Task<ActionResult<IEnumerable<TipoConsulta>>> GetTiposConsulta()
        {
            //envia todos los datos con sus relaciones
            var tipos = await _context.TiposConsultas.ToListAsync();

            return tipos;

        }
    }
}
