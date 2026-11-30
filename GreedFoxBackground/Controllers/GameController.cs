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
        public async Task <IActionResult> BuyGame([FromBody] BuyGameRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var userHaveGame = await _context.ListGames.Where(x => x.GameId == request.GameId && x.UserId == request.UserId).FirstOrDefaultAsync();
                if (userHaveGame != null) 
                {
                    return BadRequest(new {message = "Игра уже имеется на этом аккаунте."});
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
                if(newGameInLib == null)
                {
                    return BadRequest(new { message = "При обработке покупки произошла ошибка" });
                }
                await _context.ListGames.AddAsync(newGameInLib);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200, new {message = "Игра успешно добавлена в вашу библиотеку."});
            }
            catch
            {
                await transaction.RollbackAsync();
                return BadRequest(new {message = "При обработке покупки произошла ошибка"});
            }
        }

    }
}
