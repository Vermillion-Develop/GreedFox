using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class ListGames
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? GameId { get; set; }
        public bool? Status { get; set; }
        public int? LicensionId { get; set; }
        public DateTime? DateActivated { get; set; }
        public DateTime? DateExpired { get; set; }
    }
}
