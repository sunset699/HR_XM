using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CM
    {
        public int MakId { get; set; }
        public string MajorKindId { get; set; }
        public string MajorKindName { get; set; }
        public string MajorId { get; set; }
        public string MajorName { get; set; }
        public short TestAmount { get; set; }
    }
    public class CMK
    {
        [Key]
        public int MfkId { get; set; }
        public string MajorKindId { get; set; }
        public string MajorKindName { get; set; }
    }
}
