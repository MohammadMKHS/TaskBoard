using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Models;
using TaskBoard.ViewModels;

namespace TaskBoard.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects.ToListAsync();
            return View(projects);
        }

        public async Task<IActionResult> Details(int id)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
            if (project == null) return NotFound();
            return View(project);
        }

        // GET: /Projects/Create
        public IActionResult Create()
        {
            return View(new ProjectFormViewModel());
        }

        // POST: /Projects/Create
        [HttpPost]
        public async Task<IActionResult> Create(ProjectFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Map ViewModel → EF Model
                var project = new Project
                {
                    Name = viewModel.Name,
                    Description = viewModel.Description
                };

                _context.Projects.Add(project);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: /Projects/Edit/1
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            // Map EF Model → ViewModel
            var viewModel = new ProjectFormViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description
            };

            return View(viewModel);
        }

        // POST: /Projects/Edit/1
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProjectFormViewModel viewModel)
        {
            if (id != viewModel.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var project = await _context.Projects.FindAsync(id);
                if (project == null) return NotFound();

                // Map ViewModel → EF Model
                project.Name = viewModel.Name;
                project.Description = viewModel.Description;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: /Projects/Delete/1
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        // POST: /Projects/Delete/1
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}