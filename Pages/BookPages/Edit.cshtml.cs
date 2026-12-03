using Cocisiu_Beatrice_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cocisiu_Beatrice_Lab2.Pages.BookPages;

public class EditModel(Cocisiu_Beatrice_Lab2Context context) : BookCategoriesPageModel
{
    public Book Book { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var book = await BooksWithCategories().AsNoTracking().FirstOrDefaultAsync(b => b.ID == id);
        if (book is null)
        {
            return NotFound();
        }

        Book = book;
        await LoadOptionsAsync();
        return Page();
    }

    private IQueryable<Book> BooksWithCategories() => context.Book
        .Include(b => b.Author)
        .Include(b => b.Publisher)
        .Include(b => b.BookCategories).ThenInclude(link => link.Category);

    private async Task LoadOptionsAsync()
    {
        await PopulateAssignedCategoryData(context, Book);
        ViewData["AuthorID"] = await AuthorOptions.LoadAsync(context);
        ViewData["PublisherID"] = new SelectList(context.Publisher, "ID", "PublisherName");
    }

    public async Task<IActionResult> OnPostAsync(int? id, int[] selectedCategories)
    {
        var book = await BooksWithCategories().FirstOrDefaultAsync(b => b.ID == id);
        if (book is null)
        {
            return NotFound();
        }

        Book = book;
        var valid = await TryUpdateModelAsync(Book, "Book", b => b.Title, b => b.AuthorID,
            b => b.Price, b => b.PublishingDate, b => b.PublisherID);
        await UpdateBookCategories(context, selectedCategories, Book);
        if (!valid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
