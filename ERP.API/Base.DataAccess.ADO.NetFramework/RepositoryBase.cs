using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Base.DataAccess.ADO.NetFramework
{
    public interface IRepository<T> where T : class
    {
        string TableName { get; set; }
        T GetByIdSql(object id);
        Task<T> GetByIdSqlAsync(object id);
        List<T> GetAllSql();
        Task<List<T>> GetAllSqlAsync();
        Task<List<T>> GetTopSqlAsync(int topCount, string orderBy);
        List<T> FindSql(string sqlClause);
        Task<List<T>> FindSqlAsync(string sqlClause);
        T SingleOrDefaultSql(string sqlClause);
        Task<T> SingleOrDefaultSqlAsync(string sqlClause);
        Task<int> CountSqlAsync(string sqlClause);
        int InsertSql(T obj);
        Task<int> InsertSqlAsync(T obj);
        void UpdateSql(T obj);
        Task<int> UpdateSqlAsync(T obj);
        Task DeleteByIdSqlAsync(int id);
        int DeleteSql(string sqlClause);
        Task DeleteSqlAsync(string sqlClause);
        Task<bool> AnySqlAsync(string colName, string sqlClause = null);
        Task<int> CountSqlByColumnAsync(string colName, string sqlClause = null);
        Task<TResult> MaxSqlAsync<TResult>(string colName, string sqlClause = null);
        Task<TResult> MinSqlAsync<TResult>(string colName, string sqlClause = null);
        Task<TResult> SumSqlAsync<TResult>(string colName, string sqlClause = null);
        Task<int> GetNewIdAsync(string colName, string sqlClause = null);
        Task<int> ExecuteNonQueryAsync(string query);
        Task<TResult> ExecuteQuerySingleAsync<TResult>(string query) where TResult : class;
        Task<List<TResult>> ExecuteQueryListAsync<TResult>(string query) where TResult : class;
        DataTable ExecuteDataTable(string sqlClause);
        DataTable ExecuteQueryAsDataTable(string sqlQuery, string tableName = null);
        string GetColumnList(string excludedColumns = null);
        void DropAndCreateTable();
        Task UpdateTableSchemaWithDeleteDataAsync();
        void UpdateTableSchema();
    }

    public class RepositoryBase<T> : IRepository<T> where T : class
    {
        protected readonly string[] PrimaryKeyColumn;
        protected readonly ADODBContext _adoDBContext;
        protected TableDefinition InstallTableDefinition;

        public RepositoryBase(string tableName, params string[] primaryKeyColumn)
        {
            _adoDBContext = ADODBContextFactory.GetContext();
            TableName = tableName;
            PrimaryKeyColumn = primaryKeyColumn;
        }

        public string tableName;
        public string TableName
        {
            get
            {
                return tableName;
            }
            set
            {
                tableName = value;
            }
        }

        public T GetByIdSql(object id)
        {
            return _adoDBContext.ExecuteSingle<T>($@"SELECT * FROM {TableName} WHERE {PrimaryKeyColumn[0]}={id}");
        }

        public Task<T> GetByIdSqlAsync(object id)
        {
            return _adoDBContext.ExecuteSingleAsync<T>($@"SELECT * FROM {TableName} WHERE {PrimaryKeyColumn[0]}={id}");
        }

        public List<T> GetAllSql()
        {
            return _adoDBContext.ExecuteList<T>($@"SELECT * FROM {TableName}");
        }

        public Task<List<T>> GetAllSqlAsync()
        {
            return _adoDBContext.ExecuteListAsync<T>($@"SELECT * FROM {TableName}");
        }

        public Task<List<T>> GetTopSqlAsync(int topCount, string orderBy)
        {
            return _adoDBContext.ExecuteListAsync<T>($@"SELECT TOP {topCount} * FROM {TableName} {orderBy}");
        }

        public List<T> FindSql(string sqlClause)
        {
            var sqlQuery = $@"SELECT * FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            return _adoDBContext.ExecuteList<T>(sqlQuery);
        }

        public async Task<List<T>> FindSqlAsync(string sqlClause)
        {
            var sqlQuery = $@"SELECT * FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            var result = await _adoDBContext.ExecuteListAsync<T>(sqlQuery);
            return result;
        }

        public Task<TResult> ExecuteQuerySingleAsync<TResult>(string query) where TResult : class
        {
            return _adoDBContext.ExecuteSingleAsync<TResult>(query);
        }

        public Task<List<TResult>> ExecuteQueryListAsync<TResult>(string query) where TResult : class
        {
            return _adoDBContext.ExecuteListAsync<TResult>(query);
        }

        public DataTable ExecuteDataTable(string sqlClause)
        {
            var sqlQuery = $@"SELECT * FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            DataTable dt = _adoDBContext.ExecuteDataTable(sqlQuery);
            dt.TableName = TableName;
            return dt;
        }

        public DataTable ExecuteQueryAsDataTable(string sqlQuery, string tableName)
        {
            DataTable dt = _adoDBContext.ExecuteDataTable(sqlQuery);
            dt.TableName = !string.IsNullOrEmpty(tableName) ? tableName : TableName;
            return dt;
        }

        public Task<int> ExecuteNonQueryAsync(string query)
        {
            return _adoDBContext.ExecuteNonQueryAsync(query, null);
        }

        public T SingleOrDefaultSql(string sqlClause)
        {
            var sqlQuery = $@"SELECT TOP 1 * FROM {TableName}";
            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;
            T texts = _adoDBContext.ExecuteSingle<T>(sqlQuery);
            return texts;
        }

        public Task<T> SingleOrDefaultSqlAsync(string sqlClause)
        {
            var sqlQuery = $@"SELECT TOP 1 * FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            return _adoDBContext.ExecuteSingleAsync<T>(sqlQuery);
        }

        public int InsertSql(T obj)
        {
            int result = 0;
            string columns = string.Empty;
            string values = string.Empty;

            List<IDbDataParameter> OleDbParameters = new List<IDbDataParameter>();
            foreach (var propInfo in obj.GetType().GetProperties())
            {
                if (PrimaryKeyColumn[0].ToLower() == propInfo.Name.ToLower())
                {
                    OleDbParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType, System.Data.ParameterDirection.ReturnValue));
                }
                else
                {
                    columns += $"[{propInfo.Name}],";
                    values += "@" + propInfo.Name + ",";
                    OleDbParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType, System.Data.ParameterDirection.Input));
                }
            }
            columns = columns.TrimEnd(',');
            values = values.TrimEnd(',');
            string sqlCommandInsert = $"INSERT INTO {TableName}({columns}) VALUES ({values})";
            int rowsAffected = _adoDBContext.ExecuteNonQuery(sqlCommandInsert, OleDbParameters);

            var param = OleDbParameters.SingleOrDefault(x => x.ParameterName == "@" + PrimaryKeyColumn[0]);
            if (param != null)
            {
                result = param?.Value.ConvertToType<int>() ?? 0;

                PropertyInfo identityProp = obj.GetType().GetProperty(PrimaryKeyColumn[0], BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (identityProp.PropertyType == typeof(int))
                {
                    identityProp.SetValue(obj, result);
                }
            }

            return result;
        }

        public async Task<int> InsertSqlAsync(T obj)
        {
            int result = 0;
            string columns = string.Empty;
            string values = string.Empty;

            List<IDbDataParameter> OleDbParameters = new List<IDbDataParameter>();
            foreach (var propInfo in obj.GetType().GetProperties())
            {
                if (PrimaryKeyColumn[0].ToLower() == propInfo.Name.ToLower())
                {
                    OleDbParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType, System.Data.ParameterDirection.ReturnValue));
                }
                else
                {
                    columns += $"[{propInfo.Name}],";
                    values += "@" + propInfo.Name + ",";
                    OleDbParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType, System.Data.ParameterDirection.Input));
                }
            }
            columns = columns.TrimEnd(',');
            values = values.TrimEnd(',');
            string sqlCommandInsert = $"INSERT INTO {TableName}({columns}) VALUES ({values})";
            int rowsAffected = await _adoDBContext.ExecuteNonQueryAsync(sqlCommandInsert, OleDbParameters);

            var param = OleDbParameters.SingleOrDefault(x => x.ParameterName == "@" + PrimaryKeyColumn[0]);
            if (param != null)
            {
                result = param?.Value.ConvertToType<int>() ?? 0;

                PropertyInfo identityProp = obj.GetType().GetProperty(PrimaryKeyColumn[0], BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (identityProp.PropertyType == typeof(int))
                {
                    identityProp.SetValue(obj, result);
                }
            }

            return result;
        }

        public void UpdateSql(T obj)
        {
            string columns = string.Empty;
            string values = string.Empty;
            List<IDbDataParameter> columnParameters = new List<IDbDataParameter>();
            List<IDbDataParameter> valuesParameters = new List<IDbDataParameter>();
            foreach (var propInfo in obj.GetType().GetProperties())
            {
                if (PrimaryKeyColumn.Contains(propInfo.Name, StringComparer.OrdinalIgnoreCase))
                {
                    values += $"[{propInfo.Name}]=@{propInfo.Name},";
                    valuesParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType));
                }
                else
                {
                    columns += $"[{propInfo.Name}]=@{propInfo.Name},";
                    columnParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType));
                }
            }
            columns = columns.TrimEnd(',');
            values = values.TrimEnd(',').Replace(",", " AND ");
            columnParameters.AddRange(valuesParameters);
            string sqlCommandInsert = $"UPDATE {TableName} SET {columns} WHERE {values}";
            _adoDBContext.ExecuteNonQuery(sqlCommandInsert, columnParameters);
        }

        public async Task<int> UpdateSqlAsync(T obj)
        {
            string columns = string.Empty;
            string values = string.Empty;
            List<IDbDataParameter> columnParameters = new List<IDbDataParameter>();
            List<IDbDataParameter> valuesParameters = new List<IDbDataParameter>();
            foreach (var propInfo in obj.GetType().GetProperties())
            {
                if (PrimaryKeyColumn.Contains(propInfo.Name, StringComparer.OrdinalIgnoreCase))
                {
                    values += $"[{propInfo.Name}]=@{propInfo.Name},";
                    valuesParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType));
                }
                else
                {
                    columns += $"[{propInfo.Name}]=@{propInfo.Name},";
                    columnParameters.Add(_adoDBContext.CreateParam("@" + propInfo.Name, propInfo.GetValue(obj), propInfo.PropertyType));
                }
            }
            columns = columns.TrimEnd(',');
            values = values.TrimEnd(',').Replace(",", " AND ");
            columnParameters.AddRange(valuesParameters);
            string sqlCommandInsert = $"UPDATE {TableName} SET {columns} WHERE {values}";
            return await _adoDBContext.ExecuteNonQueryAsync(sqlCommandInsert, columnParameters);
        }

        public async Task SyncTableValuesAsync(params string[] columns)
        {
            var tableDef = _adoDBContext.GetTableDefinition(tableName);
            string[] uniqueColumns;
            string[] primaryKeyColumns = tableDef.PrimaryKeyDefinition.PrimaryKeyFields.ToArray();
            if (columns?.Length > 0)
            {
                uniqueColumns = columns;
            }
            else
                uniqueColumns = primaryKeyColumns;

            var autoInc = tableDef.PrimaryKeyDefinition.Auto_Increment;
            var tableValues = _adoDBContext.ExecuteDataTable($"SELECT * FROM {tableName}");

            var destinationConnStr = ConfigurationManager.ConnectionStrings["DestinationConnStr"].ToString();
            var destinationContext = ADODBContextFactory.GetContext(destinationConnStr);
            var destinationValues = destinationContext.ExecuteDataTable($"SELECT * FROM {tableName}");


            foreach (DataRow row in tableValues.Rows)
            {
                var filterCriteria = string.Join(" AND ", uniqueColumns.Select(x => x + "='" + row[x].ToString() + "'"));

                DataRow[] rowsTarget = destinationValues.Select(filterCriteria);
                //.AsEnumerable().Where(x => x[uniqueColumn].ConvertToType<string>() == row[uniqueColumn].ConvertToType<string>()).ToArray();
                if (rowsTarget != null && rowsTarget.Length > 0)
                {
                    //update
                    string dbColumns = string.Empty;
                    string values = string.Empty;
                    List<IDbDataParameter> columnParameters = new List<IDbDataParameter>();
                    List<IDbDataParameter> valuesParameters = new List<IDbDataParameter>();
                    foreach (var colDef in tableDef.ColumnDefinitions)
                    {
                        var val = row[colDef.Column_Name];
                        if (primaryKeyColumns.Any(x => x.ToLower() == colDef.Column_Name.ToLower()))
                        {
                            values += $"[{colDef.Column_Name}]=@{colDef.Column_Name},";
                            valuesParameters.Add(destinationContext.CreateParam("@" + colDef.Column_Name, val, colDef.System_Type));
                        }
                        else
                        {
                            dbColumns += $"[{colDef.Column_Name}]=@{colDef.Column_Name},";
                            columnParameters.Add(destinationContext.CreateParam("@" + colDef.Column_Name, val, colDef.System_Type));
                        }
                    }
                    dbColumns = dbColumns.TrimEnd(',');
                    values = values.TrimEnd(',').Replace(",", " AND ");
                    columnParameters.AddRange(valuesParameters);
                    string sqlCommandInsert = $"UPDATE {TableName} SET {dbColumns} WHERE {values}";
                    var rowsAffected = await destinationContext.ExecuteNonQueryAsync(sqlCommandInsert, columnParameters);
                }
                else
                {
                    //Insert
                    string dbColumns = string.Empty;
                    string values = string.Empty;
                    List<IDbDataParameter> OleDbParameters = new List<IDbDataParameter>();
                    foreach (var colDef in tableDef.ColumnDefinitions)
                    {
                        var val = row[colDef.Column_Name];
                        //if (primaryKey.ToLower() == colDef.Column_Name.ToLower())
                        //{
                        //    OleDbParameters.Add(destinationContext.CreateParam("@" + colDef.Column_Name, val, colDef.System_Type, ParameterDirection.ReturnValue));
                        //}
                        //else
                        //{
                        dbColumns += $"[{colDef.Column_Name}],";
                        values += "@" + colDef.Column_Name + ",";
                        OleDbParameters.Add(destinationContext.CreateParam("@" + colDef.Column_Name, val, colDef.System_Type, ParameterDirection.Input));
                        //}
                    }
                    dbColumns = dbColumns.TrimEnd(',');
                    values = values.TrimEnd(',');
                    string sqlCommand = "";
                    if (autoInc)
                        sqlCommand += $"SET IDENTITY_INSERT dbo.{TableName} ON; " + Environment.NewLine;
                    sqlCommand += $"INSERT INTO {TableName}({dbColumns}) VALUES ({values});" + Environment.NewLine;
                    if (autoInc)
                        sqlCommand += $"SET IDENTITY_INSERT dbo.{TableName} OFF; " + Environment.NewLine;
                    int rowsAffected = destinationContext.ExecuteNonQuery(sqlCommand, OleDbParameters);
                }
            }
        }

        public Task DeleteByIdSqlAsync(int id)
        {
            string sqlQuery = $@"DELETE FROM {TableName} WHERE {PrimaryKeyColumn[0]} = {id}";
            return _adoDBContext.ExecuteNonQueryAsync(sqlQuery, null);
        }

        public int DeleteSql(string sqlClause)
        {
            //if (string.IsNullOrEmpty(sqlClause))
            //{
            //    throw new Exception("No clause found.");
            //}
            //string sqlQuery = $@"DELETE FROM {TableName} WHERE {sqlClause}";
            string sqlQuery = $@"DELETE FROM {TableName}";
            if (!string.IsNullOrEmpty(sqlClause))
            {
                sqlQuery = sqlQuery + " WHERE " + sqlClause;
            }
            return _adoDBContext.ExecuteNonQuery(sqlQuery, null);
        }

        public Task DeleteSqlAsync(string sqlClause)
        {
            //if (string.IsNullOrEmpty(sqlClause))
            //{
            //    throw new Exception("No clause found.");
            //}
            //string sqlQuery = $@"DELETE FROM {TableName} WHERE {sqlClause}";
            string sqlQuery = $@"DELETE FROM {TableName}";
            if (!string.IsNullOrEmpty(sqlClause))
            {
                sqlQuery = sqlQuery + " WHERE " + sqlClause;
            }
            return _adoDBContext.ExecuteNonQueryAsync(sqlQuery, null);
        }

        public int GetNewId(string colName, string sqlClause = null)
        {
            var sqlQuery = $@"SELECT MAX(Val({colName})) AS Max{colName} FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            int currentId = _adoDBContext.ExecuteScalar<int>(sqlQuery);

            return ++currentId;
        }

        public async Task<int> GetNewIdAsync(string colName, string sqlClause = null)
        {
            var sqlQuery = $@"SELECT MAX(Val({colName})) AS Max{colName} FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            int currentId = await _adoDBContext.ExecuteScalarAsync<int>(sqlQuery);

            return ++currentId;
        }

        public async Task<bool> AnySqlAsync(string colName, string sqlClause)
        {
            var sqlQuery = $@"SELECT COUNT({colName}) FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            var count = await _adoDBContext.ExecuteScalarAsync<int>(sqlQuery); // (TResult)Convert.ChangeType(result, typeof(TResult));
            return count > 0;
        }

        public Task<int> CountSqlAsync(string sqlClause)
        {
            var sqlQuery = $@"SELECT COUNT(*) as RowCount FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            return _adoDBContext.ExecuteScalarAsync<int>(sqlQuery);
        }

        public async Task<int> CountSqlByColumnAsync(string colName, string sqlClause)
        {
            var sqlQuery = $@"SELECT COUNT({colName}) as [{colName}] FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            var count = await _adoDBContext.ExecuteScalarAsync<int>(sqlQuery); // (TResult)Convert.ChangeType(result, typeof(TResult));
            return count;
        }

        public Task<TResult> SumSqlAsync<TResult>(string colName, string sqlClause = null)
        {
            var sqlQuery = $@"SELECT SUM({colName}) as Sum{colName} FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            return _adoDBContext.ExecuteScalarAsync<TResult>(sqlQuery); // (TResult)Convert.ChangeType(result, typeof(TResult));
        }

        public Task<TResult> MaxSqlAsync<TResult>(string colName, string sqlClause)
        {
            var sqlQuery = $@"SELECT MAX({colName}) as Max{colName} FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            return _adoDBContext.ExecuteScalarAsync<TResult>(sqlQuery); // (TResult)Convert.ChangeType(result, typeof(TResult));
        }

        public Task<TResult> MinSqlAsync<TResult>(string colName, string sqlClause)
        {
            var sqlQuery = $@"SELECT MIN({colName}) as Min{colName} FROM {TableName}";

            if (!string.IsNullOrEmpty(sqlClause))
                sqlQuery = sqlQuery + " WHERE " + sqlClause;

            return _adoDBContext.ExecuteScalarAsync<TResult>(sqlQuery); // (TResult)Convert.ChangeType(result, typeof(TResult));
        }

        public string GetColumnList(string excludedColumns = null) //Comma separated columns
        {
            var columns = _adoDBContext.GetColumns(TableName);
            if (!string.IsNullOrEmpty(excludedColumns))
            {
                columns.RemoveAll(x => excludedColumns.Split(',').Select(y => y.Trim().ToLower()).Contains(x.Column_Name.ToLower()));
            }
            return string.Join(",", columns.Select(x => "[" + x.Column_Name + "]"));
        }

        public void DropAndCreateTable()
        {
            if (InstallTableDefinition == null) return;

            _adoDBContext.DeleteTable(TableName);
            CreateFullTable();
        }

        private void CreateFullTable()
        {
            //string sql = InstallTableDefinition.GenerateCreateTableSql();
            //_adoDBContext.ExecuteNonQuery(sql);
            //foreach (IndexDefinition indexDefinition in InstallTableDefinition.indexDefinitions)
            //{
            //    string indexsql = InstallTableDefinition.GenerateCreateTableIndexSql(indexDefinition);
            //    _adoDBContext.ExecuteNonQuery(indexsql);
            //}
            _adoDBContext.UpdateTableDefinition(InstallTableDefinition);
        }

        public async Task UpdateTableSchemaWithDeleteDataAsync()
        {
            if (_adoDBContext.CheckTableExistance(TableName, out _))
                await DeleteSqlAsync(null);

            UpdateTableSchema();
            //await DeleteSqlAsync(null);
        }

        public void UpdateTableSchema()
        {
            if (InstallTableDefinition == null)
            {
                var sourceDBConnection = ConfigurationManager.ConnectionStrings["sourceDBConnection"].ToString();
                if (!string.IsNullOrEmpty(sourceDBConnection))
                {
                    var installDBContext = ADODBContextFactory.GetContext(sourceDBConnection);
                    InstallTableDefinition = installDBContext.GetTableDefinition(TableName);
                }
            }

            if (InstallTableDefinition == null)
                return;

            _adoDBContext.UpdateTableDefinition(InstallTableDefinition);
        }
    }
}