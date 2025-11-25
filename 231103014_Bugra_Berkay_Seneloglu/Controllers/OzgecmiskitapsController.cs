using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _231103014_Bugra_Berkay_Seneloglu.DAL;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
    public class OzgecmiskitapsController : Controller
    {
        private readonly SiteContext _context;

        public OzgecmiskitapsController(SiteContext context)
        {
            _context = context;
        }

        // GET: Ozgecmiskitaps
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ozgecmiskitaps.ToListAsync());
        }

        // GET: Ozgecmiskitaps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ozgecmiskitap = await _context.Ozgecmiskitaps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ozgecmiskitap == null)
            {
                return NotFound();
            }

            return View(ozgecmiskitap);
        }

        // GET: Ozgecmiskitaps/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ozgecmiskitaps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Ozgecmisbaslik,Ozgecmiskatiptarihi,Ozgecmiskitapismi")] Ozgecmiskitap ozgecmiskitap)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ozgecmiskitap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ozgecmiskitap);
        }

        // GET: Ozgecmiskitaps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ozgecmiskitap = await _context.Ozgecmiskitaps.FindAsync(id);
            if (ozgecmiskitap == null)
            {
                return NotFound();
            }
            return View(ozgecmiskitap);
        }

        // POST: Ozgecmiskitaps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ozgecmisbaslik,Ozgecmiskatiptarihi,Ozgecmiskitapismi")] Ozgecmiskitap ozgecmiskitap)
        {
            if (id != ozgecmiskitap.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ozgecmiskitap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OzgecmiskitapExists(ozgecmiskitap.Id))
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
            return View(ozgecmiskitap);
        }

        // GET: Ozgecmiskitaps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ozgecmiskitap = await _context.Ozgecmiskitaps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ozgecmiskitap == null)
            {
                return NotFound();
            }

            return View(ozgecmiskitap);
        }

        // POST: Ozgecmiskitaps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ozgecmiskitap = await _context.Ozgecmiskitaps.FindAsync(id);
            if (ozgecmiskitap != null)
            {
                _context.Ozgecmiskitaps.Remove(ozgecmiskitap);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OzgecmiskitapExists(int id)
        {
            return _context.Ozgecmiskitaps.Any(e => e.Id == id);
        }
    }
}
