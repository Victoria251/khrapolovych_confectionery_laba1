using Microsoft.AspNetCore.Mvc;
using ConfectioneryApi.Models;
using ConfectioneryApi.Dtos;
using ConfectioneryApi.Data;

namespace ConfectioneryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Маршрут: /api/pastries
    public class PastriesController : ControllerBase
    {
        // GET /api/pastries
        [HttpGet]
        public ActionResult<List<Pastry>> GetAllPastries()
        {
            return Ok(InMemoryStorage.Pastries);
        }

        // GET /api/pastries/{id}
        [HttpGet("{id}")]
        public ActionResult<Pastry> GetPastryById(int id)
        {
            var pastry = InMemoryStorage.Pastries.FirstOrDefault(p => p.Id == id);
            if (pastry == null)
            {
                return NotFound();
            }
            return Ok(pastry);
        }

        // POST /api/pastries
        [HttpPost]
        public ActionResult<Pastry> CreatePastry(CreatePastryDto createDto)
        {
            var newPastry = new Pastry
            {
                Id = InMemoryStorage.GetNextPastryId(),
                Name = createDto.Name,
                Price = createDto.Price
            };
            
            InMemoryStorage.Pastries.Add(newPastry);
            
            return CreatedAtAction(nameof(GetPastryById), new { id = newPastry.Id }, newPastry);
        }

        // PUT /api/pastries/{id}
        [HttpPut("{id}")]
        public IActionResult UpdatePastry(int id, UpdatePastryDto updateDto)
        {
            var pastry = InMemoryStorage.Pastries.FirstOrDefault(p => p.Id == id);
            if (pastry == null)
            {
                return NotFound();
            }

            pastry.Name = updateDto.Name;
            pastry.Price = updateDto.Price;

            return NoContent();
        }

        // DELETE /api/pastries/{id}
        [HttpDelete("{id}")]
        public IActionResult DeletePastry(int id)
        {
            var pastry = InMemoryStorage.Pastries.FirstOrDefault(p => p.Id == id);
            if (pastry == null)
            {
                return NotFound();
            }

            InMemoryStorage.Pastries.Remove(pastry);
            
            return NoContent();
        }

        // DELETE /api/pastries
        [HttpDelete]
        public IActionResult DeleteAllPastries()
        {
            InMemoryStorage.Pastries.Clear();
            return Ok(new { message = "All pastries have been deleted." });
        }
    }
}