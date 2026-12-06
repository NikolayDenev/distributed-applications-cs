using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToolShop.Data;

namespace ToolShop.Controllers;

[Authorize]
public class ChatController : Controller
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _factory;
    private readonly ApplicationDbContext _context;

    public ChatController(
    IConfiguration config,
    IHttpClientFactory factory,
    ApplicationDbContext context)
    {
        _config = config;
        _factory = factory;
        _context = context;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ask(string question, string? history)
    {
        if (string.IsNullOrWhiteSpace(question)
            || question.Length > 1000)
            return BadRequest();

        var account = _config["Cloudflare:AccountId"];
        var token = _config["Cloudflare:ApiToken"];

        var tools = await _context.Tools
            .Select(t => new
            {
                t.Id,
                t.Name,
                t.Description,
                t.Specifications,
                t.ImageUrl,
                t.Price,
                t.Quantity,
                t.IsAvailable,
                Category = t.Category.Name,
                Brand = t.Brand.Name
            })
            .ToListAsync();

        var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var url = $"https://api.cloudflare.com/client/v4/accounts/{account}/ai/run/@cf/meta/llama-3.3-70b-instruct-fp8-fast";

        var body = new
        {
            messages = new[]
            {
                    new
                    {
                        role = "system",
                        content = """
                         Ти си технически консултант в ToolShop.
                         Отговаряй кратко и на български.
                         Използвай предоставения каталог.

                         Препоръчвай инструменти според задачата,
                         бюджета и техническите характеристики.

                         Сравнявай различни марки и модели.
                         Препоръчвай подходящи крепежни елементи,
                         консумативи и аксесоари.

                         Не измисляй характеристики, цени и наличности.
                         Проверявай количеството и IsAvailable.
                         Давай съвети за безопасност.
                         При липса на информация задавай въпроси.

                         При препоръка на продукт добавяй неговото
                         действително ID във формат [PRODUCT:1].
                         Не измисляй идентификатори.
                         """ + JsonSerializer.Serialize(tools)
                    },
                    new
                    {
                        role = "user",
                        content =
                        "Предишен разговор: " + history +
                         "\nТекущ въпрос: " + question
                    }
                },
            max_tokens = 1000,
            temperature = 0.2
        };

        var response = await client.PostAsJsonAsync(url, body);

        if (!response.IsSuccessStatusCode)
            return StatusCode(502, "Cloudflare AI error");

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStreamAsync());

        var answer = json.RootElement
            .GetProperty("result")
            .GetProperty("response")
            .GetString();

        var ids = System.Text.RegularExpressions.Regex
            .Matches(answer ?? "", @"\[PRODUCT:(\d+)\]")
            .Select(m => int.Parse(m.Groups[1].Value))
            .ToList();

        var products = tools
            .Where(t => ids.Contains(t.Id))
            .ToList();
        answer = System.Text.RegularExpressions.Regex
            .Replace(answer ?? "", @"\[PRODUCT:\d+\]", "");

        return Json(new { answer, products });


    }
}


