using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinimalApi.Dominio.Enums;
using MinimalsApi.Dominio.DTO;
using MinimalsApi.Dominio.Entidades;
using MinimalsApi.Dominio.Interfaces;
using MinimalsApi.Dominio.ModelViews;

namespace MinimalsApi.Rotas
{
    public static class AdministradoresRotas
    {
        public static void MapAdministradores(this WebApplication app)
        {
            app.MapGet("/administradores", ([FromQuery] int? pagina, IAdminService adminService) =>
            {
                var adms = new List<AdministradorModelView>();
                var administradores = adminService.Todos(pagina);
                foreach (var adm in administradores)
                {
                    adms.Add(new AdministradorModelView
                    {
                        Id = adm.Id,
                        Email = adm.Email,
                        Perfil = adm.Perfil
                    });
                }
                return Results.Ok(adms);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administradores")
            .WithName("GetAdministradores")
            .WithSummary("Lista todos os administradores")
            .Produces<List<AdministradorModelView>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
        }

        public static void MapGetAdministrador(this WebApplication app)
        {
            app.MapGet("/administradores/{id}", ([FromRoute] int id, IAdminService adminService) =>
            {
                var administrador = adminService.BuscaPorId(id);
                if (administrador == null) return Results.NotFound();
                return Results.Ok(new AdministradorModelView
                {
                    Id = administrador.Id,
                    Email = administrador.Email,
                    Perfil = administrador.Perfil
                });
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administradores")
            .WithName("GetAdministrador")
            .WithSummary("Busca um administrador por ID")
            .Produces<AdministradorModelView>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
        }

        public static void MapPostAdministrador(this WebApplication app)
        {
            app.MapPost("/administradores", ([FromBody] AdministradorDTO administradorDTO, IAdminService adminService) =>
            {
                var validacao = new ErrosDeValidacao
                {
                    Mensagens = new List<string>()
                };

                if (string.IsNullOrEmpty(administradorDTO.Email))
                    validacao.Mensagens.Add("Email não pode ser vazio");
                if (string.IsNullOrEmpty(administradorDTO.Senha))
                    validacao.Mensagens.Add("Senha não pode ser vazia");
                if (administradorDTO.Perfil == null)
                    validacao.Mensagens.Add("Perfil não pode ser vazio");

                if (validacao.Mensagens.Count > 0)
                    return Results.BadRequest(validacao);

                var administrador = new Admin
                {
                    Email = administradorDTO.Email,
                    Password = administradorDTO.Senha,
                    Perfil = administradorDTO.Perfil?.ToString() ?? Perfil.Editor.ToString()
                };

                adminService.Incluir(administrador);

                return Results.Created($"/administradores/{administrador.Id}", new AdministradorModelView
                {
                    Id = administrador.Id,
                    Email = administrador.Email,
                    Perfil = administrador.Perfil
                });
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administradores")
            .WithName("PostAdministrador")
            .WithSummary("Cria um novo administrador")
            .Produces<AdministradorModelView>(StatusCodes.Status201Created)
            .Produces<ErrosDeValidacao>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);
        }
    }
}
