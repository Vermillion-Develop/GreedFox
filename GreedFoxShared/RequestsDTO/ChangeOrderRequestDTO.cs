using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.RequestsDTO
{
    public class ChangeOrderRequestDTO
    {
        public int? RoomId { get; set; }
        public int? UserId { get; set; }
        public int? StatusId { get; set; }
        public string? Description { get; set; }
    }
}
