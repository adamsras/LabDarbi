using Lab2.DataAccess;
using Microsoft.EntityFrameworkCore;

System.Console.OutputEncoding = System.Text.Encoding.UTF8;
System.Console.WriteLine("Lab2");
System.Console.WriteLine("Ādams Rasims, 231RDB279");

try
{
    using var db = new RecipeDbContext();
    db.Database.Migrate();
    SeedData(db);

    System.Console.WriteLine("Receptes līdz 20 min:");
    var recs = db.Recipes.AsNoTracking()
        .Where(r => r.PreparationTimeMinutes <= 20)
        .OrderBy(r => r.Name)
        .ToList();
    foreach (var rec in recs)
        System.Console.WriteLine($"{rec.Name}: {rec.PreparationTimeMinutes} min");

    System.Console.WriteLine("Pankūkas:");
    var p = db.Recipes.AsNoTracking()
        .Include(r => r.Ingredients)
        .Include(r => r.Category)
        .FirstOrDefault(r => r.Name == "Pankūkas");
    if (p == null)
        System.Console.WriteLine("Nav atrasta");
    else
    {
        System.Console.WriteLine($"{p.Name} ({p.Category?.Name ?? "Bez kategorijas"})");
        foreach (var ing in p.Ingredients.OrderBy(i => i.Id))
            System.Console.WriteLine($"{ing.Name}: {ing.Quantity:0.##} {ing.Unit}");
    }

    DemonstrateChanges(db);

    System.Console.WriteLine("Kategorijas:");
    var cats = db.Categories.AsNoTracking().OrderBy(c => c.Name)
        .Select(c => new { c.Name, Cnt = c.Recipes.Count }).ToList();
    foreach (var cat in cats)
        System.Console.WriteLine($"{cat.Name}: {cat.Cnt}");

    System.Console.WriteLine("Gatavs");
}
catch (Exception ex)
{
    System.Console.Error.WriteLine($"Kļūda: {ex.Message}");
    System.Console.Error.WriteLine("Pārbaudi LocalDB.");
    Environment.ExitCode = 1;
}

static void SeedData(RecipeDbContext db)
{
    if (db.Recipes.Any()) return;

    var br = db.Categories.FirstOrDefault(c => c.Name == "Brokastis")
        ?? new Category { Name = "Brokastis", Description = "Receptes dienas sākumam." };
    var sal = db.Categories.FirstOrDefault(c => c.Name == "Salāti")
        ?? new Category { Name = "Salāti", Description = "Svaigi dārzeņu ēdieni." };
    db.Recipes.AddRange(
        new Recipe
        {
            Name = "Pankūkas", Description = "Sajauc sastāvdaļas un cep uz pannas.",
            PreparationTimeMinutes = 25, Category = br,
            Ingredients = new()
            {
                new() { Name = "Milti", Quantity = 200, Unit = "g" },
                new() { Name = "Piens", Quantity = 300, Unit = "ml" },
                new() { Name = "Olas", Quantity = 2, Unit = "gab." }
            }
        },
        new Recipe
        {
            Name = "Omlete", Description = "Sakuļ olas ar pienu un cep uz pannas.",
            PreparationTimeMinutes = 10, Category = br,
            Ingredients = new()
            {
                new() { Name = "Olas", Quantity = 3, Unit = "gab." },
                new() { Name = "Piens", Quantity = 50, Unit = "ml" },
                new() { Name = "Sāls", Quantity = 0.5m, Unit = "g" }
            }
        },
        new Recipe
        {
            Name = "Tomātu salāti", Description = "Sagriež dārzeņus un sajauc ar eļļu.",
            PreparationTimeMinutes = 15, Category = sal,
            Ingredients = new()
            {
                new() { Name = "Tomāti", Quantity = 300, Unit = "g" },
                new() { Name = "Gurķi", Quantity = 200, Unit = "g" },
                new() { Name = "Olīveļļa", Quantity = 15, Unit = "ml" }
            }
        });
    db.SaveChanges();
}

static void DemonstrateChanges(RecipeDbContext db)
{
    using var tr = db.Database.BeginTransaction();
    var rec = new Recipe
    {
        Name = "Testa recepte", PreparationTimeMinutes = 5,
        CategoryId = db.Categories.OrderBy(c => c.Id).Select(c => (int?)c.Id).FirstOrDefault(),
        Ingredients = new() { new() { Name = "Ūdens", Quantity = 200, Unit = "ml" } }
    };
    db.Recipes.Add(rec);
    db.SaveChanges();
    var id = rec.Id;
    var s = db.Recipes.AsNoTracking().Include(r => r.Ingredients).Single(r => r.Id == id);
    if (s.Ingredients.Count != 1 || s.Ingredients[0].Quantity != 200)
        throw new InvalidOperationException("Neizdevās pievienot");
    System.Console.WriteLine($"Pievienota recepte {id}");

    rec.Name = "Labota testa recepte";
    rec.PreparationTimeMinutes = 7;
    rec.Ingredients[0].Quantity = 250;
    db.SaveChanges();
    s = db.Recipes.AsNoTracking().Include(r => r.Ingredients).Single(r => r.Id == id);
    if (s.Name != rec.Name || s.PreparationTimeMinutes != 7 || s.Ingredients[0].Quantity != 250)
        throw new InvalidOperationException("Neizdevās labot");
    System.Console.WriteLine($"Labots: {s.Name}, {s.PreparationTimeMinutes} min, 250 ml");

    db.ChangeTracker.Clear();
    var del = db.Recipes.Single(r => r.Id == id);
    db.Recipes.Remove(del);
    db.SaveChanges();
    if (db.Recipes.Any(r => r.Id == id) || db.Ingredients.Any(i => i.RecipeId == id))
        throw new InvalidOperationException("Neizdevās dzēst");
    tr.Commit();
    System.Console.WriteLine("Testa recepte izdzēsta");
}
