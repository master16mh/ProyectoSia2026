using ProyectoSia2026.BD.Data.Entities;
using ProyectoSia2026.Shared.DTOS.Cargos;

namespace ProyectoSia2026.Repository.Implementaciones
{
    public interface ICargoServicio
    {
        Task<List<CargosDTO>> GetRoles();
        Task<Cargos> GetRolesById(int Id);
        Task<string> AddRole(CargosDTO cargos);
        Task<string> UpdateRole(Cargos cargos, int cargoId);
    }
}