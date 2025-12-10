using ManageEventBackend.Models;
using ManageEventBackend.Services;
using ManageEventBackend.DTOs;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ManageEventBackend.Controllers
{
    [Route("api/registrations")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly MongoService _mongo;

        public RegistrationController(MongoService mongo)
        {
            _mongo = mongo;
        }

        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetRegistrantsByEvent(string eventId)
        {
            var registrations = await _mongo.Registrations
                .Find(r => r.EventId == eventId)
                .ToListAsync();

            var responseList = new List<RegistrantResponse>();


            foreach (var reg in registrations)
            {
     
                var user = await _mongo.Users.Find(u => u.Id == reg.UserId).FirstOrDefaultAsync();
                
                if (user != null)
                {
   
                    responseList.Add(new RegistrantResponse
                    {
                        UserId = user.Id ?? "",
                        Name = user.Username,
                        Email = user.Email
                    });
                }
                else
                {
   
                    responseList.Add(new RegistrantResponse
                    {
                        UserId = reg.UserId,
                        Name = "Unknown User",
                        Email = "No Email"
                    });
                }
            }

            return Ok(responseList);
        }


        [HttpPost]
        public async Task<IActionResult> RegisterEvent([FromBody] Registration reg)
        {

            var existing = await _mongo.Registrations
                .Find(r => r.UserId == reg.UserId && r.EventId == reg.EventId)
                .FirstOrDefaultAsync();
            
            if (existing != null)
            {
                return StatusCode(409, "User already registered for this event.");
            }

            reg.RegisteredAt = DateTime.UtcNow;
            reg.CreatedAt = DateTime.UtcNow;
            await _mongo.Registrations.InsertOneAsync(reg);
            return StatusCode(201, reg);
        }

        [HttpGet("my-events")]
        public async Task<IActionResult> GetMyEvents([FromQuery] string userId)
        {
    
            var registrations = await _mongo.Registrations
                .Find(r => r.UserId == userId)
                .ToListAsync();

            if (!registrations.Any()) return Ok(new List<Event>());

            var eventIds = registrations.Select(r => r.EventId).ToList();
            var filter = Builders<Event>.Filter.In(e => e.Id, eventIds);
            var myEvents = await _mongo.Events.Find(filter).ToListAsync();

            return Ok(myEvents);
        }

  
        [HttpGet("check")]
        public async Task<IActionResult> CheckRegistration([FromQuery] string userId, [FromQuery] string eventId)
        {
            var existing = await _mongo.Registrations
                .Find(r => r.UserId == userId && r.EventId == eventId)
                .FirstOrDefaultAsync();

            bool isRegistered = existing != null;
            return Ok(isRegistered);
        }

    
        [HttpDelete]
        public async Task<IActionResult> CancelRegistration([FromQuery] string userId, [FromQuery] string eventId)
        {
            var result = await _mongo.Registrations
                .DeleteOneAsync(r => r.UserId == userId && r.EventId == eventId);

            if (result.DeletedCount == 0) return NotFound();
            return Ok();
        }
    }
}