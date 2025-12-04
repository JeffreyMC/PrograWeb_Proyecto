using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mascotas.Data;
using Mascotas.Models;

namespace Mascotas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MascotasController : ControllerBase
    {
        private readonly MascotasContext _context;

        public MascotasController(MascotasContext context)
        {
            _context = context;
        }

        // GET: api/Mascotas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mascota>>> GetMascotas()
        {
            return await _context.Mascotas
                .Include(c => c.Cliente)
                .ToListAsync();
        }

        // GET: api/Mascotas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Mascota>> GetMascota(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);

            if (mascota == null)
            {
                return NotFound();
            }

            return mascota;
        }

        // PUT: api/Mascotas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMascota(int id, Mascota mascota)
        {
            //inpide que se cambie el id de la mascota
            if (id != mascota.Id)
            {
                return BadRequest();
            }

            _context.Entry(mascota).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MascotaExists(id))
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

        // POST: api/Mascotas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Mascota>> PostMascota(Mascota mascota)
        {
            _context.Mascotas.Add(mascota);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMascota", new { id = mascota.Id }, mascota);
        }

        // DELETE: api/Mascotas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMascota(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota == null)
            {
                return NotFound();
            }

            _context.Mascotas.Remove(mascota);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Método para obtener las mascotas por ClienteId
        [HttpGet("por-cliente/{ClienteId}")]
        public async Task<ActionResult<IEnumerable<Mascota>>> GetMascotasPorCliente(int ClienteId)
        {
            var mascotas = await _context.Mascotas
                .Where(m => m.ClienteId == ClienteId)
                .Select(m => new { m.Id, m.Nombre })  // solo se envia el id y el nombre
                .ToListAsync();

            if (mascotas == null || !mascotas.Any())
            {
                return NotFound("No se encontraron mascotas para el cliente seleccionado.");
            }

            return Ok(mascotas);  // Retorna las mascotas en formato JSON
        }

        private bool MascotaExists(int id)
        {
            return _context.Mascotas.Any(e => e.Id == id);
        }

        //devuelve las diferentes especies
        [HttpGet("especies")]
        public IActionResult GetEspecies()
        {
            // Devuelve la lista de especies
            return Ok(listaEspecies);
        }

        //lista de tipos de empleado
        private static readonly List<String> listaEspecies = new List<String>
        {
            "Caballo", "Perro", "Gato", "Pez", "Cabra", "Conejo", "Vaca", "Cerdo", "Roedor", "Serpiente", "Otro"
        };
    }
}
