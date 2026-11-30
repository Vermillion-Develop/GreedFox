using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFoxShared.SharedModels
{
    public class ListGamesDTO
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? GameId { get; set; }
        public bool? Status { get; set; }
        public int? LicensionId { get; set; }
        public DateTime? DateActivated { get; set; }
        public DateTime? DateExpired { get; set; }

        public string? LicensionName { get; set; }
        public string? UserName { get; set; }
        public string? GameName { get; set; }
    }
}
