using GestaoAtivos.API.Middlewares;
using GestaoAtivos.Aplicacao.Extensoes;
using GestaoAtivos.Infraestrutura.Extensoes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AdicionarAplicacao();
builder.Services.AdicionarInfraestrutura(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(opcoes =>
    {
        opcoes.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcoes =>
{
    opcoes.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Gestão de Ativos de Bolsa",
        Version = "v1",
        Description = "API para gerenciamento de ativos de bolsa, operações e dividendos."
    });
});

builder.Services.AddCors(opcoes =>
{
    opcoes.AddPolicy("PermitirTodos", politica =>
        politica.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<TratadorExcecaoMiddleware>();
app.UseCors("PermitirTodos");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
