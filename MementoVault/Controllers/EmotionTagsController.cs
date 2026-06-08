
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MementoVault.Models;
using MementoVault.Data;

public class EmotionTagsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmotionTagsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EMOTIONTAGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.EmotionTags.ToListAsync());
    }

    // GET: EMOTIONTAGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var emotiontag = await _context.EmotionTags
            .FirstOrDefaultAsync(m => m.Id == id);
        if (emotiontag == null)
        {
            return NotFound();
        }

        return View(emotiontag);
    }

    // GET: EMOTIONTAGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EMOTIONTAGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,TagName,MemoryItems")] EmotionTag emotiontag)
    {
        if (ModelState.IsValid)
        {
            _context.Add(emotiontag);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(emotiontag);
    }

    // GET: EMOTIONTAGS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var emotiontag = await _context.EmotionTags.FindAsync(id);
        if (emotiontag == null)
        {
            return NotFound();
        }
        return View(emotiontag);
    }

    // POST: EMOTIONTAGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,TagName,MemoryItems")] EmotionTag emotiontag)
    {
        if (id != emotiontag.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(emotiontag);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmotionTagExists(emotiontag.Id))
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
        return View(emotiontag);
    }

    // GET: EMOTIONTAGS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var emotiontag = await _context.EmotionTags
            .FirstOrDefaultAsync(m => m.Id == id);
        if (emotiontag == null)
        {
            return NotFound();
        }

        return View(emotiontag);
    }

    // POST: EMOTIONTAGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var emotiontag = await _context.EmotionTags.FindAsync(id);
        if (emotiontag != null)
        {
            _context.EmotionTags.Remove(emotiontag);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EmotionTagExists(int? id)
    {
        return _context.EmotionTags.Any(e => e.Id == id);
    }
}
