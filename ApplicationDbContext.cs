using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2
{
  
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users {get;set;}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("server=.;Database=Asp13;Trusted_connection=True;TrustServerCertificate=True");
            
        }
    }
}