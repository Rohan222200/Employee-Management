using EmployeeManagement.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Data.Context
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<EmployeeMaster> EmployeeMasters { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>()
                .ToTable("Country");

            modelBuilder.Entity<State>()
                .ToTable("State");

            modelBuilder.Entity<City>()
                .ToTable("City");

            modelBuilder.Entity<EmployeeMaster>()
                .ToTable("EmployeeMaster");
        }
    }
}
