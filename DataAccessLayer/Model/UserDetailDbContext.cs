using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Model
{
    public class UserDetailDbContext : DbContext
    {
        public DbSet<UserDetail> Users { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\sqlexpress;Database=HonDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
