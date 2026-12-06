using ToolShop.Models;

namespace ToolShop.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext db)
    {
        string[] categories =
        {
                "Машини и инструменти",
                "Строителна механизация",
                "Измервателни инструменти",
                "Заваръчна техника",
                 "Компресори и пневматика",
                "Генератори за ток",
                "Горска и градинска техника",
                "Строителна химия",
                "Крепежни елементи",
                "Ръчни инструменти",
                "Резервни части",
                 "Консумативи и аксесоари",
            };

        foreach (var name in categories)
        {
            if (!db.Categories.Any(c => c.Name == name))
            {
                db.Categories.Add(new Category
                {
                    Name = name,
                    Description = name,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    Discount = 0
                });
            }
        }
        var brands = new Dictionary<string, string>
            {
// Машини и инструменти
    { "Makita", "Япония" },
    { "Bosch", "Германия" },
    { "DeWalt", "САЩ" },
    { "Milwaukee", "САЩ" },
    { "Metabo", "Германия" },
    { "HiKOKI", "Япония" },
    { "Festool", "Германия" },
    { "Raider", "България" },
    { "Einhell", "Германия" },
    { "Black&Decker", "САЩ" },

    // Строителна механизация
    { "Belle", "Великобритания" },
    { "IMER", "Италия" },
    { "ENAR", "Испания" },
    { "Wacker Neuson", "Германия" },
    { "Husqvarna Construction", "Швеция" },

    // Измервателни инструменти
    { "Leica", "Швейцария" },
    { "Laserliner", "Германия" },
    { "Sola", "Австрия" },
    { "Kapro", "Израел" },
    { "Stanley", "САЩ" },

    // Заваръчна техника
    { "Deca", "Италия" },
    { "ESAB", "Швеция" },
    { "Daewoo", "Южна Корея" },
    { "Tecnomec", "Италия" },

    // Компресори и пневматика
    { "Atlas Copco", "Швеция" },
    { "FIAC", "Италия" },
    { "NUAIR", "Италия" },
    { "Rodcraft", "Германия" },
    { "CEJN", "Швеция" },

    // Генератори за ток
    { "Honda", "Япония" },
    { "Pramac", "Италия" },
    { "Genmac", "Италия" },
    { "Senci", "Китай" },
    { "Loncin", "Китай" },

    // Горска и градинска техника
    { "Stihl", "Германия" },
    { "Husqvarna", "Швеция" },
    { "Gardena", "Германия" },
    { "Fiskars", "Финландия" },
    { "Stiga", "Швеция" },
    { "Karcher", "Германия" },

    // Строителна химия
    { "Soudal", "Белгия" },
    { "TKK", "Словения" },
    { "Bison", "Нидерландия" },
    { "Loctite", "САЩ" },
    { "WD-40", "САЩ" },

    // Крепежни елементи
    { "Fischer", "Германия" },
    { "EJOT", "Германия" },
    { "TOX", "Германия" },
    { "INDEX", "Испания" },
    { "BRALO", "Испания" },

    // Ръчни инструменти
    { "Knipex", "Германия" },
    { "Wera", "Германия" },
    { "Unior", "Словения" },
    { "Bahco", "Швеция" },
    { "Force", "Тайван" },
    { "Topmaster", "България" },

    // Консумативи и аксесоари
    { "Abraboro", "Унгария" },
    { "CMT", "Италия" },
    { "Heller", "Германия" },
    { "Norton", "САЩ" },
    { "Tyrolit", "Австрия" },
    { "Wolfcraft", "Германия" },
    { "3M", "САЩ" },
    { "Rhodius", "Германия" }
            };
        foreach (var brand in brands)
        {
            if (!db.Brands.Any(b => b.Name == brand.Key))
            {
                db.Brands.Add(new Brand
                {
                    Name = brand.Key,
                    Country = brand.Value,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    Rating = 0
                });
            }
        }
        db.SaveChanges();

    }
}
