using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pokemon_tracker2.Models
{
    public class ModelEntity
    {
        public int Id {get; set;}

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        public DateTime UpdatedAt {get; set;} = DateTime.UtcNow;
    }
}