using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(
    opcoes =>
    {
        opcoes.Cookie.Name =
            ".PlataformaMusical.Sessao";

        opcoes.Cookie.HttpOnly = true;
        opcoes.Cookie.IsEssential = true;

        opcoes.IdleTimeout =
            TimeSpan.FromMinutes(30);
    });

builder.Services.AddHttpClient<
    IClienteApi,
    ClienteApi>(
        (provedorServicos, clienteHttp) =>
        {
            IConfiguration configuracao =
                provedorServicos
                    .GetRequiredService<IConfiguration>();

            string? urlBase =
                configuracao[
                    "ApiPlataformaMusical:UrlBase"];

            if (string.IsNullOrWhiteSpace(urlBase))
            {
                throw new InvalidOperationException(
                    "A URL base da API não foi configurada.");
            }

            string urlNormalizada =
                urlBase.EndsWith('/')
                    ? urlBase
                    : $"{urlBase}/";

            clienteHttp.BaseAddress =
                new Uri(
                    urlNormalizada,
                    UriKind.Absolute);

            clienteHttp.Timeout =
                TimeSpan.FromSeconds(30);
        });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern:
        "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();