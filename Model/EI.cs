using System;

public class EI
{
    public int EinId { get; set; } // 主键，自动增长列
    public string HumanName { get; set; } // 姓名
    public int InterviewAmount { get; set; } // 面试次数
    public string HumanMajorKindId { get; set; } // 职位分类编号
    public string HumanMajorKindName { get; set; } // 职位分类名称
    public string HumanMajorId { get; set; } // 职位编号
    public string HumanMajorName { get; set; } // 职位名称
    public string ImageDegree { get; set; } // 形象等级
    public string NativeLanguageDegree { get; set; } // 口才等级
    public string ForeignLanguageDegree { get; set; } // 外语水平等级
    public string ResponseSpeedDegree { get; set; } // 应变能力
    public string EQDegree { get; set; } // EQ等级
    public string IQDegree { get; set; } // IQ_等级
    public string MultiQualityDegree { get; set; } // 综合素质
    public string Register { get; set; } // 面试人
    public string Checker { get; set; } // 筛选人
    public DateTime? RegistTime { get; set; } // 面试时间
    public DateTime? CheckTime { get; set; } // 筛选时间
    public int ResumeId { get; set; } // 简历编号
    public string Result { get; set; } // 面试结果
    public string InterviewComment { get; set; } // 面试评价
    public string CheckComment { get; set; } // 筛选评价
    public int InterviewStatus { get; set; } // 面试状态
    public int CheckStatus { get; set; } // 筛选状态
}