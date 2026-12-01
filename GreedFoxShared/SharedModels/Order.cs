using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class Order
    {
        public int Id { get; set; }
        public int? RoomId  { get; set; }
        public int? UserId { get; set; }
        public int? StatusOrderId { get; set; }
        public string? Description { get; set; }
        public DateTime? DateMaded { get; set; }
        public DateTime? DateChanged { get; set; }
    }
}
