using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cocisiu_Beatrice_Lab2.Pages.BookPages;

internal static class AuthorOptions
{
    public static Task<List<SelectListItem>> LoadAsync(Cocisiu_Beatrice_Lab2Context context)
    {
        return context.Authors
            .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
            .Select(a => new SelectListItem
            {
                Value = a.ID.ToString(),
                Text = (a.FirstName + " " + a.LastName).Trim()
            })
            .ToListAsync();
    }
}
