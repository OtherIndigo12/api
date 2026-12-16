using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pokemon_tracker2.DTOs;

namespace pokemon_tracker2.Services
{
    public interface IPokemonServices
    {
        Task<List<ResponsePokemonDTO>> GetAllAsync();

        Task<ResponsePokemonDTO?> GetByIdAsync(int id);

        Task<ResponsePokemonDTO> CreateAsync(CreatePokemonDTO dto);

        Task<ResponsePokemonDTO?> UpdateAsync(int id, UpdatePokemonDTO dto);

        Task<bool> DeleteAsync(int id);
    }
}