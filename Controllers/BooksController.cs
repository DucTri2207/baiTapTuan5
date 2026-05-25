using baiTapTuan5.Data;
using baiTapTuan5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace baiTapTuan5.Controllers;

public class BooksController : Controller
{
    private readonly BookDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public BooksController(BookDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(int? categoryId)
    {
        var booksQuery = _context.Books
            .AsNoTracking()
            .Include(book => book.Category)
            .OrderBy(book => book.Id)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            booksQuery = booksQuery.Where(book => book.CategoryId == categoryId.Value);
        }

        var model = new BookListViewModel
        {
            SelectedCategoryId = categoryId,
            Books = await booksQuery.ToListAsync(),
            Categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(category => category.CategoryId)
                .Select(category => new CategoryBookCountViewModel
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    BookCount = category.Books.Count()
                })
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    public async Task<IActionResult> Create()
    {
        await PrepareFormDataAsync();
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Author,Price,Description,Image,CategoryId")] Book book)
    {
        await ValidateBookAsync(book);

        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await PrepareFormDataAsync(book.CategoryId);
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync(id.Value);
        if (book is null)
        {
            return NotFound();
        }

        await PrepareFormDataAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Price,Description,Image,CategoryId")] Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        await ValidateBookAsync(book);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await BookExistsAsync(book.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await PrepareFormDataAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is not null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PrepareFormDataAsync(int? selectedCategoryId = null)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.CategoryId)
            .ToListAsync();

        ViewBag.CategoryId = new SelectList(categories, nameof(Category.CategoryId), nameof(Category.CategoryName), selectedCategoryId);
        ViewBag.ImageFiles = GetImageFiles();
    }

    private async Task ValidateBookAsync(Book book)
    {
        if (!await _context.Categories.AnyAsync(category => category.CategoryId == book.CategoryId))
        {
            ModelState.AddModelError(nameof(Book.CategoryId), "Chủ đề không tồn tại.");
        }

        if (!string.IsNullOrWhiteSpace(book.Image) && !ImageExists(book.Image))
        {
            ModelState.AddModelError(nameof(Book.Image), "File ảnh phải nằm trong thư mục wwwroot/Content/ImageBooks.");
        }
    }

    private bool ImageExists(string fileName)
    {
        var imagePath = Path.Combine(_environment.WebRootPath, "Content", "ImageBooks", fileName);
        return System.IO.File.Exists(imagePath);
    }

    private IEnumerable<string> GetImageFiles()
    {
        var imageDirectory = Path.Combine(_environment.WebRootPath, "Content", "ImageBooks");

        if (!Directory.Exists(imageDirectory))
        {
            return [];
        }

        return Directory.EnumerateFiles(imageDirectory)
            .Select(Path.GetFileName)
            .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
            .Select(fileName => fileName!)
            .OrderBy(fileName => fileName);
    }

    private Task<bool> BookExistsAsync(int id)
    {
        return _context.Books.AnyAsync(book => book.Id == id);
    }
}
