using System;

namespace GreedFoxShared.SharedModels;

public class UserDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? SecondName { get; set; }
    public string? Patronymic { get; set; }
    public int? RoleId { get; set; }
    public DateTime? DateBirth { get; set; }
    public int? DatalogsId { get; set; }
    public byte[]? Photo { get; set; }
    public DateTime? DateRegistration { get; set; }
    public int? StatusUserId { get; set; }
    public int? AdultRateId { get; set; }

    public string? RoleName { get; set; }
    public string? StatusUserName { get; set; }
    public string? AdultRateName { get; set; }
    public string? LoginName { get; set; }
}
