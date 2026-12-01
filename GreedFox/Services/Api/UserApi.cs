using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using GreedFox.Services.Interfaces;
using GreedFoxShared.ModelsDTO;
using GreedFoxShared.RequestsDTO;
using GreedFoxShared.SharedModels;
using MsBox.Avalonia;

namespace GreedFox.Services.Api;

public class UserApi : IUserApi
{
    private readonly HttpClient _httpClient;

    public UserApi()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://100.65.4.111:5000") };
    }

    public async Task<ApiResult> GetSignUpAsync(string name, string secondname, string patronymic, DateTime? datebirth, string login, string password, int adultid)
    {
        try
        {
            NewUserRequestDTO request = new NewUserRequestDTO()
            {
                Name = name,
                SecondName = secondname,
                Patronymic = patronymic,
                DateBirth = datebirth,
                Login = login,
                Password = password,
                AdultId = adultid
            };
            var response = await _httpClient.PostAsJsonAsync("api/User/signUp", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult { IsSuccess = true, ErrorMessage = await response.Content.ReadAsStringAsync() };
            }
            return new ApiResult { IsSuccess = false, ErrorMessage = await response.Content.ReadAsStringAsync() };
        }
        catch(Exception ex)
        {
            return new ApiResult { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<UserDTO?> GetLoginedAsync(string? login, string? password)
    {
        try
        {
            SignInRequestDTO request = new SignInRequestDTO(){Login = login, Password =  password};
            var response = await _httpClient.PostAsJsonAsync("api/User/signIn", request);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserDTO?>();
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
    public async Task<List<UserDTO>> GetAllUsersAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<UserDTO>>("api/User/getUsers");
            if(response == null)
            {
                return new List<UserDTO>();
            }
            return response;
        }
        catch (Exception ex)
        {
            return new List<UserDTO>();
        }
    }
    
    public async Task<ApiResult> MakeNewOrder(int? userId, int? roomId)
    {
        try
        {
            NewOrderRequestDTO request = new NewOrderRequestDTO() {UserId = userId, RoomId = roomId };
            var response = await _httpClient.PostAsJsonAsync("api/User/makeOrder", request);
            if(response.IsSuccessStatusCode)
            {
                return new ApiResult() { IsSuccess = true, ErrorMessage = await response.Content.ReadAsStringAsync()};
            }
            return new ApiResult() { IsSuccess = false, ErrorMessage = await response.Content.ReadAsStringAsync()};
        }
        catch (Exception ex)
        {

            return new ApiResult() { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }
    public async Task<ApiResult> ChangeStatusOrder(int? userId, int? roomId, int? statusId, string? description)
    {
        try
        {
            ChangeOrderRequestDTO request = new ChangeOrderRequestDTO() {UserId = userId, RoomId = roomId, Description = description, StatusId = statusId };
            var response = await _httpClient.PostAsJsonAsync("api/User/changeStatus", request);
            if(response.IsSuccessStatusCode)
            {
                return new ApiResult() { IsSuccess = true, ErrorMessage = await response.Content.ReadAsStringAsync()};
            }
            return new ApiResult() { IsSuccess = false, ErrorMessage = await response.Content.ReadAsStringAsync()};
        }
        catch (Exception ex)
        {

            return new ApiResult() { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }
}
