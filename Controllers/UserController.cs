using IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Model;

namespace HR.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserServices _userServices;
        private readonly ILogger<UserController> _logger;
        private readonly IMemoryCache _memoryCache;

        private const string UsersCacheKey = "Users";
        private const string RolesCacheKey = "Roles";
        public UserController(IUserServices userServices,ILogger<UserController> logger,IMemoryCache memoryCache)
        {
            _userServices = userServices;
            _logger = logger;
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("api/User/GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            _logger.LogInformation("从缓存中获取...");

            var users = await _memoryCache.GetOrCreateAsync(UsersCacheKey, async entry =>
            {
                _logger.LogInformation("无缓存，从数据库中获取...");
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                return await _userServices.GetUsersAsync();
            });

            _logger.LogInformation("成功获取用户列表。");
            return Ok(users);
        }

        [HttpGet("api/User/GetRoles")]
        public async Task<IActionResult> GetRoles()
        {
            _logger.LogInformation("从缓存中获取...");

            var roles = await _memoryCache.GetOrCreateAsync(RolesCacheKey, async entry =>
            {
                _logger.LogInformation("无缓存，从数据库中获取...");
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                return await _userServices.GetRolesAsync();
            });

            _logger.LogInformation("成功获取角色列表。");
            return Ok(roles);
        }

        [HttpPost("api/User/AddUser")]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            var result = await _userServices.AddUserAsync(user);
            return Ok(new { success = result });
        }

        [HttpPut("api/User/UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] User user)
        {
            var result = await _userServices.UpdateUserAsync(user);
            return Ok(new { success = result });
        }

        [HttpDelete("api/User/DeleteUser/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var result = await _userServices.DeleteUserAsync(userId);
            return Ok(new { success = result });
        }

    }
}
