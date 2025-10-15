using System;

namespace Model
{
    public class EMR
    {
        public int MreId { get; set; }

        public string FirstKindId { get; set; }
        public string FirstKindName { get; set; }
        public string SecondKindId { get; set; }
        public string SecondKindName { get; set; }
        public string ThirdKindId { get; set; }
        public string ThirdKindName { get; set; }

        public string MajorKindName { get; set; }
        public string MajorId { get; set; }
        public string MajorName { get; set; }
        public int HumanAmount { get; set; }
        public string EngageType { get; set; }
        public DateTime Deadline { get; set; }
        public string Register { get; set; }
        public string Change { get; set; }
        public DateTime? RegistTime { get; set; }
        public DateTime? ChangeTime { get; set; }
        public string MajorDescribe { get; set; }
        public string EngageRequired { get; set; }
    }
}

