using GreedFoxShared.ModelsDTO;
using GreedFoxShared.SharedModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreedFox.Services.Interfaces;

public interface IGameApi
{
   Task<List<GameDTO?>> GetAllGamesAsync();
    Task<List<GenresInGameDTO?>> GetGenresAsync(int gameId);
    Task<ApiResult> BuyGameAsync(int? userId, int? gameId, bool? status, int? licensionId, DateTime? dateExpired);
    Task<List<ListGamesDTO>> GetUserGamesAsync(int userId);
    Task<List<PlayerInRoom>> GetPlayersInRoomAsync(int roomId);
    Task<List<RoomDTO>> GetRoomsAsync();
    Task<ApiResult> InsertIntoRoomAsync(int? user, int? room);
    Task<List<StatusRoom>> GetRoomStatuses();
    Task<List<AdultRate>> GetAdultsAsync();
    Task<int?> CreateRoomAsync(string? name, string? description, int? statusRoom, int? min, int? max, int? gameId, int? adult);
    Task<List<OrderDTO>> GetOrdersAsync(int? userId, int? roleId);
}
