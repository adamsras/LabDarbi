using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Lab2.DataAccess;

public class RecipeDbContext : DbContext
{
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Category> Categories { get; set; }

    public RecipeDbContext() { }

    public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options) { }

    public static string DatabaseFilePath
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Lab2.slnx")))
                    return Path.Combine(dir.FullName, "Lab2.DataAccess", "Recipes.mdf");
                dir = dir.Parent;
            }
            return Path.Combine(AppContext.BaseDirectory, "Recipes.mdf");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var conn = new SqlConnectionStringBuilder
        {
            DataSource = @"(LocalDB)\MSSQLLocalDB",
            InitialCatalog = "Lab2_Recipes_231RDB279",
            AttachDBFilename = DatabaseFilePath,
            IntegratedSecurity = true,
            TrustServerCertificate = true
        };
        optionsBuilder.UseSqlServer(conn.ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Recipes)
            .WithOne(r => r.Category)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Ingredients)
            .WithOne(i => i.Recipe)
            .HasForeignKey(i => i.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
