using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public int? RoomId  { get; set; }
        public int? UserId { get; set; }
        public int? StatusOrderId { get; set; }
        public string? Description { get; set; }
        public DateTime? DateMaded { get; set; }
        public DateTime? DateChanged { get; set; }

        public string? RoomName { get; set; }
        public string? UserName { get; set; }
        public string? StatusOrderName { get; set; }
    }
}
