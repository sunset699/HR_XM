using System;

namespace Model
{
    public class InterviewViewModel : ER
    {
        // EI 表中的字段
        public int EinId { get; set; }
        public int InterviewAmount { get; set; }
        public string ImageDegree { get; set; }
        public string NativeLanguageDegree { get; set; }
        public string ForeignLanguageDegree { get; set; }
        public string ResponseSpeedDegree { get; set; }
        public string EQDegree { get; set; }
        public string IQDegree { get; set; }
        public string MultiQualityDegree { get; set; }
        public new string Register { get; set; } // EI.Register (面试人)
        public new string Checker { get; set; } // EI.Checker (筛选人)
        public new DateTime? RegistTime { get; set; } // EI.RegistTime (面试时间)
        public new DateTime? CheckTime { get; set; } // EI.CheckTime (筛选时间)
        public int ResumeId { get; set; }
        public string Result { get; set; }
        public string InterviewComment { get; set; }
        public string CheckComment { get; set; }
        public new int InterviewStatus { get; set; } // EI.InterviewStatus
        public new int CheckStatus { get; set; } // EI.CheckStatus
    }
}
