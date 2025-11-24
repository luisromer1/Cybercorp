using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cybercorp.Models;
using Microsoft.EntityFrameworkCore;

namespace Cybercorp.Data
{
    public class CybercorpContext: DbContext
    {
        public CybercorpContext(DbContextOptions<CybercorpContext> options)
            : base(options)
        {}

        public DbSet<Personal> Personal { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
    }
}