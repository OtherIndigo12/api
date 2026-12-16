using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pokemon_tracker2.DTOs;
using pokemon_tracker2.Models;
using pokemon_tracker2.Repositories;

namespace pokemon_tracker2.Services
{
    public class PokemonServices : IPokemonServices
    {
         private readonly IPokemonRepository _repository;
        public PokemonServices(IPokemonRepository repository)
        {
            _repository = repository;
        }

        //Get All
        public async Task<List<ResponsePokemonDTO>> GetAllAsync()
        {
            List<Pokemon> pokemons = await _repository.GetAllAsync();
            return pokemons.Select(ToDto).ToList();
        }

        //ID
        public async Task<ResponsePokemonDTO?> GetByIdAsync(int id)
        {
            Pokemon? pokemons = await _repository.GetByIdAsync(id);
            if(pokemons is null)
            {
                return null;
            }
            return ToDto(pokemons);
        }

        //Add
        public async Task<ResponsePokemonDTO> CreateAsync(CreatePokemonDTO dto)
        {
            Pokemon pokemons = new Pokemon();
            pokemons.Dex = dto.Dex;
            pokemons.Name = dto.Name;
            pokemons.Type = dto.Type;
            pokemons.Used = dto.Used;

            //_repository.AddAsync(pokemons);

            Pokemon saved = await _repository.AddAsync(pokemons);

            return ToDto(saved);
        }

        public async Task<ResponsePokemonDTO?> UpdateAsync(int id, UpdatePokemonDTO dto)
        {
            Pokemon pokemons = await _repository.GetByIdAsync(id);

            if (pokemons is null)
            {
                return null;
            }

            pokemons.Dex = dto.Dex;
            pokemons.Name = dto.Name;
            pokemons.Type = dto.Type;
            pokemons.Used = dto.Used;
              
            pokemons.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(pokemons);

            return ToDto(pokemons);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Pokemon? pokemon = await _repository.GetByIdAsync(id);

            if(pokemon is null)
            {
                
                return false;
            }

            await _repository.DeleteAsync(pokemon);
            return true;
        }


        //Helper
        private static ResponsePokemonDTO ToDto(Pokemon pokemon)
        {
            return new ResponsePokemonDTO
            {
                Id = pokemon.Id,
                Dex = pokemon.Dex,
                Name = pokemon.Name,
                Type = pokemon.Type,
                Used = pokemon.Used    
            };
        }
    }
}