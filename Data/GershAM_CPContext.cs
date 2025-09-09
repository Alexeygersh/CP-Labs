using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GershAM_CP.Models;

namespace GershAM_CP.Data
{
    public class GershAM_CPContext : DbContext
    {
        public GershAM_CPContext (DbContextOptions<GershAM_CPContext> options)
            : base(options)
        {
        }

        public DbSet<GershAM_CP.Models.Movie> Movie { get; set; } = default!;
    }
}
