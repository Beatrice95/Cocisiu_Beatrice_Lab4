using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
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

    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }

    public List<SelectListItem> Authors { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Authors = await AuthorOptions.LoadAsync(_context);
        var books = _context.Book.Include(b => b.Author).Include(b => b.Publisher).AsQueryable();
        if (AuthorID.HasValue)
        {
            books = books.Where(b => b.AuthorID == AuthorID.Value);
        }

        Book = await books.ToListAsync();
    }
}
