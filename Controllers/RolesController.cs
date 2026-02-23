using IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Model;

namespace MNXM.Controllers
{
    public class RolesController : Controller
    {
        private readonly IRolesServices _rolesServices;
        private readonly ILogger<RolesController> _logger;
        private readonly IDistributedCache _distributedCache;
        public RolesController(IRolesServices rolesServices,ILogger<RolesController> logger,IDistributedCache distributedCache)
        {
            _rolesServices = rolesServices;
            _logger = logger;
            _distributedCache = distributedCache;
        }
        private const string RolesCacheKey = "Roles";
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("/api/Roles/GetRolesList")]
        public async Task<IActionResult> GetRolesAsync()
        {
            IEnumerable<Roles> roles;
            string cachedRolesString = await _distributedCache.GetStringAsync(RolesCacheKey);
            if (!string.IsNullOrEmpty(cachedRolesString))
            {
                _logger.LogInformation("从缓存中获取...");
                roles = System.Text.Json.JsonSerializer.Deserialize<List<Roles>>(cachedRolesString);
            }
            else
            {
                _logger.LogInformation("无缓存，从数据库中获取...");
                roles = await _rolesServices.GetRolesAsync();
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10)
                };
                var serializerOptions = new System.Text.Json.JsonSerializerOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                };
                //string rolesString = System.Text.Json.JsonSerializer.Serialize(roles);
                string rolesString = System.Text.Json.JsonSerializer.Serialize(roles, serializerOptions);
                await _distributedCache.SetStringAsync(RolesCacheKey, rolesString, options);
            }

            return Json(roles);
        }

        [HttpGet("/api/Roles/GetRole/{rolesId}")]
        public async Task<IActionResult> GetRoleByIdAsync(int rolesId)
        {
            var role = await _rolesServices.GetRoleByIdAsync(rolesId);
            if (role == null)
                return NotFound();

            return Json(role);
        }

        [HttpPost("/api/Roles/AddRole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] Roles role)
        {
            var result = await _rolesServices.AddRoleAsync(role);
            return Json(new { success = result });
        }

        [HttpPut("/api/Roles/UpdateRole")]
        public async Task<IActionResult> UpdateRoleAsync([FromBody] Roles role)
        {
            var result = await _rolesServices.UpdateRoleAsync(role);
            return Json(new { success = result });
        }

        [HttpDelete("/api/Roles/DeleteRole/{rolesId}")]
        public async Task<IActionResult> DeleteRoleAsync(int rolesId)
        {
            var result = await _rolesServices.DeleteRoleAsync(rolesId);
            return Json(new { success = result, rolesId });
        }

        [HttpGet("/api/Roles/GetGroupMenus")]
        public async Task<IActionResult> GetGroupMenusAsync()
        {
            var groupMenus = await _rolesServices.GetGroupMenusAsync();
            return Json(groupMenus);
        }

        [HttpGet("/api/Roles/GetJurisdictions")]
        public async Task<IActionResult> GetJurisdictionsAsync()
        {
            var jurisdictions = await _rolesServices.GetJurisdictionsAsync();
            return Json(jurisdictions);
        }

        [HttpGet("/api/Roles/GetRoleJurisdictions/{rolesId}")]
        public async Task<IActionResult> GetRoleJurisdictionsAsync(int rolesId)
        {
            var jurisdictionIds = await _rolesServices.GetRoleJurisdictionsAsync(rolesId);
            return Json(jurisdictionIds);
        }

        [HttpPost("/api/Roles/UpdateRoleJurisdictions/{rolesId}")]
        public async Task<IActionResult> UpdateRoleJurisdictionsAsync(int rolesId, [FromBody] List<int> jurisdictionIds)
        {
            var result = await _rolesServices.UpdateRoleJurisdictionsAsync(rolesId, jurisdictionIds);
            return Json(new { success = result });
        }
    }
}
