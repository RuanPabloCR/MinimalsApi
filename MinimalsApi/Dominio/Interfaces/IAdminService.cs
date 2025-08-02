using MinimalsApi.Dominio.DTO;
using MinimalsApi.Dominio.Entidades;

namespace MinimalsApi.Dominio.Interfaces
{
    public interface IAdminService
    {
        Admin? Login(LoginDTO loginDTO);
        Admin Incluir(Admin administrador);
        Admin? BuscaPorId(int id);
        List<Admin> Todos(int? pagina);
    }
}
