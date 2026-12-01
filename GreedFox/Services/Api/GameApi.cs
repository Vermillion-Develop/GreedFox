using Avalonia.Controls;
using GreedFox.Services.Interfaces;
using GreedFoxShared.ModelsDTO;
using GreedFoxShared.RequestsDTO;
using GreedFoxShared.SharedModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace GreedFox.Services.Api;

public class GameApi : IGameApi
{
    private readonly HttpClient _httpClient;

    public GameApi()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://100.65.4.111:5000") };
    }

    public async Task<List<GameDTO?>> GetAllGamesAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<GameDTO?>>("api/Game/getGames");
            if (response == null)
            {
                return new List<GameDTO?>();
            }

            return response;
        }
        catch
        {
            return new List<GameDTO?>();
        }
    }

    public async Task<List<GenresInGameDTO?>> GetGenresAsync(int gameId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<GenresInGameDTO?>>($"api/Game/getGenres?gameId={gameId}");

            if (response == null)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Сука", "Нулл", ButtonEnum.Ok);
                return new List<GenresInGameDTO?>();
            }
            return response;
        }
        catch (Exception ex)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok).ShowAsync();
            return new List<GenresInGameDTO?>();
        }
    }

    public async Task<ApiResult> BuyGameAsync(int? userId, int? gameId, bool? status, int? licensionId, DateTime? dateExpired)
    {

        try
        {
            BuyGameRequestDTO request = new BuyGameRequestDTO() { UserId = userId, GameId = gameId, Status = status, LicensionId = licensionId, DateExpired = dateExpired };
            var response = await _httpClient.PostAsJsonAsync("api/Game/buyGame", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult { IsSuccess = true, ErrorMessage = await response.Content.ReadAsStringAsync() };
            }
            return new ApiResult { IsSuccess = false, ErrorMessage = await response.Content.ReadAsStringAsync() };
        }
        catch (Exception ex)
        {
            return new ApiResult { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }
    public async Task<List<ListGamesDTO>> GetUserGamesAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<ListGamesDTO>>($"api/Game/getLibrary?userId={userId}");
            if (response == null)
            {
                return new List<ListGamesDTO>();
            }
            return response;
        }
        catch (Exception ex)
        {
            return new List<ListGamesDTO>();
        }
    }
    public async Task<List<RoomDTO>> GetRoomsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<RoomDTO>>("api/Game/getRooms");
            if (response == null)
            {
                return new List<RoomDTO>();
            }
            return response;
        }
        catch (Exception ex)
        {
            return new List<RoomDTO>();
        }
    }

    public async Task<List<PlayerInRoom>> GetPlayersInRoomAsync(int roomId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<PlayerInRoom>>($"api/Game/getUsers?roomId={roomId}");
            if (response == null)
            {

                return new List<PlayerInRoom>();

            }
            return response;
        }
        catch (Exception ex)
        {
            return new List<PlayerInRoom>();
        }
    }

    public async Task<ApiResult> InsertIntoRoomAsync(int? user, int? room)
    {
        try
        {
            PlayerInRoom request = new PlayerInRoom() { RoomId = room, UserId = user };
            var response = await _httpClient.PostAsJsonAsync("api/Game/insertRoom", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult() { IsSuccess = true, ErrorMessage = await response.Content.ReadAsStringAsync() };
            }
            return new ApiResult() { IsSuccess = false, ErrorMessage = await response.Content.ReadAsStringAsync() };
        }
        catch (Exception ex)
        {
            return new ApiResult() { IsSuccess = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<List<AdultRate>> GetAdultsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<AdultRate>>("api/Game/getAdult");
            if (response == null)
            {
                return new List<AdultRate>();
            }
            return response;
        }
        catch
        {
            return new List<AdultRate>();
        }
    }
    public async Task<List<StatusRoom>> GetRoomStatuses()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<StatusRoom>>("api/Game/getStatusRoom");
            if (response == null)
            {
                return new List<StatusRoom>();
            }
            return response;
        }
        catch
        {
            return new List<StatusRoom>();
        }
    }
    public async Task<int?> CreateRoomAsync(string? name, string? description, int? statusRoom, int? min, int? max, int? gameId, int? adult)
    {
        try
        {
            CreateRoomRequestDTO request = new CreateRoomRequestDTO() { Name = name, Description = description, StatusRoomId = statusRoom, Minplayers = min, Maxplayers = max, GameId = gameId, AdultDateId = adult, Currentusers = 0 };
            var response = await _httpClient.PostAsJsonAsync("api/Game/createRoom", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<int?>();
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task<List<OrderDTO>> GetOrdersAsync(int? userId, int? roleId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<OrderDTO>>($"api/Game/getOrders?userId={userId}&roleId={roleId}");
            if(response == null)
            {
                return new List<OrderDTO>();
            }
            return response;
        }
        catch (Exception ex)
        {
            return new List<OrderDTO>();
        }
    }
}

