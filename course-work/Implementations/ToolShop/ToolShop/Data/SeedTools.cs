using ToolShop.Models;

namespace ToolShop.Data;

public static class SeedTools
{
    public static void Initialize(ApplicationDbContext db)
    {
        void Add(string name, string brand, string category, string description, string specifications, double price, int quantity, string image = "")
        {
            if (string.IsNullOrWhiteSpace(image))
            {
                image = "/images/products/" +
        name.ToLower().Replace(" ", "-") + ".jpg";
            }
            var existing = db.Tools
 .FirstOrDefault(t => t.Name == name);

            if (existing != null)
            {
                if (!string.IsNullOrWhiteSpace(image))
                {
                    existing.ImageUrl = image;
                }

                return;
            }
            var b = db.Brands.FirstOrDefault(b => b.Name.Trim() == brand.Trim());
            var c = db.Categories.FirstOrDefault(c => c.Name.Trim() == category.Trim());
            if (b == null)
            {
                Console.WriteLine($"Липсва марка: {brand}");
                return;
            }

            if (c == null)
            {
                Console.WriteLine($"Липсва категория: {category}");
                return;
            }

            if (b == null || c == null)
            {
                Console.WriteLine($"Липсва марка или категория за: {name}");
                return;
            }

            db.Tools.Add(new Tool
            {
                Name = name,
                Description = description,
                Specifications = specifications,
                Price = price,
                Quantity = quantity,
                ImageUrl = image,
                IsAvailable = quantity > 0,
                CreatedOn = DateTime.Now,
                BrandId = b.Id,
                CategoryId = c.Id
            });
        }
        string machines = "Машини и инструменти";
        string fasteners = "Крепежни елементи";
        string handTools = "Ръчни инструменти";
        // Машини и инструменти

        Add("MAKITA DDF490Z", "Makita", machines,
            "Акумулаторен винтоверт",
            "18 V, 65 Nm",
            75, 15, "/images/products/makita-ddf490z.jpg");

        Add("MAKITA DHP490Z", "Makita", machines,
            "Акумулаторен ударен винтоверт",
            "18 V, ударно пробиване",
            79, 10, "/images/products/makita-dhp490z.jpg");

        Add("BOSCH GDS 18V-450 PC", "Bosch", machines,
            "Акумулаторен ударен гайковерт",
            "18 V",
            259, 8, "/images/products/bosch-gds18v450pc.jpg");

        Add("DEWALT DCF921NT", "DeWalt", machines,
            "Акумулаторен ударен гайковерт",
            "18 V",
            149, 12, "/images/products/dewalt-dcf921nt.jpg");

        Add("BOSCH GSA 18V-32", "Bosch", machines,
            "Акумулаторен саблен трион",
            "18 V",
            294.98, 5, "/images/products/bosch-gsa18v32.jpg");

        Add("DEWALT DCG426N", "DeWalt", machines,
            "Акумулаторен прав шлайф",
            "18 V",
            178.44, 7, "/images/products/dewalt-dcg426n.jpg");

        Add("METABO BS 18 L", "Metabo", machines,
            "Акумулаторен винтоверт",
            "18 V",
            179, 10, "/images/products/metabo-bs18l.jpg");
        Add("MAKITA DDF453Z", "Makita", machines,
    "Акумулаторен винтоверт",
    "Акумулаторно захранване",
    49, 20, "/images/products/makita-ddf453z.jpg");

        Add("MAKITA DHP485ZJ", "Makita", machines,
            "Акумулаторен ударен винтоверт",
            "Ударно пробиване",
            114, 12, "/images/products/makita-dhp485zj.jpg");

        Add("MAKITA DDF484Z", "Makita", machines,
            "Акумулаторен винтоверт",
            "Акумулаторно захранване",
            117.81, 10, "/images/products/makita-ddf484z.jpg");

        Add("MAKITA DHP482Z", "Makita", machines,
            "Акумулаторен ударен винтоверт",
            "Ударно пробиване",
            86, 15, "/images/products/makita-dhp482z.jpg");

        Add("MAKITA GA4530R", "Makita", machines,
            "Електрически ъглошлайф",
            "Мрежово захранване",
            56, 20, "/images/products/makita-ga4530r.jpg");

        Add("MAKITA GA5030R", "Makita", machines,
            "Електрически ъглошлайф",
            "Мрежово захранване",
            59, 20, "/images/products/makita-ga5030r.jpg");

        Add("BOSCH GWS 750-125", "Bosch", machines,
            "Електрически ъглошлайф",
            "750 W, диск 125 мм",
            69, 15, "/images/products/bosch-gws750125.jpg");

        Add("BOSCH GWS 9-125 S", "Bosch", machines,
            "Електрически ъглошлайф",
            "900 W, диск 125 мм",
            85, 10, "/images/products/bosch-gws9125s.jpg");

        Add("BOSCH GWS 19-125 CIE", "Bosch", machines,
            "Професионален ъглошлайф",
            "1900 W, диск 125 мм",
            229, 8, "/images/products/bosch-gws19125.jpg");

        Add("BOSCH GCB 18V-63", "Bosch", machines,
            "Акумулаторен лентов трион",
            "18 V",
            207.07, 6, "/images/products/bosch-gcb18v63.jpg");

        Add("MILWAUKEE M18 FIW2F12-0", "Milwaukee", machines,
            "Акумулаторен ударен гайковерт",
            "18 V",
            226.71, 10, "/images/products/milwaukee-fiw2f12.jpg");

        Add("MILWAUKEE M18 FSAGF125XB-0X", "Milwaukee", machines,
            "Акумулаторен ъглошлайф",
            "18 V, диск 125 мм",
            346.50, 5, "/images/products/milwaukee-fsagf125.jpg");

        Add("MILWAUKEE M18 BLCS66-0X", "Milwaukee", machines,
            "Акумулаторен циркулярен трион",
            "18 V",
            306.90, 8, "/images/products/milwaukee-blcs66.jpg");

        Add("MILWAUKEE AG1000-125 EKX", "Milwaukee", machines,
            "Електрически ъглошлайф",
            "1000 W, диск 125 мм",
            80, 15, "/images/products/milwaukee-ag1000.jpg");

        Add("MILWAUKEE AG 800-125 E", "Milwaukee", machines,
            "Електрически ъглошлайф",
            "800 W, диск 125 мм",
            70.99, 12, "/images/products/milwaukee-ag800.jpg");

        // Крепежни елементи

        var dowels = new (string Size, double Price)[]
{
    ("6x30", 0.05),
    ("6x50", 0.12),
    ("8x65", 0.16),
    ("10x50", 0.15),
    ("10x80", 0.32),
    ("12x60", 0.23),
    ("14x70", 0.44)
};

        foreach (var d in dowels)
        {
            Add("FISCHER DUOPOWER " + d.Size,
                "Fischer", fasteners,
                "Универсален дюбел",
                "Размер " + d.Size + " мм",
                d.Price, 300,
                "/images/products/fischer-duopower-" + d.Size + ".jpg");
        }
        // Ръчни инструменти - демонстрационни записи
        Add("KNIPEX 86 03 180", "Knipex", handTools,
            "Клещи ключ",
            "180 мм, захват 35 мм, CrV",
            43.97, 15, "/images/products/knipex-8603180.jpg");

        Add("KNIPEX 86 01 180", "Knipex", handTools,
            "Клещи ключ",
            "180 мм, захват 40 мм, CrV",
            50.35, 15, "/images/products/knipex-8601180.jpg");

        Add("MILWAUKEE Клещи 180 мм VDE",
            "Milwaukee", handTools,
            "Комбинирани изолирани клещи",
            "180 мм, 1000 V",
            24.59, 20, "/images/products/milwaukee-pliers180.jpg");

        Add("MILWAUKEE Клещи 165 мм",
            "Milwaukee", handTools,
            "Комбинирани клещи",
            "165 мм",
            19.93, 20, "/images/products/milwaukee-pliers165.jpg");

        Add("KNIPEX Комбинирани клещи 225 мм",
            "Knipex", handTools,
            "Комбинирани клещи",
            "225 мм",
            29.02, 15, "/images/products/knipex-pliers225.jpg");

        Add("KNIPEX Комбинирани клещи 240 мм",
            "Knipex", handTools,
            "Комбинирани клещи",
            "240 мм",
            40.78, 15, "/images/products/knipex-pliers240.jpg");

        // Строителна механизация

        Add("IMER Syntesi 140", "IMER",
            "Строителна механизация",
            "Бетонобъркачка",
            "Обем 140 л",
            549, 5);

        Add("BELLE Minimix 150", "Belle",
            "Строителна механизация",
            "Бетонобъркачка",
            "Електрическо захранване",
            649, 4);

        // Измервателни инструменти

        Add("BOSCH GLM 40", "Bosch",
            "Измервателни инструменти",
            "Лазерна ролетка",
            "Обхват 40 м",
            89, 15);

        Add("DEWALT DCE089D1G", "DeWalt",
            "Измервателни инструменти",
            "Линеен лазерен нивелир",
            "Зелен лазер",
            498.98, 5);

        Add("STANLEY Ролетка 5 м", "Stanley",
            "Измервателни инструменти",
            "Измервателна ролетка",
            "Дължина 5 м",
            12.90, 30);

        // Заваръчна техника

        Add("DECA SIL 313", "Deca",
            "Заваръчна техника",
            "Инверторен електрожен",
            "MMA заваряване",
            149, 5);

        Add("ESAB Rogue ES 180i", "ESAB",
            "Заваръчна техника",
            "Инверторен електрожен",
            "MMA заваряване",
            399, 4);

        // Компресори и пневматика

        Add("FIAC AB 100", "FIAC",
            "Компресори и пневматика",
            "Въздушен компресор",
            "Бутален компресор",
            499, 5);

        Add("METABO Basic 250-24 W", "Metabo",
            "Компресори и пневматика",
            "Въздушен компресор",
            "Резервоар 24 л",
            199, 8);

        // Генератори за ток

        Add("HONDA EU22i", "Honda",
            "Генератори за ток",
            "Бензинов инверторен генератор",
            "2.2 kW, 230 V, монофазен",
            1420, 3);

        // Горска и градинска техника

        Add("STIHL MS 261", "Stihl",
            "Горска и градинска техника",
            "Бензинов верижен трион",
            "50.2 см3, 3 kW, шина 40 см",
            849, 5);

        Add("STIHL MS 362", "Stihl",
            "Горска и градинска техника",
            "Бензинов верижен трион",
            "59 см3, 3.5 kW, шина 40 см",
            969, 4);

        Add("STIHL MS 391", "Stihl",
            "Горска и градинска техника",
            "Бензинов верижен трион",
            "64.1 см3, 3.4 kW, шина 45 см",
            749, 6);

        Add("STIHL FS 261", "Stihl",
            "Горска и градинска техника",
            "Моторна коса",
            "2 kW, 41.6 см3",
            724, 5);

        // Строителна химия

        Add("SOUDAL Fix ALL Turbo", "Soudal",
            "Строителна химия",
            "Монтажно лепило и уплътнител",
            "290 мл, бял цвят",
            7.15, 50);

        Add("SOUDAL Montage Fix", "Soudal",
            "Строителна химия",
            "Строително лепило",
            "280 мл, водна основа",
            2.76, 80);

        Add("SOUDAL Profil санитарен силикон", "Soudal",
            "Строителна химия",
            "Санитарен силикон",
            "270 мл, прозрачен",
            2.25, 100);

        Add("SOUDAL Windows and Doors Gunfoam", "Soudal",
            "Строителна химия",
            "Полиуретанова пяна",
            "750 мл",
            4.73, 60);

        // Резервни части

        Add("MAKITA CB411", "Makita",
            "Резервни части",
            "Графитни четки",
            "195010-1, 8.9 x 6 x 11.7 мм",
            2.91, 30);

        Add("MAKITA CB153", "Makita",
            "Резервни части",
            "Графитни четки",
            "194985-1, 13.4 x 6.5 x 17.8 мм",
            2.76, 30);

        Add("MAKITA CB501", "Makita",
            "Резервни части",
            "Четки за циркуляр",
            "JM23500117, за LS0815FL",
            3.31, 15);

        // Консумативи и аксесоари

        Add("BOSCH PointTeQ 19 части", "Bosch",
            "Консумативи и аксесоари",
            "Комплект свредла",
            "1-10 мм, 19 части",
            14.85, 25);

        Add("BOSCH SDS Plus-3 комплект", "Bosch",
            "Консумативи и аксесоари",
            "Комплект свредла за бетон",
            "5-10 мм, 8 части",
            21, 20);

        Add("MILWAUKEE SDS Plus M2", "Milwaukee",
            "Консумативи и аксесоари",
            "Комплект свредла",
            "5-10 мм, 7 части",
            22.46, 20);

        Add("DEWALT Комплект свредла 19 части", "DeWalt",
            "Консумативи и аксесоари",
            "Комплект свредла",
            "1-10 мм, 19 части",
            19.15, 30);

        Add("MAKITA Комплект свредла 5 части", "Makita",
            "Консумативи и аксесоари",
            "Комплект свредла",
            "5-10 мм, 5 части",
            10, 25);

        Add("MILWAUKEE M12 B3", "Milwaukee",
            "Консумативи и аксесоари",
            "Акумулаторна батерия",
            "12 V, 3 Ah",
            47.50, 15);
        Add("MAKITA HR2470", "Makita", machines,
    "Електрически перфоратор", "SDS Plus",
    148, 15);

        Add("MAKITA HR2630", "Makita", machines,
            "Електрически перфоратор", "SDS Plus",
            159, 10);

        Add("MAKITA HR2810", "Makita", machines,
            "Електрически перфоратор", "SDS Plus",
            292.85, 8);

        Add("BOSCH GBH 2-26 DFR", "Bosch", machines,
            "Електрически перфоратор", "SDS Plus",
            235, 12);

        Add("BOSCH GBH 2-28 F", "Bosch", machines,
            "Професионален перфоратор", "SDS Plus",
            334, 8);

        Add("BOSCH GBH 240 F", "Bosch", machines,
            "Електрически перфоратор", "SDS Plus",
            199, 10);

        Add("DEWALT D25333K", "DeWalt", machines,
            "Електрически перфоратор", "SDS Plus",
            289, 8);

        Add("HIKOKI DH24PH2", "HiKOKI", machines,
            "Електрически перфоратор", "SDS Plus",
            114.98, 15);

        Add("METABO KHE 2445 KOMBI", "Metabo", machines,
            "Комбиниран перфоратор", "SDS Plus",
            159, 10);

        Add("RAIDER RD-HD62", "Raider", machines,
            "Електрически перфоратор", "Мрежово захранване",
            48.47, 20);
        Add("FISCHER SXRL FUS 8x80", "Fischer", fasteners,
    "Дюбел с шестостенен винт", "8x80 мм",
    0.55, 300);

        Add("FISCHER SXRL FUS 8x100", "Fischer", fasteners,
            "Дюбел с шестостенен винт", "8x100 мм",
            0.63, 300);

        Add("FISCHER SXRL FUS 8x140", "Fischer", fasteners,
            "Дюбел с шестостенен винт", "8x140 мм",
            0.85, 250);

        Add("FISCHER SXRL FUS 10x100", "Fischer", fasteners,
            "Дюбел с шестостенен винт", "10x100 мм",
            0.78, 250);

        Add("FISCHER SXRL FUS 10x120", "Fischer", fasteners,
            "Дюбел с шестостенен винт", "10x120 мм",
            0.94, 200);

        Add("FISCHER DuoXpand FUS 8x80", "Fischer", fasteners,
            "Рамков дюбел с винт", "8x80 мм",
            0.63, 300);

        Add("FISCHER DuoXpand FUS 8x120", "Fischer", fasteners,
            "Рамков дюбел с винт", "8x120 мм",
            0.87, 300);

        Add("FISCHER SX Plus 8x40", "Fischer", fasteners,
            "Универсален дюбел", "8x40 мм",
            0.07, 500);

        Add("FISCHER SX Plus 6x30", "Fischer", fasteners,
            "Универсален дюбел", "6x30 мм",
            0.05, 500);

        Add("FISCHER UX R 10x60", "Fischer", fasteners,
            "Универсален дюбел", "10x60 мм",
            0.15, 500);

        Add("FISCHER GB 8x50", "Fischer", fasteners,
            "Дюбел за газобетон", "8x50 мм",
            0.66, 200);

        Add("FISCHER GB 10x55", "Fischer", fasteners,
            "Дюбел за газобетон", "10x55 мм",
            0.84, 200);

        Add("FISCHER GB 14x75", "Fischer", fasteners,
            "Дюбел за газобетон", "14x75 мм",
            1.20, 150);

        Add("FISCHER FSA-S M6", "Fischer", fasteners,
            "Втулков анкер с болт", "M6, 8x64 мм",
            0.54, 300);

        Add("FISCHER FSA-B M6", "Fischer", fasteners,
            "Втулков анкер с гайка", "M6, 8x115 мм",
            0.69, 300);

        Add("FISCHER DUOBLADE", "Fischer", fasteners,
            "Дюбел за гипсокартон", "15x29 мм",
            0.50, 400);
        Add("KNIPEX Cobra 180 мм", "Knipex", handTools,
    "Водопроводни клещи", "180 мм",
    22.98, 20);

        Add("KNIPEX Cobra 300 мм", "Knipex", handTools,
            "Водопроводни клещи",
            "300 мм, захват на тръби 70 мм, 30 позиции",
            39.90, 15);

        Add("KNIPEX TwinGrip 200 мм", "Knipex", handTools,
            "Водопроводни клещи", "200 мм",
            23, 20);

        Add("KNIPEX Ножица за кабели 165 мм",
            "Knipex", handTools,
            "Ножица за кабели", "165 мм, диаметър 12 мм",
            25, 20);

        Add("KNIPEX Клещи за заголване",
            "Knipex", handTools,
            "Клещи за заголване на кабели",
            "160 мм, 0.5-10 мм2",
            16.90, 15);

        Add("KNIPEX Арматурни клещи 250 мм",
            "Knipex", handTools,
            "Арматурни клещи", "250 мм",
            19, 20);

        Add("KNIPEX Отвертки VDE 6 части",
            "Knipex", handTools,
            "Комплект отвертки", "6 части",
            53.98, 10);

        Add("KNIPEX PlusMinus 6 части",
            "Knipex", handTools,
            "Комплект отвертки", "6 части",
            54, 10);

        Add("KNIPEX Ножица за арматура 460 мм",
            "Knipex", handTools,
            "Ножица за арматура", "460 мм",
            89.60, 8);

        Add("KNIPEX Клещи зегер 140 мм",
            "Knipex", handTools,
            "Клещи за зегерки", "140 мм, 12-25 мм",
            12.21, 20);
        db.SaveChanges();
        Console.WriteLine("Всички продукти: " + db.Tools.Count());

        Console.WriteLine("Крепежни елементи: " +
            db.Tools.Count(t => t.Category.Name.Trim() == fasteners));

        Console.WriteLine("Ръчни инструменти: " +
            db.Tools.Count(t => t.Category.Name.Trim() == handTools));
    }
}

