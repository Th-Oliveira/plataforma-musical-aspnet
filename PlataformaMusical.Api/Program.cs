using PlataformaMusical.Infraestrutura.Configuracoes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

string stringDeConexao =
    builder.Configuration.GetConnectionString(
        "ConexaoPrincipal")
    ?? throw new InvalidOperationException(
        "A conexão principal não foi encontrada.");

builder.Services.AdicionarInfraestrutura(
    stringDeConexao);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
