using baiTapTuan5.Data;
using baiTapTuan5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace baiTapTuan5.Controllers;

public class BooksController : Controller
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".svg"];
    private const long MaxImageSize = 2 * 1024 * 1024;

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
        ViewBag.RequireImage = true;
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Author,Price,Description,CategoryId")] Book book, IFormFile? imageFile)
    {
        ModelState.Remove(nameof(Book.Image));
        await ValidateBookAsync(book);
        ValidateImageFile(imageFile, isRequired: true);

        if (ModelState.IsValid)
        {
            book.Image = await SaveImageAsync(imageFile!);
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await PrepareFormDataAsync(book.CategoryId);
        ViewBag.RequireImage = true;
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
        ViewBag.RequireImage = false;
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Price,Description,CategoryId")] Book book, IFormFile? imageFile)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        var existingBook = await _context.Books.FindAsync(id);
        if (existingBook is null)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(Book.Image));
        await ValidateBookAsync(book);
        ValidateImageFile(imageFile, isRequired: false);

        if (ModelState.IsValid)
        {
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.Description = book.Description;
            existingBook.CategoryId = book.CategoryId;

            if (imageFile is not null && imageFile.Length > 0)
            {
                existingBook.Image = await SaveImageAsync(imageFile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        book.Image = existingBook.Image;
        await PrepareFormDataAsync(book.CategoryId);
        ViewBag.RequireImage = false;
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
    }

    private async Task ValidateBookAsync(Book book)
    {
        if (!await _context.Categories.AnyAsync(category => category.CategoryId == book.CategoryId))
        {
            ModelState.AddModelError(nameof(Book.CategoryId), "Chủ đề không tồn tại.");
        }
    }

    private void ValidateImageFile(IFormFile? imageFile, bool isRequired)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            if (isRequired)
            {
                ModelState.AddModelError("imageFile", "Vui lòng chọn ảnh bìa sách.");
            }

            return;
        }

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(extension))
        {
            ModelState.AddModelError("imageFile", "Ảnh phải có định dạng .jpg, .jpeg, .png, .webp hoặc .svg.");
        }

        if (imageFile.Length > MaxImageSize)
        {
            ModelState.AddModelError("imageFile", "Dung lượng ảnh không được vượt quá 2MB.");
        }
    }

    private async Task<string> SaveImageAsync(IFormFile imageFile)
    {
        var imageDirectory = Path.Combine(_environment.WebRootPath, "Content", "ImageBooks");
        if (!Directory.Exists(imageDirectory))
        {
            Directory.CreateDirectory(imageDirectory);
        }

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        var originalName = Path.GetFileNameWithoutExtension(imageFile.FileName).ToLowerInvariant();
        var safeName = Regex.Replace(originalName, @"[^a-z0-9]+", "-").Trim('-');

        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = "book";
        }

        var fileName = $"{safeName}-{Guid.NewGuid():N}{extension}";
        var savePath = Path.Combine(imageDirectory, fileName);

        await using var stream = System.IO.File.Create(savePath);
        await imageFile.CopyToAsync(stream);

        return fileName;
    }
}
