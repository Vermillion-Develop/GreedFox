using System;
using System.ComponentModel.DataAnnotations;

namespace GreedFoxShared.RequestsDTO;

public class BuyGameRequestDTO
{
    public int? UserId { get; set; }
    public int? GameId { get; set; }
    public bool? Status { get; set; }
    public int? LicensionId { get; set; }
    public DateTime? DateExpired { get; set; }
}
