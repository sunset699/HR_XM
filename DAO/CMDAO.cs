using Dapper;
using Model;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DAO
{
    public class CMDAO : DBHelper
    {
        public IEnumerable<CM> QueryAll()
        {
            string sql = "SELECT * FROM [dbo].[CM]";
            using (IDbConnection db = new SqlConnection(@"Data Source=.;Initial Catalog=HR_DB;Integrated Security=True;Encrypt=False"))
            {
                db.Open();
                return db.Query<CM>(sql).ToList();
            }
        }

        public async Task<bool> DeleteCMByMakId(int makId)
        {
            string sql = "DELETE FROM [dbo].[CM] WHERE [MakId] = @makId";
            using (IDbConnection db = new SqlConnection(@"Data Source=.;Initial Catalog=HR_DB;Integrated Security=True;Encrypt=False"))
            {
                db.Open();
                int affectedRows = await db.ExecuteAsync(sql, new { makId });
                return affectedRows > 0;
            }
        }

        public async Task<List<CM>> AddCMAsync(string majorKindId, string majorKindName)
        {
            string sqlInsert = @"INSERT INTO [dbo].[CM] ([MajorKindId], [MajorKindName], [MajorId], [MajorName], [TestAmount]) 
                                VALUES (@majorKindId, @majorKindName, NULL, NULL, 0)";
            var parameters = new { majorKindId, majorKindName };

            using (IDbConnection db = new SqlConnection(@"Data Source=.;Initial Catalog=HR_DB;Integrated Security=True;Encrypt=False"))
            {
                db.Open();
                int affectedRows = await db.ExecuteAsync(sqlInsert, parameters);
                if (affectedRows > 0)
                {
                    string sqlSelect = @"SELECT * FROM [dbo].[CM] 
                                        WHERE [MajorKindId] = @majorKindId AND [MajorKindName] = @majorKindName";
                    var result = await db.QueryAsync<CM>(sqlSelect, parameters);
                    return result.ToList();
                }
                return new List<CM>();
            }
        }

        public async Task<List<CM>> AddCMAsyncTwo(string majorKindId, string majorKindName, string majorId, string majorName)
        {
            string sqlInsert = @"INSERT INTO [dbo].[CM] ([MajorKindId], [MajorKindName], [MajorId], [MajorName], [TestAmount]) 
                                VALUES (@majorKindId, @majorKindName, @majorId, @majorName, 0)";
            var parameters = new { majorKindId, majorKindName, majorId, majorName };

            using (IDbConnection db = new SqlConnection(@"Data Source=.;Initial Catalog=HR_DB;Integrated Security=True;Encrypt=False"))
            {
                db.Open();
                int affectedRows = await db.ExecuteAsync(sqlInsert, parameters);
                if (affectedRows > 0)
                {
                    string sqlSelect = @"SELECT * FROM [dbo].[CM] 
                                        WHERE [MajorKindId] = @majorKindId AND [MajorKindName] = @majorKindName 
                                        AND [MajorId] = @majorId AND [MajorName] = @majorName";
                    var result = await db.QueryAsync<CM>(sqlSelect, parameters);
                    return result.ToList();
                }
                return new List<CM>();
            }
        }
    }
}