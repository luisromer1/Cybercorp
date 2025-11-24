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
    public class PersonalController : ControllerBase
    {
        private readonly CybercorpContext db;

        public PersonalController(CybercorpContext db)
        {
            this.db = db;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<IEnumerable<Personal>>> Listar()
        {
            return Ok(await db.Personal.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Personal>> Crear(Personal p)
        {
            db.Personal.Add(p);
            await db.SaveChangesAsync();
            return Ok(p);
        }
    }
}