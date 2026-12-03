using Cocisiu_Beatrice_Lab2.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cocisiu_Beatrice_Lab2.Models;

namespace Cocisiu_Beatrice_Lab2.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Cocisiu_Beatrice_Lab2Context _context;

    public IndexModel(Cocisiu_Beatrice_Lab2Context context)
    {
        _context = context;
    }

    public PublisherIndexData PublisherData { get; } = new();
    public int? PublisherID { get; private set; }

    public async Task OnGetAsync(int? id)
    {
        PublisherData.Publishers = await _context.Publisher
            .Include(p => p.Books!)
            .ThenInclude(b => b.Author)
            .OrderBy(p => p.PublisherName)
            .ToListAsync();
        if (id.HasValue)
        {
            PublisherID = id;
            PublisherData.Books = PublisherData.Publishers.SingleOrDefault(p => p.ID == id)?.Books;
        }
    }
}
