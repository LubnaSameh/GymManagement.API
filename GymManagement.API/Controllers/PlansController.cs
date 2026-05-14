using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.API.Models; 

namespace GymManagement.API.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class PlansController : ControllerBase
    {
        private readonly GymDbContext _context;

        public PlansController(GymDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Plan>>> GetPlans()
        {
            return await _context.Plans.ToListAsync();
        }
    }
}