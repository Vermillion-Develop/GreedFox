using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using GreedFox.Services.Interfaces;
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

    public async Task<bool> GetSignUpAsync(string name, string secondname, string patronymic, DateTime? datebirth, string login, string password, int adultid)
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
                return true;
            }
            return false;
        }
        catch
        {
            return false;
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
}
