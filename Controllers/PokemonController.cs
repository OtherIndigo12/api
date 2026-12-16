using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using pokemon_tracker2.DTOs;
using pokemon_tracker2.Models;
using pokemon_tracker2.Services;

namespace pokemon_tracker2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly IPokemonServices _services;
        public PokemonController(IPokemonServices services)
        {
            _services = services;
        }

        [HttpGet]

        public async Task<ActionResult<List<ResponsePokemonDTO>>> GetAll()
        {
            return Ok( await _services.GetAllAsync());
        }

        [HttpGet("GetById/{Id}")]
        public async Task<ActionResult<ResponsePokemonDTO>> GetById(int id)
        {
            ResponsePokemonDTO? pokemon = await _services.GetByIdAsync(id);

            if(pokemon is null)
            {
                return NotFound();
            }

            return Ok(pokemon);
        }

        [HttpPost("AddPokemon")]

        public async Task<ActionResult<ResponsePokemonDTO>> AddPokemon([FromBody] CreatePokemonDTO dto)
        {
            ResponsePokemonDTO pokemon = await _services.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new {id = pokemon.Id}, pokemon);
        }

        [HttpPut("Update/{id}")]

        public async Task<ActionResult<ResponsePokemonDTO>> Update(int id, [FromBody] UpdatePokemonDTO dto)
        {
            ResponsePokemonDTO? pokemon = await _services.UpdateAsync(id, dto);

            if (pokemon is null)
            {
                return NotFound(); 
            }

            return Ok(pokemon);
        }

        [HttpDelete("Delete/{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _services.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}