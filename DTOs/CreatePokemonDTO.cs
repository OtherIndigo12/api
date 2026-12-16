using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pokemon_tracker2.DTOs
{
    public class CreatePokemonDTO
    {
        public int Dex {get; set;}
        public string Name {get; set;}
        public string Type {get; set;}
        public bool Used {get; set;}
    }
}