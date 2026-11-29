using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class GenresInGame
    {
        public int Id { get; set; }
        public int? GameId { get; set; }
        public int? GenreId { get; set; }
    }
}
