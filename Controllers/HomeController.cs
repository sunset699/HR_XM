using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using IServices;
using Model;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace HR.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserServices _userService;
        private readonly IMenuService _menuService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IUserServices userService, IMenuService menuService, ILogger<HomeController> logger)
        {
            _userService = userService;
            _menuService = menuService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var userJson = HttpContext.Session.GetString("CurrentUser");

            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToAction("Login", "Home");
            }

            var user = JsonConvert.DeserializeObject<User>(userJson);
            ViewBag.CurrentUser = user;

            try
            {
                var menuData = await _menuService.GetMenuForRoleAsync(user.RolesID);
                ViewBag.MenuData = menuData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "为用户 {UserName} 获取菜单时发生错误。", user.UName);
                ViewBag.MenuData = new List<MenuView>();
            }
            // --- 结束新增逻辑 ---

            return View();
        }

        // GET: /Home/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Home/Login
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = await _userService.LoginAsync(model.UserName, model.UserPassword);

                    if (user != null)
                    {
                        var userJson = JsonConvert.SerializeObject(user);
                        HttpContext.Session.SetString("CurrentUser", userJson);
                        return Json(new { success = true, message = "登录成功" });
                    }
                    else
                    {
                        return Json(new { success = false, message = "用户名或密码错误" });
                    }
                }

                return Json(new { success = false, message = "数据格式不正确" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户 {UserName} 登录时发生错误。", model.UserName);
                return StatusCode(500, new { success = false, message = "服务器内部错误，请稍后再试。" });
            }
        }

        // GET: /Home/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home");
        }
    }
}

