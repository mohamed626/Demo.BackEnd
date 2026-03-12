using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Infrastructure
{
    public class DemoDBContext: DbContext
    {
        public DemoDBContext(DbContextOptions<DemoDBContext> options): base(options)
        {
            
        }

        public DbSet<Domain.Entites.Property> Properties { get; set; }
        public DbSet<Domain.Entites.PropertType> PropertTypes { get; set; }

    }
}
