using GraphQLDemo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<CitySuggestion> Cities { get; set; }
    }
}
