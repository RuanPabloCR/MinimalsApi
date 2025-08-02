using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Dominio.Interfaces;
using MinimalsApi.Dominio.Interfaces;
using MinimalsApi.Infraestrutura;
using Microsoft.EntityFrameworkCore;
using Test.Mocks;

namespace Test.Helpers;

public class Setup
{
    public const string PORT = "5001";
    public static TestContext testContext = default!;
    public static WebApplicationFactory<Program> http = default!;
    public static HttpClient client = default!;

    public static void ClassInit(TestContext testContext)
    {
        Setup.testContext = testContext;
        Setup.http = new WebApplicationFactory<Program>();

        Setup.http = Setup.http.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("https_port", Setup.PORT).UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Remove o DbContext real e adiciona um InMemory para testes
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb");
                });

                // Substitui os serviços reais pelos mocks
                var adminServiceDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IAdminService));
                if (adminServiceDescriptor != null)
                    services.Remove(adminServiceDescriptor);

                var veiculoServiceDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IVeiculoService));
                if (veiculoServiceDescriptor != null)
                    services.Remove(veiculoServiceDescriptor);

                services.AddScoped<IAdminService, AdministradorServicoMock>();
                services.AddScoped<IVeiculoService, VeiculoServicoMock>();
            });
        });

        Setup.client = Setup.http.CreateClient();
    }

    public static void ClassCleanup()
    {
        Setup.http.Dispose();
    }
}