using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAO
{
    public class CFFKDAO : DBHelper
    {
        public int AddCFFK(CFFK c)
        {
            string sql = $"insert into CFFK values('{c.FirstKindId}','{c.FirstKindName}','{c.FirstKindSalaryId}','{c.FirstKindSaleId}')";
            return CUD(sql);
        }
        public int UpdateCFFK(int ffkId, string firstKindId, string firstKindName, string firstKindSalaryId, string firstKindSaleId)
        {
            string sql = $"update CFFK set FirstKindId='{firstKindId}',FirstKindName='{firstKindName}',FirstKindSalaryId='{firstKindSalaryId}',FirstKindSaleId='{firstKindSaleId}' where FfkId={ffkId}";
            return CUD(sql);
        }
        public int DeleteCFFK(int ffkId)
        {
            string sql = $"delete from CFFK where FfkId={ffkId}";
            return CUD(sql);
        }
        public DataTable GetAllCFFK()
        {
            string sql = "select * from CFFK";
            return Select(sql);
        }
    }
}
