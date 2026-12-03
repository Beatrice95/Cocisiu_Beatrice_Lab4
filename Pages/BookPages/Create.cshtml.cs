using Cocisiu_Beatrice_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cocisiu_Beatrice_Lab2.Pages.BookPages;

public class CreateModel : PageModel
{
    private readonly Cocisiu_Beatrice_Lab2Context _context;

    public CreateModel(Cocisiu_Beatrice_Lab2Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadOptionsAsync();
        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    private async Task LoadOptionsAsync()
    {
        ViewData["AuthorID"] = await AuthorOptions.LoadAsync(_context);
        ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
    }

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
