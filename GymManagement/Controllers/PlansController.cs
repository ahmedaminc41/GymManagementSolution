using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{

    // CLR
    public class PlansController : Controller
    {
        //private readonly GymDbContext _context = new GymDbContext();
        private readonly IPlanRepository _planRepository; // null

        public PlansController(IPlanRepository planRepository) // ASK CLR To Inject Object From Class Which Implement IPlanRepository
        {
            _planRepository  = planRepository;
        }

        // Index

        // GET: /Plans/Index  ---> Index --> List All Plans
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            //var plans = await _context.Plans.ToListAsync();
            var plans = await _planRepository.GetAllAsync(ct: ct);

            return View(plans); // Index
        }

        // Details
        // GET: /Plans/Details/1
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            //var plan = await _context.Plans.FirstOrDefaultAsync(P => P.Id == id);
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null) return RedirectToAction(nameof(Index));

            return View(plan);
        }

    }
}
