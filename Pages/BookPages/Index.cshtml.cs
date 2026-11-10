using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cocisiu_Beatrice_Lab2.Models;

namespace Cocisiu_Beatrice_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Cocisiu_Beatrice_Lab2Context _context;

    public IndexModel(Cocisiu_Beatrice_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Book = await _context.Book
            .Include(b => b.Publisher)
            .ToListAsync();

    }
}
