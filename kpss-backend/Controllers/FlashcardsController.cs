using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kpss_backend.Data;
using kpss_backend.Models;

namespace kpss_backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FlashcardsController : ControllerBase
{
    private readonly AppDbContext _context;

    public FlashcardsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Flashcard>>> GetFlashcards()
    {
        return await _context.Flashcards.Include(f => f.Topic).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Flashcard>> GetFlashcard(int id)
    {
        var flashcard = await _context.Flashcards.Include(f => f.Topic).FirstOrDefaultAsync(f => f.Id == id);

        if (flashcard == null)
        {
            return NotFound();
        }

        return flashcard;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutFlashcard(int id, Flashcard flashcard)
    {
        if (id != flashcard.Id)
        {
            return BadRequest();
        }

        _context.Entry(flashcard).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FlashcardExists(id))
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

    [HttpPost]
    public async Task<ActionResult<Flashcard>> PostFlashcard(Flashcard flashcard)
    {
        _context.Flashcards.Add(flashcard);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFlashcard", new { id = flashcard.Id }, flashcard);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFlashcard(int id)
    {
        var flashcard = await _context.Flashcards.FindAsync(id);
        if (flashcard == null)
        {
            return NotFound();
        }

        _context.Flashcards.Remove(flashcard);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FlashcardExists(int id)
    {
        return _context.Flashcards.Any(e => e.Id == id);
    }
}
