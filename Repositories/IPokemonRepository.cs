using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pokemon_tracker2.Models;

namespace pokemon_tracker2.Repositories
{
    public interface IPokemonRepository
    {
        Task<List<Pokemon>> GetAllAsync();
        Task<Pokemon?> GetByIdAsync(int Id);
        Task<Pokemon> AddAsync(Pokemon pokemon);
        Task UpdateAsync(Pokemon pokemon);
        Task DeleteAsync(Pokemon pokemon);
    }
}