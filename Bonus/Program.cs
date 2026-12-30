var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

List<string> glasuvaliHora = new List<string>();

Dictionary<string, string> glasove = new Dictionary<string, string>();

app.MapPost("/vote", (GlasRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Egn) || string.IsNullOrWhiteSpace(req.Kandidat))
    {
        return Results.BadRequest("Моля, въведете ЕГН и изберете кандидат!");
    }

    if (glasuvaliHora.Contains(req.Egn))
    {
        return Results.BadRequest("Вече сте гласували! Не може втори път.");
    }

    string kod = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

    glasuvaliHora.Add(req.Egn);
    glasove.Add(kod, req.Kandidat);

    return Results.Ok(new { message = "Успешно гласувахте!", trackingCode = kod });
});

app.MapGet("/check", (string kod) =>
{
    if (string.IsNullOrWhiteSpace(kod))
    {
        return Results.BadRequest("Въведете код!");
    }

    kod = kod.ToUpper().Trim();

    if (glasove.ContainsKey(kod))
    {
        return Results.Ok($"Гласът е намерен! Гласували сте за: {glasove[kod]}");
    }

    return Results.NotFound("Няма намерен глас с такъв код.");
});

app.MapGet("/results", () =>
{
    int k1 = glasove.Values.Count(v => v == "Иван Иванов");
    int k2 = glasove.Values.Count(v => v == "Мария Петрова");
    int k3 = glasove.Values.Count(v => v == "Георги Георгиев");

    return Results.Ok(new
    {
        ivan = k1,
        maria = k2,
        georgi = k3,
        total = glasove.Count
    });
});

app.Run();

class GlasRequest
{
    public string Egn { get; set; } = "";
    public string Kandidat { get; set; } = "";
}
