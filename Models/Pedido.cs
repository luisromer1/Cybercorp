using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Cybercorp.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el personal que registró el pedido")]
        public int PersonalId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del producto")]
        [StringLength(100)]
        public string Producto { get; set; } = string.Empty;

        [Range(1, 999, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        public bool Concretado { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Personal? Personal { get; set; }
    }
}