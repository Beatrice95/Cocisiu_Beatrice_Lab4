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

    public BookData BookD { get; } = new();
    public int? BookID { get; private set; }

    public string TitleSort { get; private set; } = "";
    public string AuthorSort { get; private set; } = "";
    public string? CurrentFilter { get; private set; }

    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }

    public List<SelectListItem> Authors { get; private set; } = [];

    public async Task OnGetAsync(int? id, string? sortOrder, string? searchString)
    {
        TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        AuthorSort = sortOrder == "author" ? "author_desc" : "author";
        CurrentFilter = searchString;
        Authors = await AuthorOptions.LoadAsync(_context);
        var books = _context.Book.AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.BookCategories).ThenInclude(link => link.Category)
            .AsQueryable();
        if (AuthorID.HasValue)
        {
            books = books.Where(b => b.AuthorID == AuthorID.Value);
        }

        BookD.Books = await books.OrderBy(b => b.Title).ToListAsync();
        if (!string.IsNullOrEmpty(searchString))
        {
            BookD.Books = BookD.Books.Where(b => b.Title.Contains(searchString)
                || b.Author?.FirstName.Contains(searchString) == true
                || b.Author?.LastName.Contains(searchString) == true);
        }

        BookD.Books = sortOrder switch
        {
            "title_desc" => BookD.Books.OrderByDescending(b => b.Title),
            "author_desc" => BookD.Books.OrderByDescending(b => b.Author?.FullName),
            "author" => BookD.Books.OrderBy(b => b.Author?.FullName),
            _ => BookD.Books.OrderBy(b => b.Title)
        };

        if (id.HasValue && BookD.Books.FirstOrDefault(b => b.ID == id) is Book selectedBook)
        {
            BookID = selectedBook.ID;
            BookD.BookCategories = selectedBook.BookCategories;
            BookD.Categories = selectedBook.BookCategories.Select(link => link.Category);
        }
    }
}
