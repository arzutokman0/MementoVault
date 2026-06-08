using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MementoVault.Models;
using MementoVault.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.IO;

public class MemoryItemsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MemoryItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: MEMORYITEMS
    // .Include(m => m.EmotionTag) ekledik ki anasayfadaki kartlarda duygu isimleri görünebilsin!
    public async Task<IActionResult> Index()
    {
        var memoryItems = await _context.MemoryItems
            .Include(m => m.EmotionTag)
            .ToListAsync();
        return View(memoryItems);
    }

    // GET: MEMORYITEMS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var memoryitem = await _context.MemoryItems
            .Include(m => m.EmotionTag)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (memoryitem == null)
        {
            return NotFound();
        }

        return View(memoryitem);
    }

    // GET: MEMORYITEMS/Create
    // Sayfa açılırken veritabanındaki duyguları çekip kutunun içine isimleriyle (TagName) doldurur
    public IActionResult Create()
    {
        ViewData["EmotionTagId"] = new SelectList(_context.EmotionTags, "Id", "TagName");
        return View();
    }

    // POST: MEMORYITEMS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,DateCreated,Time,Song,Location,EmotionTagId")] MemoryItem memoryitem, IFormFile imageFile)
    {
        if (ModelState.IsValid)
        {
            // Bilgisayardan veya telefondan seçilen fotoğrafı yükleyen motor:
            if (imageFile != null && imageFile.Length > 0)
            {
                // Fotoğrafa çakışmaması için benzersiz bir isim veriyoruz (Guid)
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var filePath = Path.Combine(directoryPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Veritabanına dosyanın sunucudaki yolunu kaydediyoruz
                memoryitem.ImageUrl = "/images/" + fileName;
            }

            _context.Add(memoryitem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["EmotionTagId"] = new SelectList(_context.EmotionTags, "Id", "TagName", memoryitem.EmotionTagId);
        return View(memoryitem);
    }

    // GET: MEMORYITEMS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var memoryitem = await _context.MemoryItems.FindAsync(id);
        if (memoryitem == null)
        {
            return NotFound();
        }

        ViewData["EmotionTagId"] = new SelectList(_context.EmotionTags, "Id", "TagName", memoryitem.EmotionTagId);
        return View(memoryitem);
    }

    // POST: MEMORYITEMS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,DateCreated,Time,Song,ImageUrl,Location,EmotionTagId")] MemoryItem memoryitem, IFormFile? imageFile)
    {
        if (id != memoryitem.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Düzenleme sayfasında yeni bir fotoğraf seçildiyse eskisini güncelle
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }

                    var filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    memoryitem.ImageUrl = "/images/" + fileName;
                }

                _context.Update(memoryitem);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MemoryItemExists(memoryitem.Id))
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

        ViewData["EmotionTagId"] = new SelectList(_context.EmotionTags, "Id", "TagName", memoryitem.EmotionTagId);
        return View(memoryitem);
    }

    // GET: MEMORYITEMS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var memoryitem = await _context.MemoryItems
            .Include(m => m.EmotionTag)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (memoryitem == null)
        {
            return NotFound();
        }

        return View(memoryitem);
    }

    // POST: MEMORYITEMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var memoryitem = await _context.MemoryItems.FindAsync(id);
        if (memoryitem != null)
        {
            _context.MemoryItems.Remove(memoryitem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MemoryItemExists(int? id)
    {
        return _context.MemoryItems.Any(e => e.Id == id);
    }
}