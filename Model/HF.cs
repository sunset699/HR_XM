using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{
    public class HF
    {
        [Key]
        public int HufId { get; set; }

        public string HumanId { get; set; }

        public string FirstKindId { get; set; }

        public string FirstKindName { get; set; }

        public string SecondKindId { get; set; }

        public string SecondKindName { get; set; }

        public string ThirdKindId { get; set; }

        public string ThirdKindName { get; set; }

        [Required(ErrorMessage = "姓名为必填项")]
        public string HumanName { get; set; }

        public string HumanAddress { get; set; }

        public string HumanPostcode { get; set; }

        public string HumanProDesignation { get; set; }

        public string HumanMajorKindId { get; set; }

        public string HumanMajorKindName { get; set; }

        public string HumanMajorId { get; set; }

        public string HumanMajorName { get; set; } // Corrected typo from HunmaMajorName

        public string HumanTelephone { get; set; }

        public string HumanMobilephone { get; set; }

        public string HumanBank { get; set; }

        public string HumanAccount { get; set; }

        public string HumanQQ { get; set; }

        [EmailAddress(ErrorMessage = "请输入有效的Email地址")]
        public string HumanEmail { get; set; }

        public string HumanHobby { get; set; }

        public string HumanSpeciality { get; set; }

        public string HumanSex { get; set; }

        public string HumanReligion { get; set; }

        public string HumanParty { get; set; }

        public string HumanNationality { get; set; }

        public string HumanRace { get; set; }

        public DateTime? HumanBirthday { get; set; }

        public string HumanBirthplace { get; set; }

        public short? HumanAge { get; set; }

        public string HumanEducatedDegree { get; set; }

        public short? HumanEducatedYears { get; set; }

        public string HumanEducatedMajor { get; set; }

        public string HumanSocietySecurityId { get; set; }

        [Required(ErrorMessage = "身份证号为必填项")]
        public string HumanIdCard { get; set; }

        public string Remark { get; set; }

        public string SalaryStandardId { get; set; }

        public string SalaryStandardName { get; set; }

        [Column(TypeName = "money")]
        public decimal? SalarySum { get; set; }

        [Column(TypeName = "money")]
        public decimal? DemandSalaraySum { get; set; }

        [Column(TypeName = "money")]
        public decimal? PaidSalarySum { get; set; }

        public decimal? MajorChangeAmount { get; set; }
        public decimal? BonusAmount { get; set; }
        public decimal? TrainingAmount { get; set; }
        public decimal? FileChangAmount { get; set; }

        public string HumanHistroyRecords { get; set; }

        public string HumanFamilyMembership { get; set; }

        public string HumanPicture { get; set; }

        public string AttachmentName { get; set; }

        public short? CheckStatus { get; set; }

        public string Register { get; set; }

        //复核人
        public string Checker { get; set; }

        public string Changer { get; set; }

        public DateTime? RegistTime { get; set; }

        //复核时间
        public DateTime? CheckTime { get; set; }

        public DateTime? ChangeTime { get; set; }

        public DateTime? LastlyChangeTime { get; set; }

        public DateTime? DeleteTime { get; set; }

        public DateTime? RecoveryTime { get; set; }

        //档案状态
        public string? HumanFileStatus { get; set; }
    }
}

