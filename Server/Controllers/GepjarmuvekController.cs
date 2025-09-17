using FlottaMonitor.Server.Data;
using FlottaMonitor.Shared;
using FlottaMonitor.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlottaMonitor.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GepjarmuvekController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GepjarmuvekController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Gepjarmu>>> GetGepjarmuvek()
    {
        return await _context.Gepjarmuvek.OrderBy(j => j.Tipus).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Gepjarmu>> GetGepjarmu(int id)
    {
        var jarmu = await _context.Gepjarmuvek.FindAsync(id);
        if (jarmu == null)
        {
            return NotFound("A jármű nem található.");
        }
        return Ok(jarmu);
    }


    [HttpPost]
    public async Task<ActionResult<Gepjarmu>> CreateGepjarmu(Gepjarmu jarmu)
    {
        _context.Gepjarmuvek.Add(jarmu);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetGepjarmu), new { id = jarmu.Id }, jarmu);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGepjarmu(int id, Gepjarmu jarmu)
    {
        if (id != jarmu.Id)
        {
            return BadRequest();
        }

        _context.Entry(jarmu).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Gepjarmuvek.Any(e => e.Id == id))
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGepjarmu(int id)
    {
        var jarmu = await _context.Gepjarmuvek.FindAsync(id);
        if (jarmu == null)
        {
            return NotFound();
        }

        _context.Gepjarmuvek.Remove(jarmu);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}