using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GreedFoxShared.SharedModels;

namespace GreedFox.Services.Interfaces;

public interface IUserApi
{
    Task<UserDTO?> GetLoginedAsync(string? login, string? password);
    Task<bool> GetSignUpAsync(string name, string secondname, string patronymic, DateTime? datebirth, string login, string password, int adultid);
}
