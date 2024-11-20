using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace chc_pharma_API.Service.Dapper
{
    public class DapperSqlConnection
    {
        private readonly string connectionString;
        public DapperSqlConnection(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public IEnumerable<T> Query<T>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                return dbConnection.Query<T>(sql, parameters);
            }
        }
        public IEnumerable<T> SelectQuery<T>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();
                return dbConnection.Query<T>(sql, parameters);
                dbConnection.Close();
            }
        }

        public int Execute(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();
                return dbConnection.Execute(sql, parameters);
            }
        }

        public int InsertQuery(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();
                return dbConnection.Execute(sql, parameters);
            }
        }
        public T QuerySingleOrDefault<T>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();
                return dbConnection.QuerySingleOrDefault<T>(sql, parameters);
            }
        }
        public T QuerySingle<T>(string sql, object parameters = null)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                return connection.Query<T>(sql, parameters).SingleOrDefault();
            }
        }
        public Tuple<IEnumerable<T1>, IEnumerable<T2>> QueryMultiple<T1, T2>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();

                using (var result = dbConnection.QueryMultiple(sql, parameters))
                {
                    var resultSet1 = result.Read<T1>();
                    var resultSet2 = result.Read<T2>();

                    return Tuple.Create(resultSet1, resultSet2);
                }
            }
        }


        public Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>> QueryMultiple1<T1, T2, T3>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();

                using (var result = dbConnection.QueryMultiple(sql, parameters))
                {
                    var resultSet1 = result.Read<T1>();
                    var resultSet2 = result.Read<T2>();
                    var resultSet3 = result.Read<T3>();
                    return Tuple.Create(resultSet1, resultSet2, resultSet3);
                }
            }
        }


        public Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>> QueryMultiple<T1, T2, T3>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();

                using (var result = dbConnection.QueryMultiple(sql, parameters))
                {
                    var resultTypes = new Type[] { typeof(T1), typeof(T2), typeof(T3), /* Additional types */ };
                    var resultSetList = new List<IEnumerable<object>>();

                    foreach (var type in resultTypes)
                    {
                        var method = typeof(SqlMapper.GridReader).GetMethod("Read", new Type[] { }).MakeGenericMethod(type);
                        var resultSet = method.Invoke(result, null) as IEnumerable<object>;
                        resultSetList.Add(resultSet);
                    }

                    var tupleType = typeof(Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>);
                    var createMethod = tupleType.GetMethod("Create", resultSetList.Select(r => r.GetType()).ToArray());

                    var tuple = createMethod.Invoke(null, resultSetList.ToArray()) as Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>;
                    return tuple;
                }
            }
        }




        public async Task ExecuteStoredProcedureAsync(string storedProcedureName, List<DbParameters_NEW> parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();
                var dynamicParameters = new DynamicParameters();

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        dynamicParameters.Add(
                            param.ParameterName,
                            param.Value,
                            param.SqlDbType

                        );
                    }
                }

                await dbConnection.ExecuteAsync(
                    storedProcedureName,
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }



        public IEnumerable<T> ExecuteStoredProcedure<T>(string storedProcedureName, DynamicParameters parameters)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();
                return dbConnection.Query<T>(storedProcedureName, parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>> ExecuteStoredProcedureMultiple<T1, T2, T3>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();

                using (var result = dbConnection.QueryMultiple(sql, parameters))
                {
                    var resultSet1 = result.Read<T1>();
                    var resultSet2 = result.Read<T2>();
                    var resultSet3 = result.Read<T3>();
                    // Additional result sets...

                    return Tuple.Create(resultSet1, resultSet2, resultSet3);
                }
            }
        }
        public Tuple<IEnumerable<T1>, IEnumerable<T2>> ExecuteStoredProcedureMultiple2<T1, T2>(string sql, object parameters = null)
        {
            using (IDbConnection dbConnection = new SqlConnection(connectionString))
            {
                dbConnection.Open();

                using (var result = dbConnection.QueryMultiple(sql, parameters))
                {
                    var resultSet1 = result.Read<T1>();
                    var resultSet2 = result.Read<T2>();

                    // Additional result sets...

                    return Tuple.Create(resultSet1, resultSet2);
                }
            }
        }



        //public SqlMapper.GridReader ExecuteStoredProcedureMultiple(string sql, object parameters = null)
        //{
        //    using (IDbConnection dbConnection = new SqlConnection(connectionString))
        //    {
        //        dbConnection.Open();

        //        var result = dbConnection.QueryMultiple(sql, parameters);

        //        return result;

        //    }
        //}


    }
    public class DbParameters
    {
        public string ParameterName { get; set; }
        public object Value { get; set; }
        public DbType DbType { get; set; }
        public ParameterDirection Direction { get; set; }
        public int Size { get; set; }
    }
    public class DbParameters_NEW
    {
        public string ParameterName { get; set; }
        public object Value { get; set; }
        public DbType SqlDbType { get; set; }

    }
}

