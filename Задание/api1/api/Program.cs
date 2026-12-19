using api.Model;

var builder = WebApplication.CreateBuilder(args);

// Сервисы (всё это ДО Build)
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// CORS для Vue (dev-сервер)
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins("http://localhost:5173")
     .AllowAnyHeader()
     .AllowAnyMethod()));

builder.Services.AddDbContext<EquipmentDispatchContext>();

var app = builder.Build();

// Scalar: открывается на /scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapGet("/scalar", () => Results.Content("""
        <!doctype html>
        <html>
        <head><meta charset="utf-8" /><title>API</title></head>
        <body>
          <script id="api-reference" data-url="/openapi/v1.json"></script>
          <script src="https://cdn.jsdelivr.net/npm/@scalar/api-reference"></script>
        </body>
        </html>
        """, "text/html"));
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.MapControllers();

app.Run();