using Microsoft.AspNetCore.Mvc;
using IServices;
using System.Text;
using Newtonsoft.Json;
using Model;

namespace MNXM.Controllers
{
    public class CMController : Controller
    {
        private readonly ICMServices _cmServices;

        public CMController(ICMServices cmServices)
        {
            _cmServices = cmServices;
        }
        //职称设置
        public IActionResult Index()
        {
            return View();
        }
        //职位分类设置
        public IActionResult Index2()
        {
            return View();
        }
        //职位设置
        public IActionResult Index3()
        {
            return View();
        }
        [Route("api/[controller]")]
        [HttpGet]
        //查询
        public async Task<IActionResult> GetCMs()
        {
            var cms = await _cmServices.GetCMsAsync();
            return Content(JsonConvert.SerializeObject(cms), "application/json", Encoding.UTF8);
        }
        [HttpDelete]
        [Route("api/[controller]/Delete/{makId}")]
        //删除
        public async Task<IActionResult> DeleteCM(int makId)
        {
            var isSuccess = await _cmServices.DeleteCMAsync(makId);
            if (isSuccess)
            {
                return Ok(new { success = true, message = "删除成功" });
            }
            return BadRequest(new { success = false, message = "删除失败" });
        }
        [HttpPost]
        [Route("api/[controller]/Add")]
        //添加
        public async Task<IActionResult> AddCM([FromBody] CM data)
        {
            List<CM> result = await _cmServices.AddCMAsync(data.MajorKindId, data.MajorKindName);
            if (result.Count > 0)
            {
                return Ok(new { success = true, message = "添加成功", data = result });
            }
            return BadRequest(new { success = false, message = "添加失败" });
        }
        [HttpPost]
        [Route("api/[controller]/AddTwo")]
        //职位设置添加
        public async Task<IActionResult> AddCMTwo([FromBody] CM data)
        {
            List<CM> result = await _cmServices.AddCMAsyncTwo(data.MajorKindId, data.MajorKindName,data.MajorId,data.MajorName);
            if (result.Count > 0)
            {
                return Ok(new { success = true, message = "添加成功", data = result });
            }
            return BadRequest(new { success = false, message = "添加失败" });
        }
    }
}
