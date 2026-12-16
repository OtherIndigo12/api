using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pokemon_tracker2.Models;
using Microsoft.EntityFrameworkCore;

namespace pokemon_tracker2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Pokemon> Pokemons {get; set;}
    }
}