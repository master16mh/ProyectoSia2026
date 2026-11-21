using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoSia2026.Shared.DTOS.Cargos
{
    public class CargosModificarDTO
    {
        [Required(ErrorMessage = "El nombre del cargo es obligatorio")]
        public string Nombre { get; set; }
    }
}
