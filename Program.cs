
var builder = WebApplication.CreateBuilder(args);

// 1. Додавання сервісів до контейнера.

// Реєструємо сервіси для роботи API-контролерів.
builder.Services.AddControllers();

// Додаємо сервіси для генерації Swagger/OpenAPI документації.
// AddEndpointsApiExplorer потрібен для аналізу кінцевих точок (endpoints).
builder.Services.AddEndpointsApiExplorer();
// AddSwaggerGen генерує саму JSON-специфікацію Swagger.
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Налаштування конвеєра обробки HTTP-запитів.

// У режимі розробки вмикаємо Swagger UI.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Генерує swagger.json
    app.UseSwaggerUI(); // Створює інтерактивну HTML-сторінку для тестування API
}

// Перенаправляє всі HTTP-запити на HTTPS.
app.UseHttpsRedirection();

// Вмикаємо авторизацію (якщо вона буде потрібна в майбутньому).
app.UseAuthorization();

// Вмикаємо маршрутизацію на основі атрибутів у наших контролерах.
// Саме ця команда знаходить [ApiController], [Route], [HttpGet] тощо.
app.MapControllers();

// Запускаємо застосунок.
app.Run();