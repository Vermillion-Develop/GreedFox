using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GreedFoxShared.SharedModels;

namespace GreedFox.Services.Interfaces;

public interface IGameApi
{
   Task<List<GameDTO?>> GetAllGamesAsync();
    Task<List<GenresInGameDTO?>> GetGenresAsync(int gameId);
    Task<bool> BuyGameAsync(int? userId, int? gameId, bool? status, int? licensionId, DateTime? dateExpired);
}
