using Cocisiu_Beatrice_Lab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Cocisiu_Beatrice_Lab2.Pages.AuthorPages;

public class IndexModel(Cocisiu_Beatrice_Lab2Context context) : PageModel
{
    public IList<Authors> Authors { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Authors = await context.Authors.OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToListAsync();
    }
}
