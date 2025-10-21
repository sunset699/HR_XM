using DAO;
using Dapper;
using IServices;
using Microsoft.AspNetCore.Mvc;
using Model;
using System.Text.Json;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using System.Text;

namespace MNXM.Controllers
{
    public class MCController : Controller
    {
        private readonly IMCServices _mcServices;
        private readonly IHFService _hfService;

        public MCController(IMCServices mcServices, IHFService hfService)
        {
            _mcServices = mcServices;
            _hfService = hfService;
        }

        public IActionResult Index() => View();  // 调动登记
        public IActionResult Index2() => View(); // 调动复核
        public IActionResult Index3() => View(); // 调动查询

        // [调动登记] 获取所有可调动的人力资源档案
        [HttpPost]
        public async Task<IActionResult> GetHumanFilesForTransfer([FromBody] JsonElement searchModel)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = new StringBuilder("SELECT * FROM HF WHERE  CheckStatus =1");
                    var parameters = new DynamicParameters();

                    if (searchModel.TryGetProperty("organization", out var org) && org.ValueKind == JsonValueKind.Array && org.GetArrayLength() > 0)
                    {
                        var orgIds = org.EnumerateArray().Select(e => e.GetString()).ToList();
                        if (orgIds.Count > 0 && !string.IsNullOrEmpty(orgIds[0])) { sql.Append(" AND FirstKindId = @FirstKindId"); parameters.Add("FirstKindId", orgIds[0]); }
                        if (orgIds.Count > 1 && !string.IsNullOrEmpty(orgIds[1])) { sql.Append(" AND SecondKindId = @SecondKindId"); parameters.Add("SecondKindId", orgIds[1]); }
                        if (orgIds.Count > 2 && !string.IsNullOrEmpty(orgIds[2])) { sql.Append(" AND ThirdKindId = @ThirdKindId"); parameters.Add("ThirdKindId", orgIds[2]); }
                    }
                    if (searchModel.TryGetProperty("humanMajorKindId", out var majorKind) && majorKind.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(majorKind.GetString()))
                    {
                        sql.Append(" AND HumanMajorKindId = @HumanMajorKindId");
                        parameters.Add("HumanMajorKindId", majorKind.GetString());
                    }
                    if (searchModel.TryGetProperty("humanMajorId", out var major) && major.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(major.GetString()))
                    {
                        sql.Append(" AND HumanMajorId = @HumanMajorId");
                        parameters.Add("HumanMajorId", major.GetString());
                    }

                    var employees = await connection.QueryAsync<HF>(sql.ToString(), parameters);
                    return Json(new { success = true, data = employees });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "查询档案失败: " + ex.Message });
            }
        }

        // [调动登记] 提交调动申请
        [HttpPost]
        public async Task<IActionResult> RegisterTransfer([FromBody] MC mc)
        {
            try
            {
                var (success, message) = await _mcServices.AddMCAsync(mc);
                return Json(new { success, message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "服务器错误: " + ex.Message });
            }
        }

        // [调动复核] 获取待复核列表
        [HttpGet]
        public async Task<IActionResult> GetPendingTransfers()
        {
            try
            {
                var data = await _mcServices.GetPendingMCsAsync();
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "获取待复核列表失败: " + ex.Message });
            }
        }

        // [调动复核/查询] 获取单个调动记录详情
        [HttpGet]
        public async Task<IActionResult> GetTransferDetails(int id)
        {
            try
            {
                var data = await _mcServices.GetMCByIdAsync(id);
                if (data == null) return Json(new { success = false, message = "未找到记录" });
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "获取详情失败: " + ex.Message });
            }
        }

        // [调动复核] 提交复核结果
        [HttpPost]
        public async Task<IActionResult> SubmitReview([FromBody] JsonElement payload)
        {
            try
            {
                var mchId = payload.GetProperty("mchId").GetInt32();
                var checker = payload.GetProperty("checker").GetString();
                var checkReason = payload.GetProperty("checkReason").GetString();
                var checkStatus = payload.GetProperty("checkStatus").GetInt16();

                var (success, message) = await _mcServices.ReviewMCAsync(mchId, checker, checkReason, checkStatus);
                return Json(new { success, message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "服务器错误: " + ex.Message });
            }
        }

        // [调动查询] 根据条件查询
        [HttpPost]
        // 修正 1: 方法名从 SearchTransfers 改为 SearchMCs，与前端调用保持一致
        public async Task<IActionResult> SearchMCs([FromBody] JsonElement searchModel)
        {
            try
            {
                var result = await _mcServices.SearchMCsAsync(searchModel);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "查询失败: " + ex.Message });
            }
        }

        #region Dropdown Options Helpers
        [HttpGet]
        public async Task<IActionResult> GetFirstKindOptions()
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT FirstKindId AS value, FirstKindName AS label FROM CFFK";
                    var data = await connection.QueryAsync(sql);
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                // 修正 2: 返回标准JSON错误对象
                return StatusCode(500, new { success = false, message = "获取I级机构失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSecondKindOptions(string firstKindId)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT SecondKindId AS value, SecondKindName AS label FROM CFSK WHERE FirstKindId = @FirstKindId";
                    var data = await connection.QueryAsync(sql, new { FirstKindId = firstKindId });
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                // 修正 2: 返回标准JSON错误对象
                return StatusCode(500, new { success = false, message = "获取II级机构失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetThirdKindOptions(string secondKindId)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT ThirdKindId AS value, ThirdKindName AS label FROM CFTK WHERE SecondKindId = @SecondKindId";
                    var data = await connection.QueryAsync(sql, new { SecondKindId = secondKindId });
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                // 修正 2: 返回标准JSON错误对象
                return StatusCode(500, new { success = false, message = "获取III级机构失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMajorKindOptions()
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT MajorKindId AS value, MajorKindName AS label FROM CMK";
                    var data = await connection.QueryAsync(sql);
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                // 修正 2: 返回标准JSON错误对象
                return StatusCode(500, new { success = false, message = "获取职位分类失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMajorOptions(string majorKindId)
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT MajorId AS value, MajorName AS label FROM CM WHERE MajorKindId = @MajorKindId";
                    var data = await connection.QueryAsync(sql, new { MajorKindId = majorKindId });
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                // 修正 2: 返回标准JSON错误对象
                return StatusCode(500, new { success = false, message = "获取职位名称失败: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryStandards()
        {
            try
            {
                using (var connection = DBHelper.SqlConnection())
                {
                    var sql = "SELECT StandardId AS standardId, StandardName AS standardName, SalarySum AS salarySum FROM SS WHERE CheckStatus = 1";
                    var data = await connection.QueryAsync(sql);
                    return Json(data);
                }
            }
            catch (Exception ex)
            {
                // 修正 2: 返回标准JSON错误对象
                return StatusCode(500, new { success = false, message = "获取薪酬标准失败: " + ex.Message });
            }
        }
        #endregion
    }
}

