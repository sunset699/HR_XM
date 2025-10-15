using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CFSK
    {
        public int FskId { get; set; }

        public int FirstKindId { get; set; }

        public string FirstKindName { get; set; }

        public string SecondKindId { get; set; }

        public string SecondKindName { get; set; }

        public string? SecondSalaryId { get; set; }

        public string? SecondSaleId { get; set; }
    }
}
