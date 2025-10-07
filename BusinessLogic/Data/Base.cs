using BusinessLogic.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Data
{
    public class Base : IBase
    {
        private readonly string _connectionString;

        public Base()
        {
            _connectionString = "Data Source=AMBDHICTPC\\SQLEXPRESS;Initial Catalog=dbSample;Integrated Security=True;TrustServerCertificate=True";
        }

        public T? QuerySingle<T>(string sql, object? parameters = null)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            return connection.QuerySingleOrDefault<T>(sql, parameters);
        }

        public async Task<IEnumerable<T>> QueryListAsync<T>(string sql, object? parameters = null)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            return await connection.QueryAsync<T>(sql, parameters);
        }
    }
}
