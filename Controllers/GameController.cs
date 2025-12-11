using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerGame106.Data;
using ServerGame106.Models;

namespace ServerGame106.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GameController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GameController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var levels = await _context.GameLevels.ToListAsync();
            return View(levels);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(GameLevel gameLevel)
        {
            if (ModelState.IsValid)
            {
                _context.GameLevels.Add(gameLevel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gameLevel);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var level = await _context.GameLevels.FindAsync(id);
            if (level == null) return NotFound();
            return View(level);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GameLevel gameLevel)
        {
            if (ModelState.IsValid)
            {
                _context.GameLevels.Update(gameLevel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gameLevel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var level = await _context.GameLevels.FindAsync(id);
            if (level == null) return NotFound();
            _context.GameLevels.Remove(level);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var level = await _context.GameLevels
                .Include(l => l.Questions)
                .FirstOrDefaultAsync(l => l.LevelId == id);
            if (level == null) return NotFound();
            return View(level);
        }

        public IActionResult CreateQuestion(int levelId)
        {
            var question = new Question { LevelId = levelId };
            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion(Question question)
        {
            if (ModelState.IsValid)
            {
                _context.Questions.Add(question);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", new { id = question.LevelId });
            }
            return View(question);
        }
    }
}
