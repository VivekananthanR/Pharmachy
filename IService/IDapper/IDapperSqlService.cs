using System.Data;


namespace chc_pharma_API.IService.IDapper
{
    public interface IDapperSqlService
    {
        Task<int> Execute(string sql, object parameters = null, string connectionString = null);
        Task<int> ExecuteAndGetId(string sql, object parameters = null, string connectionString = null);
        Task<int> Rollbackfun();
        Task<IEnumerable<T>> SelectQuery<T>(string sql, object parameters = null, string connectionString = null);
        Task<Tuple<IEnumerable<T1>, IEnumerable<T2 >>> SelectQuery<T1, T2>(string sql, object parameters = null, string connectionString = null);
        //SelectQuery<T1, T2, T3>
        Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>> SelectQuery<T1, T2, T3>(string sql, object parameters = null, string connectionString = null);

        //Task<Tuple<long, IEnumerable<dynamic>>> SelectQueryWithCount<T1, T2>(string sql, object parameters = null, string connectionString = null);
        Task<(T1 TotalCount, IEnumerable<T2> Data)> SelectQueryWithCount<T1, T2>(string sql, object parameters = null, string connectionString = null);
        Task<Tuple<long, IEnumerable<dynamic>>> ExecuteProcedureWithCount<T1, T2>
                 (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure);
        Task<IEnumerable<T>> ExecuteProcedure<T>
                (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure);
        Task<Tuple<IEnumerable<T1>, IEnumerable<T2>>> ExecuteProcedure<T1, T2>
               (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure);
        Task<Tuple<IEnumerable<T1>, IEnumerable<T2>, IEnumerable<T3>>> ExecuteProcedure<T1, T2, T3>
                (string ProcedureName, object parameters = null, string connectionString = null, CommandType commandType = CommandType.StoredProcedure);
        Task<T> QuerySingle<T>(string sql, object parameters = null, string connectionString = null);

    }
}
