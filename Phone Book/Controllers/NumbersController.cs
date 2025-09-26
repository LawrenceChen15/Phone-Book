using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Phone_Book.Data;
using Phone_Book.Models;

namespace Phone_Book.Controllers
{
    public class NumbersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NumbersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Numbers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Numbers.ToListAsync());
        }

        //Get: showsearch form
        public async Task<IActionResult> ShowSearchForm()
        {
            return View();
        }

        //POST: Jokes/ShowSearchResults
        public async Task<IActionResult> ShowSearchResults(String SearchPhrase)
        {
            return View("Index", await _context.Numbers.Where(j => j.Name.Contains(SearchPhrase)).ToListAsync());
        }


        // GET: Numbers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var numbers = await _context.Numbers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (numbers == null)
            {
                return NotFound();
            }

            return View(numbers);
        }


        [Authorize]
        // GET: Numbers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Numbers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,PhoneNumber")] Numbers numbers)
        {
            if (ModelState.IsValid)
            {
                _context.Add(numbers);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(numbers);
        }

        // GET: Numbers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var numbers = await _context.Numbers.FindAsync(id);
            if (numbers == null)
            {
                return NotFound();
            }
            return View(numbers);
        }

        // POST: Numbers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,PhoneNumber")] Numbers numbers)
        {
            if (id != numbers.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(numbers);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NumbersExists(numbers.Id))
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
            return View(numbers);
        }

        // GET: Numbers/Delete/5
        [Authorize]

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var numbers = await _context.Numbers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (numbers == null)
            {
                return NotFound();
            }

            return View(numbers);
        }

        // POST: Numbers/Delete/5
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var numbers = await _context.Numbers.FindAsync(id);
            if (numbers != null)
            {
                _context.Numbers.Remove(numbers);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NumbersExists(int id)
        {
            return _context.Numbers.Any(e => e.Id == id);
        }
    }
}
