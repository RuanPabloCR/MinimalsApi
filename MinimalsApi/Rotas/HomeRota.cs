using MinimalsApi.Dominio.DTOs;

namespace MinimalsApi.Rotas
{
    public static class HomeRota
    {
        public static void MapHome(this WebApplication app)
        {
            app.MapGet("/", () => "oi")
                .AllowAnonymous()
                .WithTags("Home")
                .WithName("Home")
                .WithSummary("Página inicial da API");
        }
    }
}
