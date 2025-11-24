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
    public class VisitaController : ControllerBase
    {
        private readonly CybercorpContext db;

        public VisitaController(CybercorpContext db)
        {
            this.db = db;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<IEnumerable<Visita>>> Listar()
        {
            return Ok(await db.Visitas.Include(v => v.Personal).ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Visita>> Crear(Visita visita)
        {
            db.Visitas.Add(visita);
            await db.SaveChangesAsync();
            return Ok(visita);
        }
    }
}