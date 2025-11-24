using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Cybercorp.Models
{
    public class Personal
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(50, ErrorMessage = "El cargo no puede superar los 50 caracteres")]
        public string Cargo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Phone(ErrorMessage = "Debe ingresar un número de teléfono válido")]
        public string Telefono { get; set; } = string.Empty;

        public ICollection<Visita>? Visitas { get; set; }
        public ICollection<Pedido>? Pedidos { get; set; }
    }
}