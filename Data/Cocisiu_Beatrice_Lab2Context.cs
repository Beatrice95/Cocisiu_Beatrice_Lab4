using Microsoft.EntityFrameworkCore;

public class Cocisiu_Beatrice_Lab2Context(DbContextOptions<Cocisiu_Beatrice_Lab2Context> options) : DbContext(options)
{
    public DbSet<Cocisiu_Beatrice_Lab2.Models.Category> Category { get; set; } = default!;
    public DbSet<Cocisiu_Beatrice_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;
    public DbSet<Cocisiu_Beatrice_Lab2.Models.Authors> Authors { get; set; } = default!;
    public DbSet<Cocisiu_Beatrice_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Cocisiu_Beatrice_Lab2.Models.Publisher> Publisher { get; set; } = default!;
}
