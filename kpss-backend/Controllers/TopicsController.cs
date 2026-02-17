using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kpss_backend.Data;
using kpss_backend.Models;

namespace kpss_backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TopicsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TopicsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Topic>>> GetTopics()
    {
        return await _context.Topics.Include(t => t.Lesson).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Topic>> GetTopic(int id)
    {
        var topic = await _context.Topics.Include(t => t.Lesson).FirstOrDefaultAsync(t => t.Id == id);

        if (topic == null)
        {
            return NotFound();
        }

        return topic;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTopic(int id, Topic topic)
    {
        if (id != topic.Id)
        {
            return BadRequest();
        }

        _context.Entry(topic).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TopicExists(id))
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
    public async Task<ActionResult<Topic>> PostTopic(Topic topic)
    {
        _context.Topics.Add(topic);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetTopic", new { id = topic.Id }, topic);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTopic(int id)
    {
        var topic = await _context.Topics.FindAsync(id);
        if (topic == null)
        {
            return NotFound();
        }

        _context.Topics.Remove(topic);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TopicExists(int id)
    {
        return _context.Topics.Any(e => e.Id == id);
    }
}
