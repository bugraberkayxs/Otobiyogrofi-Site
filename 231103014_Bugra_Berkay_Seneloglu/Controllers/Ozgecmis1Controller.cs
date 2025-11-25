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
    public class Ozgecmis1Controller : Controller
    {
        private readonly SiteContext _context;

        public Ozgecmis1Controller(SiteContext context)
        {
            _context = context;
        }

        // GET: Ozgecmis1
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ozgecmis.ToListAsync());
        }

        // GET: Ozgecmis1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ozgecmis = await _context.Ozgecmis
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ozgecmis == null)
            {
                return NotFound();
            }

            return View(ozgecmis);
        }

        // GET: Ozgecmis1/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ozgecmis1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Ozgecmisbaslik,Ozgecmiscocuklari,Ozgecmistarih,Ozgecmisicerik")] Ozgecmis ozgecmis)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ozgecmis);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ozgecmis);
        }

        // GET: Ozgecmis1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ozgecmis = await _context.Ozgecmis.FindAsync(id);
            if (ozgecmis == null)
            {
                return NotFound();
            }
            return View(ozgecmis);
        }

        // POST: Ozgecmis1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ozgecmisbaslik,Ozgecmiscocuklari,Ozgecmistarih,Ozgecmisicerik")] Ozgecmis ozgecmis)
        {
            if (id != ozgecmis.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ozgecmis);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OzgecmisExists(ozgecmis.Id))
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
            return View(ozgecmis);
        }

        // GET: Ozgecmis1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ozgecmis = await _context.Ozgecmis
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ozgecmis == null)
            {
                return NotFound();
            }

            return View(ozgecmis);
        }

        // POST: Ozgecmis1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ozgecmis = await _context.Ozgecmis.FindAsync(id);
            if (ozgecmis != null)
            {
                _context.Ozgecmis.Remove(ozgecmis);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OzgecmisExists(int id)
        {
            return _context.Ozgecmis.Any(e => e.Id == id);
        }
    }
}
