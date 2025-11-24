using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Cybercorp.Models
{
    public class Visita
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un personal asignado")]
        public int PersonalId { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio")]
        [StringLength(80)]
        public string Cliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(120)]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la fecha de la visita")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [StringLength(250)]
        public string? Observacion { get; set; }

        public Personal? Personal { get; set; }
    }
}