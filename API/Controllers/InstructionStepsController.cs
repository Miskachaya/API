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
    public class InstructionStepsController : ControllerBase
    {
        private readonly StandContext _context;

        public InstructionStepsController(StandContext context)
        {
            _context = context;
        }

        // GET: api/InstructionSteps
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InstructionStep>>> GetInstructionSteps()
        {
            return await _context.InstructionSteps.ToListAsync();
        }

        // GET: api/InstructionSteps/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InstructionStep>> GetInstructionStep(int id)
        {
            var instructionStep = await _context.InstructionSteps.FindAsync(id);

            if (instructionStep == null)
            {
                return NotFound();
            }

            return instructionStep;
        }

        // PUT: api/InstructionSteps/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInstructionStep(int id, InstructionStep instructionStep)
        {
            if (id != instructionStep.StepId)
            {
                return BadRequest();
            }

            _context.Entry(instructionStep).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InstructionStepExists(id))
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

        // POST: api/InstructionSteps
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<InstructionStep>> PostInstructionStep(InstructionStep instructionStep)
        {
            _context.InstructionSteps.Add(instructionStep);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (InstructionStepExists(instructionStep.StepId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }
            return CreatedAtAction("GetInstructionStep", new { id = instructionStep.StepId }, instructionStep);
        }

        // DELETE: api/InstructionSteps/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInstructionStep(int id)
        {
            var instructionStep = await _context.InstructionSteps.FindAsync(id);
            if (instructionStep == null)
            {
                return NotFound();
            }

            _context.InstructionSteps.Remove(instructionStep);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InstructionStepExists(int id)
        {
            return _context.InstructionSteps.Any(e => e.StepId == id);
        }
    }
}
