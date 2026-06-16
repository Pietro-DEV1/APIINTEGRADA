using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Configura o serviço de CORS antes de dar o Build()
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 2. ATENÇÃO: Ativa o CORS logo no início do pipeline do app
app.UseCors("PermitirTudo");

// Variável para manter o último estado recebido na memória
var ultimoEstado = new LedData("Schneider_M221", DateTime.UtcNow.ToString("o"), "DESLIGADO", "DESLIGADO");

// Rota POST: Node-RED envia os dados para cá
app.MapPost("/api/leds", (LedData dadosRecebidos) =>
{
    ultimoEstado = dadosRecebidos;

    Console.WriteLine("\n==========================================");
    Console.WriteLine("📥 DADOS RECEBIDOS DO NODE-RED / CLP (C#):");
    Console.WriteLine($"Status LED 0: {dadosRecebidos.Led_0}");
    Console.WriteLine($"Status LED 1: {dadosRecebidos.Led_1}");
    Console.WriteLine("==========================================");

    return Results.Created("/api/leds", new { mensagem = "Dados salvos com sucesso!", recebido = true });
});

// Rota GET Corrigida: Devolve o estado para o Front-End
app.MapGet("/api/leds/status", () => 
{
    return Results.Ok(ultimoEstado);
});

// Força o servidor a escutar na porta 3000
app.Run("http://localhost:3000");

// Modelo estruturado
public record LedData(
    [property: JsonPropertyName("dispositivo")] string Dispositivo, 
    [property: JsonPropertyName("timestamp")] string Timestamp, 
    [property: JsonPropertyName("led_0")] string Led_0, 
    [property: JsonPropertyName("led_1")] string Led_1
);