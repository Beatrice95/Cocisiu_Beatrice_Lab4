using Cocisiu_Beatrice_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cocisiu_Beatrice_Lab2.Pages.BookPages;

public class CreateModel(Cocisiu_Beatrice_Lab2Context context) : BookCategoriesPageModel
{
    public Book Book { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    private async Task LoadOptionsAsync()
    {
        await PopulateAssignedCategoryData(context, Book);
        ViewData["AuthorID"] = await AuthorOptions.LoadAsync(context);
        ViewData["PublisherID"] = new SelectList(context.Publisher, "ID", "PublisherName");
    }

    public async Task<IActionResult> OnPostAsync(int[] selectedCategories)
    {
        var valid = await TryUpdateModelAsync(Book, "Book", b => b.Title, b => b.AuthorID,
            b => b.Price, b => b.PublishingDate, b => b.PublisherID);
        await UpdateBookCategories(context, selectedCategories, Book);
        if (!valid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        context.Book.Add(Book);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
