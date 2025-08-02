using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MinimalsApi.Rotas
{
    public static class CarrosRotas
    {
        public static void MapGetCar(this WebApplication app)
        {
            app.MapGet("/carro", () =>
                new { Nome = "Gol quadrado" })
                .RequireAuthorization();
        }
        public static void MapPutCar(this WebApplication app)
        {
            app.MapPut("/carro", (string nome) =>
            {
                return Results.Ok(new { Nome = nome });
            })
            .RequireAuthorization();
        }

        public static void MapPostCar(this WebApplication app)
        {
            app.MapPost("/carro", (string nome) =>
            {
                return Results.Created($"/carro/{nome}", new { Nome = nome });
            })
            .RequireAuthorization();
        }

        public static void MapDeleteCar(this WebApplication app)
        {
            app.MapDelete("/carro/{nome}", (string nome) =>
            {
                return Results.Ok(new { Mensagem = $"Carro {nome} deletado com sucesso!" });
            })
            .RequireAuthorization();
        }
    }
}
