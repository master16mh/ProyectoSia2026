using ProyectoSia2026.BD.Data.Entities;
using ProyectoSia2026.Shared.DTOS.Empresas;

namespace ProyectoSia2026.Repository.Implementaciones
{
    public interface IEmpresasServicio
    {
        Task<List<EmpresaListaDTO>> GetAllEnterprises();
        Task<EmpresaDetalleDTO> GetEnterpriseById(int Id);
        Task<List<EmpresaListaDTO>> GetEnterpriseByName(string nombre);
        Task<EmpresaListaDTO> GetEnterpriseByCUIT(string cuit);
        Task<string> AddEnterprise(Empresas enterpriseId);
        Task<string> ModifyEnterprise(EmpresaModificarDTO enterprise, int enterpriseId);
    }
}