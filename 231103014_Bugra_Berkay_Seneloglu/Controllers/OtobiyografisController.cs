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
    public class OtobiyografisController : Controller
    {
        private readonly SiteContext _context;

        public OtobiyografisController(SiteContext context)
        {
            _context = context;
        }

        // GET: Otobiyografis
        public async Task<IActionResult> Index()
        {
            return View(await _context.Otobiyografis.ToListAsync());
        }

        // GET: Otobiyografis/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var otobiyografi = await _context.Otobiyografis
                .FirstOrDefaultAsync(m => m.Id == id);
            if (otobiyografi == null)
            {
                return NotFound();
            }

            return View(otobiyografi);
        }

        // GET: Otobiyografis/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Otobiyografis/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Otobiyografibaslik,Otobiyografiicerik")] Otobiyografi otobiyografi)
        {
            if (ModelState.IsValid)
            {
                _context.Add(otobiyografi);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(otobiyografi);
        }

        // GET: Otobiyografis/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var otobiyografi = await _context.Otobiyografis.FindAsync(id);
            if (otobiyografi == null)
            {
                return NotFound();
            }
            return View(otobiyografi);
        }

        // POST: Otobiyografis/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Otobiyografibaslik,Otobiyografiicerik")] Otobiyografi otobiyografi)
        {
            if (id != otobiyografi.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(otobiyografi);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OtobiyografiExists(otobiyografi.Id))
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
            return View(otobiyografi);
        }

        // GET: Otobiyografis/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var otobiyografi = await _context.Otobiyografis
                .FirstOrDefaultAsync(m => m.Id == id);
            if (otobiyografi == null)
            {
                return NotFound();
            }

            return View(otobiyografi);
        }

        // POST: Otobiyografis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var otobiyografi = await _context.Otobiyografis.FindAsync(id);
            if (otobiyografi != null)
            {
                _context.Otobiyografis.Remove(otobiyografi);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OtobiyografiExists(int id)
        {
            return _context.Otobiyografis.Any(e => e.Id == id);
        }
    }
}
