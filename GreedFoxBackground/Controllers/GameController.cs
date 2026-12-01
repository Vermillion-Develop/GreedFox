using GreedFoxBackground.Data;
using GreedFoxShared.RequestsDTO;
using GreedFoxShared.SharedModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreedFoxBackground.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : Controller
    {
        private readonly AppDataContext _context;
        public GameController(AppDataContext context)
        {
            _context = context;
        }

        [HttpGet("getGames")]
        public async Task<ActionResult<IEnumerable<GameDTO>>> GetGames()
        {
            try
            {

                var list = await (from g in _context.Games
                                  join c in _context.GameCategories on g.GameCategoryId equals c.Id
                                  join t in _context.GameThemes on g.GameThemeId equals t.Id
                                  join a in _context.AdultRates on g.AdultRateId equals a.Id
                                  select new GameDTO()
                                  {
                                      Id = g.Id,
                                      Name = g.Name,
                                      Cost = g.Cost,
                                      GameCategoryId = g.GameCategoryId,
                                      GameThemeId = g.GameThemeId,
                                      Description = g.Description,
                                      AdultRateId = g.AdultRateId,
                                      GameCategoryName = c.Name,
                                      GameThemeName = t.Name,
                                      AdultRateName = a.Name,
                                      Photo = g.Photo
                                  }).ToListAsync();
                return Ok(list);
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [HttpGet("getGenres")]
        public async Task<ActionResult<IEnumerable<GenresInGameDTO>>> GetGenres([FromQuery] int gameId)
        {
            try
            {
                var list = await (from l in _context.GenresInGames
                                  join
                                  g in _context.Genres on l.GenreId equals g.Id
                                  where l.GameId == gameId
                                  select new GenresInGameDTO()
                                  {
                                      Id = l.Id,
                                      GenreId = g.Id,
                                      GenreName = g.Name
                                  }).ToListAsync();

                return Ok(list);
            }
            catch
            {
                return StatusCode(500);
            }
        }

        [HttpPost("buyGame")]
        public async Task<IActionResult> BuyGame([FromBody] BuyGameRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var userHaveGame = await _context.ListGames.Where(x => x.GameId == request.GameId && x.UserId == request.UserId).FirstOrDefaultAsync();
                if (userHaveGame != null)
                {
                    return BadRequest(new { message = "Игра уже имеется на этом аккаунте." });
                }

                var newGameInLib = new ListGames()
                {
                    GameId = request.GameId,
                    UserId = request.UserId,
                    LicensionId = request.LicensionId,
                    Status = request.Status,
                    DateActivated = DateTime.UtcNow,
                    DateExpired = request.DateExpired
                };
                if (newGameInLib == null)
                {
                    return BadRequest(new { message = "При обработке покупки произошла ошибка" });
                }
                await _context.ListGames.AddAsync(newGameInLib);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200, new { message = "Игра успешно добавлена в вашу библиотеку." });
            }
            catch
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "При обработке покупки произошла ошибка" });
            }
        }

        [HttpGet("getLibrary")]
        public async Task<ActionResult<IEnumerable<ListGamesDTO>>> GetUserGames([FromQuery] int userId)
        {
            try
            {
                var gameList = await (from l in _context.ListGames
                                      join
                                      g in _context.Games on l.GameId equals g.Id
                                      join
                                      u in _context.Users on l.UserId equals u.Id
                                      join
                                      b in _context.Licensions on l.LicensionId equals b.Id
                                      where l.UserId == userId
                                      select new ListGamesDTO()
                                      {
                                          Id = l.Id,
                                          UserId = l.UserId,
                                          GameId = l.GameId,
                                          Status = l.Status,
                                          LicensionId = l.LicensionId,
                                          DateActivated = l.DateActivated,
                                          DateExpired = l.DateExpired,

                                          LicensionName = b.Name,
                                          UserName = u.Name,
                                          GameName = g.Name
                                      }).ToListAsync();
                return Ok(gameList);
            }

            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка получения игр на аккаунте" });
            }
        }

        [HttpGet("getRooms")]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRooms()
        {
            try
            {
                var list = await (from r in _context.Rooms
                                  join
                                  a in _context.AdultRates on r.AdultDateId equals a.Id
                                  join
                                  s in _context.StatusesRoom on r.StatusRoomId equals s.Id
                                  join
                                  g in _context.Games on r.GameId equals g.Id
                                  select new RoomDTO()
                                  {
                                      Id = r.Id,
                                      Name = r.Name,
                                      Description = r.Description,
                                      StatusRoomId = r.StatusRoomId,
                                      Minplayers = r.Minplayers,
                                      Maxplayers = r.Maxplayers,
                                      GameId = r.GameId,
                                      Currentusers = r.Currentusers,
                                      AdultDateId = r.AdultDateId,

                                      GameName = g.Name,
                                      StatusRoomName = s.Name,
                                      AdultDateName = a.Name
                                  }).ToListAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Не удалось получить список комнат" });
            }
        }

        [HttpGet("getUsers")]
        public async Task<ActionResult<IEnumerable<PlayerInRoom>>> GetPlayersInRoom([FromQuery] int roomId)
        {
            try
            {
                var list = await _context.Players.Where(x => x.RoomId == roomId).ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        [HttpPost("insertRoom")]
        public async Task<IActionResult> InsertIntoRoom([FromBody] PlayerInRoom request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existUser = await _context.Players.Where(x => x.UserId == request.UserId && x.RoomId == request.RoomId).FirstOrDefaultAsync();
                if(existUser != null)
                {
                    return BadRequest(new { message = "Вы уже состоите в этой комнате" });
                }
                var newPlay = new PlayerInRoom()
                {
                    UserId = request.UserId,
                    RoomId = request.RoomId,
                    Status = true
                };
                await _context.Players.AddAsync(newPlay);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200, new {message = "Успешно присоединились"});
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new {message = "Произошла ошибка при попытке присоединиться"});
            }
        }

        [HttpGet("getStatusRoom")]
        public async Task <ActionResult<IEnumerable<StatusRoom>>> GetStatusesRoom()
        {
            try
            {
                var list = await _context.StatusesRoom.ToListAsync();
                return Ok(list);

            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}");
            }
        }

        [HttpGet("getAdult")]
        public async Task <ActionResult<IEnumerable<AdultRate>>> GetAdults()
        {
            try
            {
                var list = await _context.AdultRates.ToListAsync();
                return Ok(list);
            }
            catch(Exception ex)
            {
                return BadRequest($"{ex.Message}");
            }
        }

        [HttpPost("createRoom")]
        public async Task <ActionResult<int>> CreateRoomAsync([FromBody] CreateRoomRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var newRoom = new Room()
                {
                    Name  = request.Name,
                    Description = request.Description,
                    StatusRoomId = request.StatusRoomId,
                    Minplayers = request.Minplayers,
                    Maxplayers = request.Maxplayers,
                    GameId = request.GameId,
                    Currentusers = request.Currentusers,
                    AdultDateId = request.AdultDateId
                };
                await _context.Rooms.AddAsync(newRoom);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return newRoom.Id;
            }
            catch(Exception ex)
            {
                return BadRequest();
            }
        }

        [HttpGet("getOrders")]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrders(int? userId, int? roleId)
        {
            try
            {
                if (roleId == 3)
                {
                    var list = await (from o in _context.Orders
                                      join
                                      s in _context.StatusesOrder on o.StatusOrderId equals s.Id
                                      join
                                      u in _context.Users on o.UserId equals u.Id
                                      join
                                      r in _context.Rooms on o.RoomId equals r.Id
                                      where o.UserId == userId
                                      select new OrderDTO()
                                      {
                                          Id = o.Id,
                                          RoomId = o.RoomId,
                                          UserId = o.UserId,
                                          StatusOrderId = o.StatusOrderId,
                                          Description = o.Description,
                                          DateMaded = o.DateMaded,
                                          DateChanged = o.DateChanged,

                                          RoomName = r.Name,
                                          UserName = u.Name,
                                          StatusOrderName = s.Name
                                      }).ToListAsync();
                    return Ok(list);
                }
                else
                {
                    var list = await (from o in _context.Orders
                                      join
                                      s in _context.StatusesOrder on o.StatusOrderId equals s.Id
                                      join
                                      u in _context.Users on o.UserId equals u.Id
                                      join
                                      r in _context.Rooms on o.RoomId equals r.Id
                                      select new OrderDTO()
                                      {
                                          Id = o.Id,
                                          RoomId = o.RoomId,
                                          UserId = o.UserId,
                                          StatusOrderId = o.StatusOrderId,
                                          Description = o.Description,
                                          DateMaded = o.DateMaded,
                                          DateChanged = o.DateChanged,

                                          RoomName = r.Name,
                                          UserName = u.Name,
                                          StatusOrderName = s.Name
                                      }).ToListAsync();
                    return Ok(list);
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
