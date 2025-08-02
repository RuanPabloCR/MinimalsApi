using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinimalApi.Dominio.Interfaces;
using MinimalsApi.Dominio.DTO;
using MinimalsApi.Dominio.Entidades;
using MinimalsApi.Dominio.ModelViews;

namespace MinimalsApi.Rotas
{
    public static class VeiculosRotas
    {
        private static ErrosDeValidacao ValidaDTO(VeiculoDTO veiculoDTO)
        {
            var validacao = new ErrosDeValidacao
            {
                Mensagens = new List<string>()
            };

            if (string.IsNullOrEmpty(veiculoDTO.Nome))
                validacao.Mensagens.Add("O nome não pode ser vazio");

            if (string.IsNullOrEmpty(veiculoDTO.Marca))
                validacao.Mensagens.Add("A Marca não pode ficar em branco");

            if (veiculoDTO.Ano < 1950)
                validacao.Mensagens.Add("Veículo muito antigo, aceito somente anos superiores a 1950");

            return validacao;
        }

        public static void MapPostVeiculo(this WebApplication app)
        {
            app.MapPost("/veiculos", ([FromBody] VeiculoDTO veiculoDTO, IVeiculoService veiculoService) =>
            {
                var validacao = ValidaDTO(veiculoDTO);
                if (validacao.Mensagens.Count > 0)
                    return Results.BadRequest(validacao);

                var veiculo = new Veiculo
                {
                    Nome = veiculoDTO.Nome,
                    Marca = veiculoDTO.Marca,
                    Ano = veiculoDTO.Ano
                };
                veiculoService.Incluir(veiculo);

                return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm,Editor" })
            .WithTags("Veiculos")
            .WithName("PostVeiculo")
            .WithSummary("Cria um novo veículo")
            .Produces<Veiculo>(StatusCodes.Status201Created)
            .Produces<ErrosDeValidacao>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);
        }

        public static void MapGetVeiculos(this WebApplication app)
        {
            app.MapGet("/veiculos", ([FromQuery] int? pagina, IVeiculoService veiculoService) =>
            {
                var veiculos = veiculoService.Todos(pagina);
                return Results.Ok(veiculos);
            })
            .RequireAuthorization()
            .WithTags("Veiculos")
            .WithName("GetVeiculos")
            .WithSummary("Lista todos os veículos")
            .Produces<List<Veiculo>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
        }

        public static void MapGetVeiculo(this WebApplication app)
        {
            app.MapGet("/veiculos/{id}", ([FromRoute] int id, IVeiculoService veiculoService) =>
            {
                var veiculo = veiculoService.BuscaPorId(id);
                if (veiculo == null) return Results.NotFound();
                return Results.Ok(veiculo);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm,Editor" })
            .WithTags("Veiculos")
            .WithName("GetVeiculo")
            .WithSummary("Busca um veículo por ID")
            .Produces<Veiculo>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        }

        public static void MapPutVeiculo(this WebApplication app)
        {
            app.MapPut("/veiculos/{id}", ([FromRoute] int id, [FromBody] VeiculoDTO veiculoDTO, IVeiculoService veiculoService) =>
            {
                var veiculo = veiculoService.BuscaPorId(id);
                if (veiculo == null) return Results.NotFound();

                var validacao = ValidaDTO(veiculoDTO);
                if (validacao.Mensagens.Count > 0)
                    return Results.BadRequest(validacao);

                veiculo.Nome = veiculoDTO.Nome;
                veiculo.Marca = veiculoDTO.Marca;
                veiculo.Ano = veiculoDTO.Ano;

                veiculoService.Atualizar(veiculo);

                return Results.Ok(veiculo);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Veiculos")
            .WithName("PutVeiculo")
            .WithSummary("Atualiza um veículo")
            .Produces<Veiculo>(StatusCodes.Status200OK)
            .Produces<ErrosDeValidacao>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        }

        public static void MapDeleteVeiculo(this WebApplication app)
        {
            app.MapDelete("/veiculos/{id}", ([FromRoute] int id, IVeiculoService veiculoService) =>
            {
                var veiculo = veiculoService.BuscaPorId(id);
                if (veiculo == null) return Results.NotFound();

                veiculoService.Apagar(veiculo);

                return Results.NoContent();
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Veiculos")
            .WithName("DeleteVeiculo")
            .WithSummary("Remove um veículo")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        }
    }
}
