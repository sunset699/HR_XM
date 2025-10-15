using System;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class MC
    {
        [Key]
        public int MchId { get; set; }

        // 修正：移除了在数据库中不存在的 HufId 属性，保持模型与数据库结构一致

        // 原信息
        public string FirstKindId { get; set; }
        public string FirstKindName { get; set; }
        public string SecondKindId { get; set; }
        public string SecondKindName { get; set; }
        public string ThirdKindId { get; set; }
        public string ThirdKindName { get; set; }
        public string MajorKindId { get; set; }
        public string MajorKindName { get; set; }
        public string MajorId { get; set; }
        public string MajorName { get; set; }
        public string SalaryStandardId { get; set; }
        public string SalaryStandardName { get; set; }
        public decimal? SalarySum { get; set; }

        // 新信息
        public string NewFirstKindId { get; set; }
        public string NewFirstKindName { get; set; }
        public string NewSecondKindId { get; set; }
        public string NewSecondKindName { get; set; }
        public string NewThirdKindId { get; set; }
        public string NewThirdKindName { get; set; }
        public string NewMajorKindId { get; set; }
        public string NewMajorKindName { get; set; }
        public string NewMajorId { get; set; }
        public string NewMajorName { get; set; }
        public string NewSalaryStandardId { get; set; }
        public string NewSalaryStandardName { get; set; }
        public decimal? NewSalarySum { get; set; }

        // 员工及调动信息
        public string HumanId { get; set; }
        public string HumanName { get; set; }
        public string ChangeReason { get; set; }
        public string CheckReason { get; set; }

        // 状态与人员
        public string Register { get; set; }
        public string Checker { get; set; }
        public short CheckStatus { get; set; } // 0-待复核, 1-通过, 2-不通过

        // 时间
        public DateTime? RegistTime { get; set; }
        public DateTime? CheckTime { get; set; }
    }
}


