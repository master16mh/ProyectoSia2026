using ProyectoSia2026.Shared.ENUM;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoSia2026.Shared.DTOS.Empresas
{
    public class EmpresaDetalleDTO
    {
        public int Id { get; set; }
        public bool EsMiEmpresa { get; set; }
        public string Nombre { get; set; }
        public string RazonSocial { get; set; }
        public string CUIT { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public EnumEstadoEmpresa Estado { get; set; }
    }
}
