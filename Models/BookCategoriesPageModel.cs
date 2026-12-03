using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Cocisiu_Beatrice_Lab2.Models;

public class BookCategoriesPageModel : PageModel
{
    public List<AssignedCategoryData> AssignedCategoryDataList { get; private set; } = [];

    protected async Task PopulateAssignedCategoryData(Cocisiu_Beatrice_Lab2Context context, Book book)
    {
        var assigned = book.BookCategories.Select(link => link.CategoryID).ToHashSet();
        AssignedCategoryDataList = await context.Category.OrderBy(category => category.ID)
            .Select(category => new AssignedCategoryData
            {
                CategoryID = category.ID,
                Name = category.CategoryName,
                Assigned = assigned.Contains(category.ID)
            }).ToListAsync();
    }

    protected async Task UpdateBookCategories(Cocisiu_Beatrice_Lab2Context context, int[] selectedCategories, Book book)
    {
        var selected = await context.Category.Where(c => selectedCategories.Contains(c.ID))
            .Select(c => c.ID).ToListAsync();
        var assigned = book.BookCategories.Select(link => link.CategoryID).ToHashSet();

        foreach (var link in book.BookCategories.Where(link => !selected.Contains(link.CategoryID)).ToList())
        {
            book.BookCategories.Remove(link);
        }

        foreach (var categoryID in selected.Except(assigned))
        {
            book.BookCategories.Add(new BookCategory { CategoryID = categoryID });
        }
    }
}
