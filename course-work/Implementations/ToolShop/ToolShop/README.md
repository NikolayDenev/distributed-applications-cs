Tool Shop-Онлайн магазин за инструменти 

Име: Николай Николаев Денев 
Факултетен номер: 2101261050

Описание
ToolShop e уеб приложение за управление на каталог от инструменти,машини и други. Приложението има AI консултант, който препоръчва машини.

Използвани технологии

C#
.NET 9 
ASP.NET Core MVC
Entity Framework Core
Microsoft SQL Server LocalDB -база данни
LINQ
ASP.NET Core Identity
Bootstrap
Cloudflare Workers AI


Основни таблици
Tools
Categories
Brands


Инструкции за инсталиране и стартиране на проекта 
Необходим софтуер За успешно стартиране на приложението е необходимо да бъдат инсталирани:
Microsoft Visual Studio 2022 с компонента ASP.NET and web development.
.NET 9 SDK. 
Microsoft SQL Server Express LocalDB. 
Git (при клониране на хранилището). 
Интернет връзка за използване на AI консултанта. 


1. Изтегляне на проекта Проектът може да бъде изтеглен от GitHub чрез бутона Code → Download ZIP или чрез клониране на хранилището. 
След изтегляне отворете проекта ToolShop във Visual Studio 2022.



2. Възстановяване на NuGet пакетите Във Visual Studio изберете: Tools → NuGet Package Manager → Package Manager Console Изпълнете командата: dotnet restore 4. 
Конфигуриране на базата данни Приложението използва Microsoft SQL Server LocalDB. Н
астройките за връзка с базата данни се намират във файла appsettings.json, в секцията ConnectionStrings.
За създаване на базата данни и необходимите таблици изпълнете следната команда в Package Manager Console: 
Update-Database Командата прилага съществуващите Entity Framework Core миграции. 


3. Автоматично попълване на каталога Във файла Program.cs активирайте следните извиквания:
using (var scope = app.Services.CreateScope()) 
{ 
var db = scope.ServiceProvider 
.GetRequiredService<ApplicationDbContext>();
SeedData.Initialize(db);
SeedTools.Initialize(db);
} 
При първото стартиране автоматично ще бъдат добавени категории, марки и инструменти с описания, технически характеристики, цени и количества. 
След успешно попълване на базата данни двете извиквания могат да бъдат коментирани, за да не се възстановяват изтрити продукти при следващо стартиране. 


4. Конфигуриране на AI консултанта AI консултантът използва Cloudflare Workers AI. За неговото активиране натиснете десен бутон върху проекта ToolShop в Solution Explorer и изберете Manage User Secrets.
Добавете следната конфигурация: { "Cloudflare": { "AccountId": "YOUR_ACCOUNT_ID", "ApiToken": "YOUR_API_TOKEN" } } Заменете примерните стойности с валидни данни от Cloudflare акаунт с необходимите разрешения за Workers AI. 




5. Стартиране на приложението Компилирайте проекта чрез клавишната комбинация Ctrl + Shift + B. 
Стартирайте приложението чрез:


F5 – стартиране в режим за отстраняване на грешки. 
Ctrl + F5 – стартиране без отстраняване на грешки. 
 
 Приложението ще се отвори автоматично в уеб браузър на локален HTTPS адрес.

Получаване на администраторски права
1. Регистрирайте потребител с имейл: test@test.com
2. Въведете парола по ваш избор
3. Спрете и стартирайте проложението
4. Влезте в регистрирания профил
Роли 
test@test.com