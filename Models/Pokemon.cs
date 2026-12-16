using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pokemon_tracker2.Models
{
    public class Pokemon : ModelEntity
    {
        public int Dex {get; set;}
        public string Name {get; set;} = string.Empty;
        public string Type {get; set;} = string.Empty;
        public bool Used {get; set;}
    }
}