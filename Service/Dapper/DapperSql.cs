using Dapper;
using System.Data;
using static Dapper.SqlMapper;
using System.Data.SqlClient;
using chc_pharma_API.Common;
using chc_pharma_API.IService.IDapper;

namespace chc_pharma_API.Service.Dapper
{
    public class DapperSql : IDapperSqlService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        string Connection = string.Empty;

        public DapperSql(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            Connection = GetConnectionString();
        }

        #region GetConnection String
        public string GetConnectionString()
        {
            var host = _httpContextAccessor.HttpContext?.Request.Host.Host ?? "";
            return CommonFunctions.GetConnectionString("ecom");
        }
        #endregion

        public async Task<int> Execute(string sql, object parameters = null, string connectionString = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                return await dbConnection.ExecuteAsync(sql, parameters);
            }
        }


        public async Task<int> ExecuteAndGetId(string sql, object parameters = null, string connectionString = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                // Open the connection
                dbConnection.Open();

                // Combine the insert statement with the query for the identitybuilder.Services.AddScoped<IDapperSqlService, DapperSql>();
                var query = $"{sql}; SELECT CAST(SCOPE_IDENTITY() as int);";

                // Execute the combined query and retrieve the newly inserted ID
                var newId = await dbConnection.ExecuteScalarAsync<int>(query, parameters);

                return newId;
            }
        }

        public async Task<int> Rollbackfun()
        {
            using (IDbConnection dbConnection = new SqlConnection(Connection))
            {                
                dbConnection.BeginTransaction().Rollback();
                return 1;
            }
        }


        public async Task<IEnumerable<T>> SelectQuery<T>(string sql, object parameters = null, string connectionString = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                return await dbConnection.QueryAsync<T>(sql, parameters);
            }
        }
        public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>>> SelectQuery<T1, T2>(string sql, object parameters = null, string connectionString = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                using (var result = await dbConnection.QueryMultipleAsync(sql, parameters))
                {
                    var result1 = await result.ReadAsync<T1>();
                    var result2 = await result.ReadAsync<T2>();
                    return Tuple.Create(result1, result2);
                }
            }
        }
        //SelectQuery<T1, T2, T3>
        public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>> SelectQuery<T1, T2, T3>(string sql, object parameters = null, string connectionString = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                using (var result = await dbConnection.QueryMultipleAsync(sql, parameters))
                {
                    var result1 = await result.ReadAsync<T1>();
                    var result2 = await result.ReadAsync<T2>();
                    var result3 = await result.ReadAsync<T3>();
                    return Tuple.Create(result1, result2, result3);
                }
            }
        }

        public async Task<( T1 TotalCount, IEnumerable<T2> Data)> SelectQueryWithCount<T1, T2>(string sql, object parameters, string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            using var result = await connection.QueryMultipleAsync(sql, parameters);

            // Read the total count (ensure this matches the order in the query)
            var totalCount = await result.ReadSingleOrDefaultAsync<T1>();

            // Read the paginated data
            var data = await result.ReadAsync<T2>();

            return (totalCount, data);
        }

        //public async Task<Tuple<long, IEnumerable<dynamic>>> SelectQueryWithCount<T1, T2>(string sql, object parameters = null, string connectionString = null)
        //{
        //    using (IDbConnection dbConnection = new SqlConnection(connectionString))
        //    {
        //        using (var result = await dbConnection.QueryMultipleAsync(sql, parameters))
        //        {
        //            var TotalCount = (long)result.Read<dynamic>().SingleOrDefault();
        //            var dataList = result.Read<dynamic>();
        //            return Tuple.Create(TotalCount, dataList);
        //        }
        //    }
        //}

        public async Task<Tuple<long, IEnumerable<dynamic>>> ExecuteProcedureWithCount<T1, T2>
            (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                using (var result = await dbConnection.QueryMultipleAsync(ProcedureName, parameters, commandType: commandType))
                {
                    var totalCount = result.Read<long>().SingleOrDefault();
                    var dataList = result.Read<dynamic>();
                    return Tuple.Create(totalCount, dataList);
                }
            }
        }

        public async Task<IEnumerable<T>> ExecuteProcedure<T>
           (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                return await dbConnection.QueryAsync<T>(ProcedureName, parameters, commandType: commandType);
            }
        }

        public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>>> ExecuteProcedure<T1, T2>
            (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                using (var result = await dbConnection.QueryMultipleAsync(ProcedureName, parameters, commandType: commandType))
                {
                    var result1 = result.Read<T1>();
                    var result2 = result.Read<T2>();
                    return Tuple.Create(result1, result2);
                }
            }
        }

        public async Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>> ExecuteProcedure<T1, T2, T3>
            (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                using (var result = await dbConnection.QueryMultipleAsync(ProcedureName, parameters, commandType: commandType))
                {
                    var result1 = result.Read<T1>();
                    var result2 = result.Read<T2>();
                    var result3 = result.Read<T3>();
                    return Tuple.Create(result1, result2, result3);
                }
            }
        }


        public async Task<T> QuerySingle<T>(string sql, object parameters = null, string connectionString = null)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                return await connection.QuerySingleAsync<T>(sql, parameters);
            }
        }

     
    }
}
