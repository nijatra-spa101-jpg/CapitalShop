using CapitalShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace CapitalShop.Data
{
    public class CapitalDbContext : DbContext
    {
        public CapitalDbContext(DbContextOptions options) : base(options)
        {
        }
       public DbSet<Product>products { get; set; }
        public DbSet<Category>categories { get; set; }
    }
}
