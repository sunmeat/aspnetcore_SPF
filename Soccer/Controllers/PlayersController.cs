using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Soccer.Models;

namespace Soccer.Controllers
{
    public class PlayersController : Controller
    {
        private readonly SoccerContext _context;
        private const int PageSize = 5; // !!!

        public PlayersController(SoccerContext context)
        {
            _context = context;
        }

        // GET: Players
        public async Task<IActionResult> Index(
            string sortOrder, // !!!
            string? position,
            int? teamId,
            int? page)
        {
            // зберігаємо поточні параметри сортування
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["AgeSort"] = sortOrder == "age" ? "age_desc" : "age";
            ViewData["PositionSort"] = sortOrder == "position" ? "position_desc" : "position";
            ViewData["TeamSort"] = sortOrder == "team" ? "team_desc" : "team";

            // базовий запит
            var playersQuery = _context.Players
                .Include(p => p.Team)
                .AsQueryable();

            // фільтрація
            if (!string.IsNullOrWhiteSpace(position))
            {
                var searchTerm = position.Trim().ToLower();
                playersQuery = playersQuery.Where(p =>
                    p.Position != null && p.Position.ToLower().Contains(searchTerm));
            }

            if (teamId.HasValue && teamId.Value > 0)
            {
                playersQuery = playersQuery.Where(p => p.TeamId == teamId.Value);
            }

            // сортування
            playersQuery = sortOrder switch
            {
                "name_desc" => playersQuery.OrderByDescending(p => p.Name),
                "age" => playersQuery.OrderBy(p => p.Age),
                "age_desc" => playersQuery.OrderByDescending(p => p.Age),
                "position" => playersQuery.OrderBy(p => p.Position),
                "position_desc" => playersQuery.OrderByDescending(p => p.Position),
                "team" => playersQuery.OrderBy(p => p.Team!.Name),
                "team_desc" => playersQuery.OrderByDescending(p => p.Team!.Name),
                _ => playersQuery.OrderBy(p => p.Name) // за замовчуванням - за ім'ям за зростанням
            };

            // пагінація
            var count = await playersQuery.CountAsync();
            var pageNumber = page ?? 1;
            var items = await playersQuery
                .Skip((pageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // список команд для фільтру
            var teamList = new SelectList(
                await _context.Teams.OrderBy(t => t.Name).Select(t => new { t.Id, t.Name }).ToListAsync(),
                "Id", "Name", teamId);

            // ViewModel з усім цимесом :)
            var viewModel = new IndexViewModel
            {
                Players = items,
                Position = position,
                TeamId = teamId,
                TeamList = teamList,

                // пагінація
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(count / (double)PageSize),
                HasPrevious = pageNumber > 1,
                HasNext = pageNumber < (int)Math.Ceiling(count / (double)PageSize),

                // в посиланнях пагінації зберігаємо поточний сортувальний порядок
                CurrentSort = sortOrder
            };

            return View(viewModel);
        }

        // GET: Players/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Players == null)
            {
                return NotFound();
            }

            var players = await _context.Players
                .Include(p => p.Team)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (players == null)
            {
                return NotFound();
            }

            return View(players);
        }

        // GET: Players/Create
        public IActionResult Create()
        {
            ViewData["TeamId"] = new SelectList(_context.Teams, "Id", "Name");
            return View();
        }

        // POST: Players/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Age,Position,TeamId")] Player players)
        {
            try
            {
                _context.Add(players);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Index));
            }
          
        }

        // GET: Players/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Players == null)
            {
                return NotFound();
            }

            var players = await _context.Players.FindAsync(id);
            if (players == null)
            {
                return NotFound();
            }
            ViewData["TeamId"] = new SelectList(_context.Teams, "Id", "Name", players.TeamId);
            return View(players);
        }

        // POST: Players/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Age,Position,TeamId")] Player players)
        {
            if (id != players.Id)
            {
                return NotFound();
            }

            try
            {
                _context.Update(players);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayersExists(players.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));

        }

        // GET: Players/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Players == null)
            {
                return NotFound();
            }

            var players = await _context.Players
                .Include(p => p.Team)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (players == null)
            {
                return NotFound();
            }

            return View(players);
        }

        // POST: Players/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Players == null)
            {
                return Problem("Набір сутностей 'SoccerContext.Players' порожній.");
            }
            var players = await _context.Players.FindAsync(id);
            if (players != null)
            {
                _context.Players.Remove(players);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PlayersExists(int id)
        {
          return (_context.Players?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}