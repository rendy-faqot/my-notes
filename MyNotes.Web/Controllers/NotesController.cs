using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyNotes.Web.Interfaces;
using MyNotes.Web.Models;
using MyNotes.Web.Repository;

namespace MyNotes.Web.Controllers
{
    public class NotesController : Controller
    {
        private readonly INoteService _noteService;
        private readonly MyNotesDbContext _db;

        public NotesController(INoteService noteService, MyNotesDbContext db)
        {
            _noteService = noteService;
            _db = db;
        }

        // GET: Notes
        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 5;

            var items = await _noteService.GetAll(search, page, pageSize);
            int totalItems = await _noteService.Count(search);

            ViewData["CurrentFilter"] = search;
            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(items);
        }

        // GET: Notes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var note = await _noteService.GetById(id.Value);

            return View(note);
        }

        // GET: Notes/Create
        public IActionResult Create()
        {
            ViewBag.Categories = _db.Category.ToList();
            return View();
        }

        // POST: Notes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,CategoryId")] Note note)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _db.Category.ToList();
                return View(note);
            }

            await _noteService.Create(note);
            return RedirectToAction(nameof(Index));
        }

        // GET: Notes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var note = await _noteService.GetById(id.Value);

            ViewBag.Categories = _db.Category.ToList();
            return View(note);
        }

        // POST: Notes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,CategoryId")] Note note)
        {
            if (id != note.Id)
            {
                return NotFound();
            }
            
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _db.Category.ToList();
                return View(note);
            }

            try
            {
                await _noteService.Update(note);
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NoteExists(note.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // GET: Notes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var note = await _noteService.GetById(id.Value);
            return View(note);
        }

        // POST: Notes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _noteService.SoftDelete(id);
            return RedirectToAction(nameof(Index));
        }

        private bool NoteExists(int id)
        {
            return _db.Notes.Any(e => e.Id == id);
        }
    }
}
