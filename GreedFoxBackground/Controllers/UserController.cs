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
    public class UserController : Controller
    {
        private readonly AppDataContext _context;
        public UserController(AppDataContext context)
        {
            _context = context;
        }

        [HttpPost("signUp")]
        public async Task <IActionResult> SignUp([FromBody] NewUserRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedUser = await _context.UserDatalogs.Where(x => x.Login == request.Login).FirstOrDefaultAsync();
                if(existedUser != null)
                {
                    return BadRequest(new {message = "Пользователь с таким логином уже существует!"});
                }
                var datalog = new Datalogs()
                {
                    Login = request.Login,
                    Password = request.Password//Хеширование
                };
                await _context.UserDatalogs.AddAsync(datalog);
                await _context.SaveChangesAsync();

                var newuser = new User()
                {
                  Name = request.Name,
                  SecondName = request.SecondName,
                  Patronymic = request.Patronymic,
                  DateBirth = request.DateBirth,
                  DateRegistration = DateTime.UtcNow,
                  DatalogsId = datalog.Id,
                  RoleId = 3,
                  StatusUserId = 2,
                  AdultRateId =  request.AdultId
                };
                await _context.Users.AddAsync(newuser);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return StatusCode(200, new { message = "Успешная регистрация" });
            }
            catch
            {
                await transaction.RollbackAsync();
                return BadRequest(new {message = "Ошибка при регистрации"});
            }
        }

        [HttpPost("signIn")]
        public async Task<ActionResult<UserDTO?>> LoginIn([FromBody] SignInRequestDTO request)
        {
            try
            {
                var searchedUser = await (from u in _context.Users 
                                        join
                                        r in _context.Roles on u.RoleId equals r.Id
                                        join 
                                        d in _context.UserDatalogs on u.DatalogsId equals d.Id
                                        join 
                                        a in _context.AdultRates on u.AdultRateId equals a.Id
                                        join
                                        s in _context.StatusesUsers on u.StatusUserId equals s.Id 
                                        where d.Login == request.Login && d.Password == request.Password select new UserDTO()
                                        {
                                            Id = u.Id,
                                            Name = u.Name,
                                            SecondName = u.SecondName,
                                            Patronymic = u.Patronymic,

                                            RoleId = u.RoleId,
                                            DateBirth = u.DateBirth,
                                            DatalogsId = u.DatalogsId,
                                            DateRegistration = u.DateRegistration,
                                            StatusUserId = u.StatusUserId,
                                            AdultRateId = u.AdultRateId,

                                            RoleName = r.Name,
                                            StatusUserName = s.Name,
                                            AdultRateName = a.Name,
                                            LoginName = d.Login
                                        }).FirstOrDefaultAsync();
                if(searchedUser == null)
                {
                    return BadRequest();
                }
                return Ok(searchedUser);
            }
            catch
            {
                return BadRequest();
            }
        }
        [HttpGet("getUsers")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAllUsers()
        {
            try
            {
                var usersList = await (from u in _context.Users
                                       join
                                       r in _context.Roles on u.RoleId equals r.Id
                                       join
                                       s in _context.StatusesUsers on u.StatusUserId equals s.Id
                                       join
                                       a in _context.AdultRates on u.AdultRateId equals a.Id
                                       select new UserDTO()
                                       {
                                           Id = u.Id,
                                           Name = u.Name,
                                           SecondName = u.SecondName,
                                           Patronymic = u.Patronymic,

                                           RoleId = u.RoleId,
                                           DateBirth = u.DateBirth,
                                           DatalogsId = u.DatalogsId,
                                           DateRegistration = u.DateRegistration,
                                           StatusUserId = u.StatusUserId,
                                           AdultRateId = u.AdultRateId,
                                           RoleName = r.Name,
                                           StatusUserName = s.Name,
                                           AdultRateName = a.Name,

                                       }).ToListAsync();
                return usersList;
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpPost("makeOrder")]
        public async Task<IActionResult> MakeOrderToRoom([FromBody] NewOrderRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedOrder = await _context.Orders.Where(x => x.UserId == request.UserId && x.RoomId == request.RoomId).FirstOrDefaultAsync();
                if (existedOrder != null) 
                {
                    return BadRequest(new {message = "Вы уже создали заявку на эту комнату."});
                }
                var newOrder = new Order()
                {
                    RoomId = request.RoomId,
                    UserId = request.UserId,
                    StatusOrderId = 1,
                    DateMaded = DateTime.UtcNow,
                    DateChanged = DateTime.UtcNow,
                    Description = ""
                };
                await _context.Orders.AddAsync(newOrder);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200, new { message = "Заявка создана." });
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("changeStatus")]
        public async Task<IActionResult> ChangeOrderStatus(ChangeOrderRequestDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existedOrder = await _context.Orders.Where(x => x.UserId == request.UserId && x.RoomId == request.RoomId).FirstOrDefaultAsync();
                if (existedOrder == null)
                {
                    return BadRequest(new { message = "Заявка не найдена." });
                }

                existedOrder.DateChanged = DateTime.UtcNow;
                existedOrder.StatusOrderId = request.StatusId;
                existedOrder.Description = request.Description;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return StatusCode(200, new { message = "Статус изменен" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex.Message);
            }
        }

    }
}
