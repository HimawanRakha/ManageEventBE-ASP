using ManageEventBackend.Models;
using ManageEventBackend.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ManageEventBackend.Controllers
{
    [Route("api/events")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly MongoService _mongo;

        public EventController(MongoService mongo)
        {
            _mongo = mongo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Event>>> GetAll()
        {
            var events = await _mongo.Events.Find(_ => true).ToListAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetById(string id)
        {
            var eventItem = await _mongo.Events.Find(e => e.Id == id).FirstOrDefaultAsync();
            if (eventItem == null) return NotFound();
            return Ok(eventItem);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Event newEvent)
        {
            newEvent.CreatedAt = DateTime.UtcNow;
            newEvent.UpdatedAt = DateTime.UtcNow;
            await _mongo.Events.InsertOneAsync(newEvent);
            return CreatedAtAction(nameof(GetById), new { id = newEvent.Id }, newEvent);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Event updatedEvent)
        {
            var existingEvent = await _mongo.Events.Find(e => e.Id == id).FirstOrDefaultAsync();
            if (existingEvent == null) return NotFound();

            // Partial update: hanya update field yang dikirim
            existingEvent.Title = updatedEvent.Title ?? existingEvent.Title;
            existingEvent.Description = updatedEvent.Description ?? existingEvent.Description;
            existingEvent.Date = updatedEvent.Date != default ? updatedEvent.Date : existingEvent.Date;
            existingEvent.Time = updatedEvent.Time ?? existingEvent.Time;
            existingEvent.Location = updatedEvent.Location ?? existingEvent.Location;
            existingEvent.Images = updatedEvent.Images ?? existingEvent.Images;
            existingEvent.SpsLink = updatedEvent.SpsLink ?? existingEvent.SpsLink;
            existingEvent.UpdatedAt = DateTime.UtcNow;

            var result = await _mongo.Events.ReplaceOneAsync(e => e.Id == id, existingEvent);
            if (result.MatchedCount == 0) return NotFound();
            return Ok(existingEvent);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mongo.Events.DeleteOneAsync(e => e.Id == id);
            if (result.DeletedCount == 0) return NotFound();
            return Ok();
        }
    }
}