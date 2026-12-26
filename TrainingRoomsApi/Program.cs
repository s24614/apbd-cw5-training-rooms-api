using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Rejestracja kontrolerów: routing, model binding (route, query string, body JSON)
// oraz walidacja Data Annotations. Atrybut [ApiController] na kontrolerach sprawia,
// że przy niepoprawnych danych ModelState automatycznie zwraca 400 Bad Request.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Status rezerwacji (planned/confirmed/cancelled) serializujemy jako tekst,
        // np. "confirmed", zamiast liczby.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Opcjonalny dokument OpenAPI — wygodny do przeglądania zdefiniowanych endpointów.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Mapowanie kontrolerów: api/rooms oraz api/reservations.
app.MapControllers();

app.Run();
