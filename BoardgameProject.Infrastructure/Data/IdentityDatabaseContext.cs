using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardgameProject.Infrastructure.Data
{

    public class IdentityDatabaseContext : IdentityDbContext
    {

        public const string SQL_SCHEMA = "IdentitySchema";

        public IdentityDatabaseContext(DbContextOptions<IdentityDatabaseContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(SQL_SCHEMA);
            base.OnModelCreating(modelBuilder);
        }


    }
}
