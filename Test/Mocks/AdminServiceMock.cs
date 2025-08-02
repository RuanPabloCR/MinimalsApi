using MinimalsApi.Dominio.DTO;
using MinimalsApi.Dominio.Entidades;
using MinimalsApi.Dominio.Interfaces;

namespace Test.Mocks;

public class AdministradorServicoMock : IAdminService
{
    private static List<Admin> admins = new List<Admin>(){
        new Admin{
            Id = 1,
            Email = "adm@teste.com",
            Password = "123456",
            Perfil = "Adm"
        },
        new Admin{
            Id = 2,
            Email = "editor@teste.com",
            Password = "123456",
            Perfil = "Editor"
        }
    };

    public Admin? BuscaPorId(int id)
    {
        return admins.Find(a => a.Id == id);
    }

    public Admin Incluir(Admin admin)
    {
        admin.Id = admins.Count + 1;
        admins.Add(admin);

        return admin;
    }

    public Admin? Login(LoginDTO loginDTO)
    {
        return admins.Find(a => a.Email == loginDTO.Email && a.Password == loginDTO.Password);
    }

    public List<Admin> Todos(int? pagina)
    {
        return admins;
    }
}