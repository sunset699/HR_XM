using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ER
    {
        public int ResId { get; set; }
        public string HumanName { get; set; }
        public string EngageType { get; set; }
        public string HumanAddress { get; set; }
        public string HumanPostcode { get; set; }
        public string HumanMajorKindId { get; set; }
        public string HumanMajorKindName { get; set; }
        public string HumanMajorId { get; set; }
        public string HumanMajorName { get; set; }
        public string HumanTelephone { get; set; }
        public string HumanHomephone { get; set; }
        public string HumanMobilephone { get; set; }
        public string HumanEmail { get; set; }
        public string HumanHobby { get; set; }
        public string HumanSpeciality { get; set; }
        public string HumanSex { get; set; }
        public string HumanReligion { get; set; }
        public string HumanParty { get; set; }
        public string HumanNationality { get; set; }
        public string HumanRace { get; set; }
        public DateTime HumanBirthday { get; set; }
        public short HumanAge { get; set; }
        public string HumanEducatedDegree { get; set; }
        public short HumanEducatedYears { get; set; }
        public string HumanEducatedMajor { get; set; }
        public string HumanCollege { get; set; }
        public string HumanIdcard { get; set; }
        public string HumanBirthplace { get; set; }
        public string DemandSalaryStandard { get; set; }
        public string HumanHistoryRecords { get; set; }
        public string Remark { get; set; }
        public string Recomandation { get; set; }
        public string HumanPicture { get; set; }
        public string AttachmentName { get; set; }
        public short CheckStatus { get; set; }
        public string Register { get; set; }
        public DateTime RegistTime { get; set; }
        public string Checker { get; set; }
        public DateTime CheckTime { get; set; }
        public short InterviewStatus { get; set; }
        public float TotalPoints { get; set; }
        public short TestAmount { get; set; }
        public string TestChecker { get; set; }
        public DateTime TestCheckTime { get; set; }
        public string PassRegister { get; set; }
        public DateTime PassRegistTime { get; set; }
        public string PassChecker { get; set; }
        public DateTime PassCheckTime { get; set; }
        public short PassCheckStatus { get; set; }
        public string PassCheckComment { get; set; }
        public string PassPassComment { get; set; }
    }
}
