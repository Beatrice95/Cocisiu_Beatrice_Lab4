using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cocisiu_Beatrice_Lab2.Models;

namespace Cocisiu_Beatrice_Lab3.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Cocisiu_Beatrice_Lab2Context _context;

    public IndexModel(Cocisiu_Beatrice_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;

    public int? CategoryID { get; private set; }
    public IEnumerable<Book>? Books { get; private set; }

    public async Task OnGetAsync(int? id)
    {
        Category = await _context.Category.ToListAsync();
        if (id.HasValue)
        {
            CategoryID = id;
            Books = await _context.Book
                .Where(book => book.BookCategories.Any(link => link.CategoryID == id))
                .Include(book => book.Author)
                .ToListAsync();
        }
    }
}
