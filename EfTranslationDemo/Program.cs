using System.Text.RegularExpressions;
using EfTranslationDemo.Data;
using EfTranslationDemo.Models;
using Microsoft.EntityFrameworkCore;

using var context = new ApplicationDbContext();

context.Database.EnsureCreated();

SeedData(context);

#region Full translable


Console.WriteLine("Full translable");
var query1 = context.Perfumes
    .Where(p => p.Price > 100)
    .Select(p => new { p.Name, p.Price });

Console.WriteLine(query1.ToQueryString());

var result = query1.ToList();

#endregion


#region String Function (Translatable)


Console.WriteLine("String Function (Translatable)");
var query2 = context.Perfumes
    .Where(p => p.Name.StartsWith("B"));

Console.WriteLine(query2.ToQueryString());

#endregion

#region Client Side Execution

var perfumes = context.Perfumes
    .ToList()
    .Where(p => p.Price > 100);

Console.WriteLine(perfumes.Count());

#endregion

#region In-Memory List Filter

var brands = new List<string> { "Dior", "Creed" };

var query = context.Perfumes
    .Where(p => brands.Contains(p.Brand));

Console.WriteLine(query.ToQueryString());

#endregion

 
#region DateTime Logic

var query = context.Perfumes
    .Where(p => p.ReleaseDate.Year > 2016);

Console.WriteLine(query.ToQueryString());

#endregion




#region Custom Method 

static bool IsLuxury(Perfume perfume)
{
    return perfume.Price > 200;
}

var query = context.Perfumes
    .Where(p => IsLuxury(p));

Console.WriteLine(query.ToQueryString());

#endregion

#region Regex 


var query = context.Perfumes
    .Where(p => Regex.IsMatch(p.Name, "^A"));

Console.WriteLine(query.ToQueryString());
var result = query.ToList();
Console.WriteLine(result.Count());

#endregion

#region Non-Translatable Projection

string GetCategory(decimal price)
{
    return price > 150 ? "Luxury" : "Regular";
}

var query = context.Perfumes
    .Select(p => new
    {
        p.Name,
        Category = GetCategory(p.Price)
    });

Console.WriteLine(query.ToQueryString());


var query = context.Perfumes
    .Select(p => new
    {
        p.Name,
        Category = p.Price > 150 ? "Luxury" : "Regular"
    });

Console.WriteLine(query.ToQueryString());
 
#endregion

#region Reflection


var query = context.Perfumes
    .Where(p => p.GetType().GetProperty("Price") != null);

Console.WriteLine(query.ToQueryString());

#endregion


#region File System Access

var query = context.Perfumes
    .Where(p => File.Exists($"brands/{p.Brand}.txt"));

Console.WriteLine(query.ToQueryString());

#endregion


#region Random number generation

var query = context.Perfumes
    .Where(p => Random.Shared.Next(0, 10) > 5);

Console.WriteLine(query.ToQueryString());

#endregion


#region Random number generation

var query = context.Perfumes
    .Where(p => 
        string.Compare(p.Name, "Sauvage", 
            StringComparison.OrdinalIgnoreCase) == 0
        );
var result  = await query.ToListAsync();
Console.WriteLine(query.ToQueryString());

#endregion


#region Loop inside LINQ logic

bool HasExpensivePerfume(List<Perfume> input)
{
    foreach (var item in input)
    {
        if (item.Price > 200)
            return true;
    }

    return false;
}

var query = context.Perfumes
    .Where(p => HasExpensivePerfume(new List<Perfume> { p }));

#endregion
    
 
static void SeedData(ApplicationDbContext context)
{
    if (context.Perfumes.Any())
        return;

    context.Perfumes.AddRange(
        new Perfume { Name="Sauvage", Brand="Dior", Price=120, Rating=9, ReleaseDate=new DateTime(2018,1,1,0,0,0, DateTimeKind.Utc)},
        new Perfume { Name="Bleu De Chanel", Brand="Chanel", Price=150, Rating=10, ReleaseDate=new DateTime(2017,1,1,0,0,0, DateTimeKind.Utc)},
        new Perfume { Name="Aventus", Brand="Creed", Price=300, Rating=10, ReleaseDate=new DateTime(2015,1,1,0,0,0, DateTimeKind.Utc)},
        new Perfume { Name="F Black", Brand="Ferragamo", Price=60, Rating=7, ReleaseDate=new DateTime(2019,1,1,0,0,0, DateTimeKind.Utc)}
    );

    context.SaveChanges();
}