using System;

namespace GreedFoxShared.SharedModels;

public class Game
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Cost { get; set; }
    public int? GameCategoryId { get; set; }
    public int? GameThemeId { get; set; }
    public string? Description { get; set; }
    public int? AdultRateId { get; set; }
    public byte[]? Photo { get; set; }
}
