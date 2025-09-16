using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarberiaWeb.Models;

namespace BarberiaWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TbBarberoesController : ControllerBase
    {
        private readonly BdPurestyleContext _context;

        public TbBarberoesController(BdPurestyleContext context)
        {
            _context = context;
        }

        // GET: api/TbBarberoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TbBarbero>>> GetTbBarberos()
        {
          if (_context.TbBarberos == null)
          {
              return NotFound();
          }
            return await _context.TbBarberos.ToListAsync();
        }

        // GET: api/TbBarberoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TbBarbero>> GetTbBarbero(int id)
        {
          if (_context.TbBarberos == null)
          {
              return NotFound();
          }
            var tbBarbero = await _context.TbBarberos.FindAsync(id);

            if (tbBarbero == null)
            {
                return NotFound();
            }

            return tbBarbero;
        }

        // PUT: api/TbBarberoes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTbBarbero(int id, TbBarbero tbBarbero)
        {
            if (id != tbBarbero.IdBarb)
            {
                return BadRequest();
            }

            _context.Entry(tbBarbero).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TbBarberoExists(id))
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

        // POST: api/TbBarberoes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TbBarbero>> PostTbBarbero(TbBarbero tbBarbero)
        {
          if (_context.TbBarberos == null)
          {
              return Problem("Entity set 'BdPurestyleContext.TbBarberos'  is null.");
          }
            _context.TbBarberos.Add(tbBarbero);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTbBarbero", new { id = tbBarbero.IdBarb }, tbBarbero);
        }

        // DELETE: api/TbBarberoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTbBarbero(int id)
        {
            if (_context.TbBarberos == null)
            {
                return NotFound();
            }
            var tbBarbero = await _context.TbBarberos.FindAsync(id);
            if (tbBarbero == null)
            {
                return NotFound();
            }

            _context.TbBarberos.Remove(tbBarbero);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TbBarberoExists(int id)
        {
            return (_context.TbBarberos?.Any(e => e.IdBarb == id)).GetValueOrDefault();
        }
    }
}
