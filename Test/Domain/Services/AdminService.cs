using Microsoft.EntityFrameworkCore;
using MinimalsApi.Dominio.Entidades;
using MinimalsApi.Dominio.Services;
using MinimalsApi.Infraestrutura;

namespace Test.Domain.Entidades;

[TestClass]
public class AdministradorServicoTest
{
    private AppDbContext CriarContextoDeTeste()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }


    [TestMethod]
    public void TestandoSalvarAdministrador()
    {
        // Arrange
        var context = CriarContextoDeTeste();
        // Limpa o contexto (InMemory database não suporta TRUNCATE)
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        // Conta quantos admins já existem (pode ter seed data)
        var administradorServico = new AdminService(context);
        var contadorInicial = administradorServico.Todos(null).Count();

        var adm = new Admin();
        adm.Email = "teste@teste.com";
        adm.Password = "teste";
        adm.Perfil = "Adm";

        // Act
        administradorServico.Incluir(adm);

        // Assert - Verifica se aumentou em 1
        var contadorFinal = administradorServico.Todos(null).Count();
        Assert.AreEqual(contadorInicial + 1, contadorFinal);
    }

    [TestMethod]
    public void TestandoBuscaPorId()
    {
        // Arrange
        var context = CriarContextoDeTeste();
        // Limpa o contexto (InMemory database não suporta TRUNCATE)
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var adm = new Admin();
        adm.Email = "teste@teste.com";
        adm.Password = "teste";
        adm.Perfil = "Adm";

        var administradorServico = new AdminService(context);

        // Act
        var adminInserido = administradorServico.Incluir(adm);
        var admDoBanco = administradorServico.BuscaPorId(adminInserido.Id);

        // Assert - Verifica se o ID do admin inserido é encontrado
        Assert.AreEqual(adminInserido.Id, admDoBanco?.Id);
        Assert.AreEqual("teste@teste.com", admDoBanco?.Email);
    }
}