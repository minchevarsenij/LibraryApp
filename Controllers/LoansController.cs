using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class LoansController : Controller
    {
        private readonly LibraryContext _context;

        public LoansController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /Loans
        public async Task<IActionResult> Index()
        {
            var loans = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .ToListAsync();
            return View(loans);
        }

        // GET: /Loans/Create
        public IActionResult Create()
        {
            ViewBag.Books   = new SelectList(_context.Books,   "Id", "Title");
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName");
            return View();
        }

        // POST: /Loans/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Loan loan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Books   = new SelectList(_context.Books,   "Id", "Title",    loan.BookId);
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", loan.MemberId);
            return View(loan);
        }

        // GET: /Loans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null) return NotFound();
            ViewBag.Books   = new SelectList(_context.Books,   "Id", "Title",    loan.BookId);
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", loan.MemberId);
            return View(loan);
        }

        // POST: /Loans/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Loan loan)
        {
            if (id != loan.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(loan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Books   = new SelectList(_context.Books,   "Id", "Title",    loan.BookId);
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", loan.MemberId);
            return View(loan);
        }

        // GET: /Loans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (loan == null) return NotFound();
            return View(loan);
        }

        // POST: /Loans/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan != null) _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
