using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace GreedFoxShared.SharedModels;

public class GameUI
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public decimal? Cost { get; set; }
    public int? GameCategoryId { get; set; }
    public int? GameThemeId { get; set; }
    public string? Description { get; set; }
    public int? AdultRateId { get; set; }
    public byte[]? Photo { get; set; }
    public Bitmap? DehashedPhoto { get; set; }

    public string? GameCategoryName { get; set; }
    public string? GameThemeName { get; set; }
    public string? AdultRateName { get; set; }
}
