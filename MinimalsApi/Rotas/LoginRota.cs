using Microsoft.AspNetCore.Mvc;
using MinimalsApi.Dominio.DTO;
using MinimalsApi.Dominio.Interfaces;
using MinimalsApi.Dominio.ModelViews;
using MinimalsApi.Dominio.Services;

namespace MinimalsApi.Rotas
{
    public static class LoginRota
    {
        public static void MapLogin(this WebApplication app)
        {
            app.MapPost("/administradores/login", ([FromBody] LoginDTO loginDTO, IAdminService adminService, ITokenService tokenService) =>
            {
                var admin = adminService.Login(loginDTO);
                if (admin != null)
                {
                    var token = tokenService.GerarToken(admin);
                    return Results.Ok(new AdministradorLogado
                    {
                        Email = admin.Email,
                        Perfil = admin.Perfil,
                        Token = token
                    });
                }
                else
                {
                    return Results.Unauthorized();
                }
            })
            .AllowAnonymous()
            .WithTags("Administradores")
            .WithName("Login")
            .WithSummary("Realiza o login do administrador")
            .WithDescription("Endpoint para autenticação de administradores")
            .Produces<AdministradorLogado>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
        }
    }
}
