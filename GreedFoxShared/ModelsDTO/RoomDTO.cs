using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class RoomDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? StatusRoomId { get; set; }
        public int? Minplayers { get; set; }
        public int? Maxplayers { get; set; }
        public int? GameId { get; set; }
        public int? Currentusers { get; set; }
        public int? AdultDateId { get; set; }


        public string? GameName { get; set; }
        public string? StatusRoomName { get; set; }
        public string? AdultDateName { get; set; }


    }
}
