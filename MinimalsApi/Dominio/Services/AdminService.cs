using MinimalsApi.Dominio.DTO;
using MinimalsApi.Dominio.Entidades;
using MinimalsApi.Dominio.Interfaces;
using MinimalsApi.Infraestrutura;

namespace MinimalsApi.Dominio.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public Admin? BuscaPorId(int id)
        {
            return _context.Admins.Where(v => v.Id == id).FirstOrDefault();
        }

        public Admin Incluir(Admin administrador)
        {
            _context.Admins.Add(administrador);
            _context.SaveChanges();

            return administrador;
        }

        public Admin? Login(LoginDTO loginDTO)
        {
            var adm = _context.Admins.Where(a => a.Email == loginDTO.Email && a.Password == loginDTO.Password).FirstOrDefault();
            return adm;
        }

        public List<Admin> Todos(int? pagina)
        {
            var query = _context.Admins.AsQueryable();

            int itensPorPagina = 10;

            if (pagina != null)
                query = query.Skip(((int)pagina - 1) * itensPorPagina).Take(itensPorPagina);

            return query.ToList();
        }
    }
}