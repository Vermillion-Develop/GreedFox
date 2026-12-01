using GreedFoxShared.ModelsDTO;
using GreedFoxShared.SharedModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreedFox.Services.Interfaces;

public interface IUserApi
{
    Task<UserDTO?> GetLoginedAsync(string? login, string? password);
    Task<ApiResult> GetSignUpAsync(string name, string secondname, string patronymic, DateTime? datebirth, string login, string password, int adultid);
    Task<List<UserDTO>> GetAllUsersAsync();
    Task<ApiResult> ChangeStatusOrder(int? userId, int? roomId, int? statusId, string? description);
    Task<ApiResult> MakeNewOrder(int? userId, int? roomId);
}
