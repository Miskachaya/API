using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Configurations;
using API.Models;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParametersChangesController : ControllerBase
    {
        private readonly StandContext _context;

        public ParametersChangesController(StandContext context)
        {
            _context = context;
        }

        // GET: api/ParametersChanges
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParametersChange>>> GetParametersChanges()
        {
            return await _context.ParametersChanges.ToListAsync();
        }

        // GET: api/ParametersChanges/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ParametersChange>> GetParametersChange(int id)
        {
            var parametersChange = await _context.ParametersChanges.FindAsync(id);

            if (parametersChange == null)
            {
                return NotFound();
            }

            return parametersChange;
        }

        // PUT: api/ParametersChanges/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParametersChange(int id, ParametersChange parametersChange)
        {
            if (id != parametersChange.ChangeId)
            {
                return BadRequest();
            }

            _context.Entry(parametersChange).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ParametersChangeExists(id))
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

        // POST: api/ParametersChanges
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ParametersChange>> PostParametersChange(ParametersChange parametersChange)
        {
            _context.ParametersChanges.Add(parametersChange);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetParametersChange", new { id = parametersChange.ChangeId }, parametersChange);
        }

        // DELETE: api/ParametersChanges/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteParametersChange(int id)
        {
            var parametersChange = await _context.ParametersChanges.FindAsync(id);
            if (parametersChange == null)
            {
                return NotFound();
            }

            _context.ParametersChanges.Remove(parametersChange);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ParametersChangeExists(int id)
        {
            return _context.ParametersChanges.Any(e => e.ChangeId == id);
        }
    }
}
