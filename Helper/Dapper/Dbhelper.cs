using System;
using Dapper;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Helper.Dapper
{
    public class Dbhelper
    {
        // method to initialise sql connection 
        public static SqlConnection SqlConnection()
        {
            var conn = new SqlConnection(DbConn.ConnectionString);
            conn.Open();
            return conn;
        }

        // method to execute procedure which accept sql procedure as parameter and return dynamic     

        public async static Task<IEnumerable<T>> RunProc<T>(string sql, object param = null)
        {
            using (var conn = SqlConnection())
            {
                var data = await conn.QueryAsync<T>(sql, param, commandType: CommandType.StoredProcedure);
                return data;
            }
        }
        



    }
}
