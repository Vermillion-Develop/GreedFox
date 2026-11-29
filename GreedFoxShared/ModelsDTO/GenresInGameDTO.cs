using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class GenresInGameDTO
    {
        public int Id { get; set; }
        public int? GameId { get; set; }
        public int? GenreId { get; set; }
        public string? GenreName { get; set; }
        public string? GameName { get; set; }

    }
}
