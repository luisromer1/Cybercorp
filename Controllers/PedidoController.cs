using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cybercorp.Data;
using Cybercorp.Models;

namespace Cybercorp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly CybercorpContext db;

        public PedidoController(CybercorpContext db)
        {
            this.db = db;
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> Listar()
        {
            var pedidos = await db.Pedidos.Include(p => p.Personal).ToListAsync();
            return Ok(pedidos);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Pedido p)
        {
            db.Pedidos.Add(p);
            await db.SaveChangesAsync();
            return Ok(p);
        }
    }
}