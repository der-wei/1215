using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkExchange.Models;
using WorkExchange.ViewModel;
using WorkExchange.ViewModels;

namespace WorkExchange.Controllers
{
    public class WorkerProfilesController : Controller
    {
        private readonly MVCContext _context;

        public WorkerProfilesController(MVCContext context)
        {
            _context = context;
        }

        // GET: WorkerProfiles
        public async Task<IActionResult> Index()
        {
            var proficiencyTexts = new[] { "", "基礎", "日常會話", "流利", "母語" };
            var mVCContext = _context.WorkerProfiles
                .Include(wp => wp.Worker)
                .Include(wp => wp.WorkerLanguages).ThenInclude(wl => wl.Language)
                .Include(wp => wp.WorkerSkills).ThenInclude(ws => ws.Skill)
                .Where(wp => wp.Worker.Role == 1 && wp.Worker.IsActive == true)
                .Select(wp => new WorkerProfileViewModel
                {
                    Id = wp.Worker.Id,
                    Name = wp.Worker.Name,
                    WorkerId = wp.WorkerId,
                    Country = wp.Country,
                    SelfIntro = wp.SelfIntro,
                    CreatedAt = wp.CreatedAt,
                    UpdatedAt = wp.UpdatedAt,

                    // 語言：中文：母語　英文：日常會話
                    WorkerLanguages = string.Join("　",
                    wp.WorkerLanguages
                    .OrderByDescending(wl => wl.Proficiency)
                    .Select(wl => $"{wl.Language.Name}：{proficiencyTexts[(int)wl.Proficiency]}")),
                   

                    // 技能：房務清潔(Lv.2)　攝影(Lv.2)
                    WorkerSkills = string.Join("　",
                    wp.WorkerSkills
                    .Select(ws => $"{ws.Skill.Name}(Lv.{ws.ExperienceLevel})"))
                });

            return View(await mVCContext.ToListAsync());
        }

        // GET: WorkerProfiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workerProfile = await _context.WorkerProfiles
                .Include(w => w.Worker)
                .FirstOrDefaultAsync(m => m.WorkerId == id);
            if (workerProfile == null)
            {
                return NotFound();
            }

            return View(workerProfile);
        }

        // GET: WorkerProfiles/Create
        public IActionResult Create()
        {
            ViewData["WorkerId"] = new SelectList(_context.Users, "Id", "Email");
            return View();
        }

        // POST: WorkerProfiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WorkerId,Country,SelfIntro,CreatedAt,UpdatedAt")] WorkerProfile workerProfile)
        {
            if (ModelState.IsValid)
            {
                _context.Add(workerProfile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["WorkerId"] = new SelectList(_context.Users, "Id", "Email", workerProfile.WorkerId);
            return View(workerProfile);
        }

        // GET: WorkerProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workerProfile = await _context.WorkerProfiles.FindAsync(id);
            if (workerProfile == null)
            {
                return NotFound();
            }
            ViewData["WorkerId"] = new SelectList(_context.Users, "Id", "Email", workerProfile.WorkerId);
            return View(workerProfile);
        }

        // POST: WorkerProfiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("WorkerId,Country,SelfIntro,CreatedAt,UpdatedAt")] WorkerProfile workerProfile)
        {
            if (id != workerProfile.WorkerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(workerProfile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WorkerProfileExists(workerProfile.WorkerId))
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
            ViewData["WorkerId"] = new SelectList(_context.Users, "Id", "Email", workerProfile.WorkerId);
            return View(workerProfile);
        }

        // GET: WorkerProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workerProfile = await _context.WorkerProfiles
                .Include(w => w.Worker)
                .FirstOrDefaultAsync(m => m.WorkerId == id);
            if (workerProfile == null)
            {
                return NotFound();
            }

            return View(workerProfile);
        }

        // POST: WorkerProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var workerProfile = await _context.WorkerProfiles.FindAsync(id);
            if (workerProfile != null)
            {
                _context.WorkerProfiles.Remove(workerProfile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WorkerProfileExists(int id)
        {
            return _context.WorkerProfiles.Any(e => e.WorkerId == id);
        }
    }
}
