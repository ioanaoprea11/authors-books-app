using Microsoft.AspNetCore.Mvc;
using AuthorsBooksApp.API.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NationalitiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NationalitiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAllNationalities()
        {
            try
            {
                var nationalities = await _context.Nationalities
                    .Select(n => new { n.Code, n.Name })
                    .OrderBy(n => n.Name)
                    .ToListAsync();

                return Ok(nationalities);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
