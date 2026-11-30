using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class PlayerInRoomDTO
    {
        public int Id { get; set; }
        public int? RoomId { get; set; }
        public int? UserId { get; set; }
        public bool? Status { get; set; }


    }
}
