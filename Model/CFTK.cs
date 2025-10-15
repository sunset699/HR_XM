using System.ComponentModel.DataAnnotations;

namespace Model
{
    /// <summary>
    /// III级机构实体类（CFTK表）
    /// </summary>
    public class CFTK
    {
        public int FtkId { get; set; }

        public string FirstKindId { get; set; }

        public string? FirstKindName { get; set; }

        public string SecondKindId { get; set; }

        public string? SecondKindName { get; set; }

        public string ThirdKindId { get; set; }

        public string ThirdKindName { get; set; }

        public string? ThirdKindSaleId { get; set; }

        public string? ThirdKindIsRetail { get; set; }
    }

    public class Level1Option
    {
        public string FirstKindId { get; set; }
        public string FirstKindName { get; set; }
    }

    public class Level2Option
    {
        public string SecondKindId { get; set; }
        public string SecondKindName { get; set; }
    }
}