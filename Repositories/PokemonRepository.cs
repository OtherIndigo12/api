using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pokemon_tracker2.Data;
using pokemon_tracker2.Models;
using Microsoft.EntityFrameworkCore;

namespace pokemon_tracker2.Repositories
{
    public class PokemonRepository : IPokemonRepository
    {
        private readonly AppDbContext _db;

        public PokemonRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Pokemon>> GetAllAsync()
        {
            return await _db.Set<Pokemon>().ToListAsync();
        }

        public async Task<Pokemon?> GetByIdAsync(int id)
        {
           
            return await _db.Pokemons.FindAsync(id);
        }

        public async Task<Pokemon> AddAsync(Pokemon pokemon)
        {
            await _db.Pokemons.AddAsync(pokemon);

            await _db.SaveChangesAsync();
            return pokemon;
        }

        public async Task UpdateAsync(Pokemon pokemon)
        {
            _db.Pokemons.Update(pokemon);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Pokemon pokemon)
        {
            _db.Pokemons.Remove(pokemon);
           await _db.SaveChangesAsync();
        }
    }
}