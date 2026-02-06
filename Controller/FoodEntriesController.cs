using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CaloriesTracker.Data;
using CaloriesTracker.Dto;
using CaloriesTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaloriesTracker.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodEntriesController : ControllerBase
    {
        private readonly CaloriesDbContext _context;

        public FoodEntriesController(CaloriesDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEntries()
        {
            var entries = await _context.FoodEntries
                .ToListAsync();
            return Ok(entries);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetEntries(int userId)
        {
            var entries = await _context.FoodEntries
                .Where(f => f.UserId == userId)
                .ToListAsync();
            return Ok(entries);
        }
 

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddEntry([FromBody] FoodEntryDto dto)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            );

            var entry = new FoodEntry
            {
                UserId = userId,
                FoodName = dto.FoodName,
                Calories = dto.Calories,
                Date = dto.Date ?? DateTime.UtcNow
            };

            _context.FoodEntries.Add(entry);
            await _context.SaveChangesAsync();

            return Ok(entry);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEntry(int id, UpdateFoodEntryDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var entry = await _context.FoodEntries
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (entry == null)
                return NotFound("Entry not found or not yours.");

            entry.FoodName = dto.FoodName;
            entry.Calories = dto.Calories;
            entry.Date = dto.Date;

            await _context.SaveChangesAsync();
            return Ok(entry);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEntry(int id)
        {
            var entry = await _context.FoodEntries.FindAsync(id);
            if (entry == null) return NotFound();

            _context.FoodEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
