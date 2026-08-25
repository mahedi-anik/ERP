//using AutoMapper;
//using AutoMapper.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Base.DataAccess.ADO.NetFramework
{
    public class ADODBContext : IDisposable
    {
        private string _connectionString;
        private SqlConnection _connection;
        private SqlTransaction _transaction;

        public ADODBContext(string connectionString)
        {
            _connectionString = connectionString;
            _connection = new SqlConnection(_connectionString);
        }

        public bool OpenConnection()
        {
            _connection.Open();
            return true;
        }

        //private void AddMapping<T>()
        //{
        //    var mapper = new MapperConfiguration(config =>
        //    {
        //        config.AddDataReaderMapping();
        //        config.CreateMap<IDataRecord, T>();
        //    });
        //}

        public T ExecuteSingle<T>(string commandText) where T : class
        {
            T returnObj = default;
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = commandText;
                command.CommandType = CommandType.Text;

                var reader = command.ExecuteReader();
                returnObj = reader.MapDataReaderToObject<T>();
                reader.Close();
            }
            return returnObj;
        }

        public async Task<T> ExecuteSingleAsync<T>(string commandText) where T : class
        {
            T returnObj = default;
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = commandText;
                command.CommandType = CommandType.Text;

                var reader = await command.ExecuteReaderAsync();
                returnObj = reader.MapDataReaderToObject<T>();
                reader.Close();
            }
            return returnObj;
        }

        public List<T> ExecuteList<T>(string commandText) where T : class
        {
            List<T> returnList = new List<T>();
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = commandText;
                command.CommandType = CommandType.Text;

                var reader = command.ExecuteReader();
                returnList = reader.MapDataReaderToList<T>();
                reader.Close();
            }
            return returnList;
        }

        public async Task<List<T>> ExecuteListAsync<T>(string commandText) where T : class
        {
            List<T> returnList = new List<T>();
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = commandText;
                command.CommandType = CommandType.Text;

                var reader = await command.ExecuteReaderAsync();
                returnList = reader.MapDataReaderToList<T>();
                reader.Close();
            }
            return returnList;
        }

        public DataTable ExecuteDataTable(string cmdText)
        {
            DataTable dt = new DataTable();
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = cmdText;

                SqlDataAdapter adp = new SqlDataAdapter(command);
                adp.Fill(dt);
            }
            return dt;
        }

        public async Task<DataTable> GetDataTableAsync(CommandType commandType, string commandText, params SqlParameter[] parameters)
        {
            SqlCommand _command;
            SqlDataReader _reader;
            DataTable result = null;

            try
            {
                _command = new SqlCommand(commandText, _connection);
                _command.CommandType = commandType;
                if (parameters != null && parameters.Length > 0) _command.Parameters.AddRange(parameters);
                OpenConnection();
                _reader = await _command.ExecuteReaderAsync();
                result = new DataTable();
                if (_reader.HasRows) result.Load(_reader);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _connection.Close();
            }
            return result;
        }

        public int ExecuteNonQuery(string commandText, List<IDbDataParameter> parameters)
        {
            int rowsAffected = 0;
            IDbDataParameter outParam = null;
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandType = CommandType.Text;
                command.CommandText = commandText;

                if (parameters != null && parameters.Count > 0)
                {
                    foreach (var param in parameters)
                    {
                        if (param.Direction == ParameterDirection.InputOutput
                             || param.Direction == ParameterDirection.Output
                              || param.Direction == ParameterDirection.ReturnValue)
                        {
                            outParam = param;
                        }
                        else
                        {
                            command.Parameters.Add(param);
                        }
                    }
                }
                rowsAffected = command.ExecuteNonQuery();
                if (outParam != null)
                {
                    outParam.Value = ExecuteScalar<int>("SELECT @@IDENTITY");
                }
            }
            return rowsAffected;
        }

        public async Task<int> ExecuteNonQueryAsync(string commandText, List<IDbDataParameter> parameters)
        {
            int rowsAffected = 0;
            IDbDataParameter outParam = null;
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandType = CommandType.Text;
                command.CommandText = commandText;

                if (parameters != null && parameters.Count > 0)
                {
                    foreach (var param in parameters)
                    {
                        if (param.Direction == ParameterDirection.InputOutput
                             || param.Direction == ParameterDirection.Output
                              || param.Direction == ParameterDirection.ReturnValue)
                        {
                            outParam = param;
                        }
                        else
                        {
                            command.Parameters.Add(param);
                        }
                    }
                }
                rowsAffected = await command.ExecuteNonQueryAsync();
                if (outParam != null)
                {
                    outParam.Value = ExecuteScalar<int>("SELECT @@IDENTITY");
                }
            }
            return rowsAffected;
        }

        public TResult ExecuteScalar<TResult>(string cmdText)
        {
            object value = default(TResult);

            //try
            //{
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = cmdText;

                value = command.ExecuteScalar();
            }
            //}
            //catch (OleDbException olex)
            //{
            //    throw OleDbErrorHandlerHelper.ThrowOleException(olex, cmdText);
            //}

            return value.ConvertToType<TResult>();
        }

        public async Task<TResult> ExecuteScalarAsync<TResult>(string cmdText)
        {
            object value = default(TResult);

            //try
            //{
            using (SqlCommand command = _connection.CreateCommand())
            {
                command.Connection = _connection;
                command.Transaction = _transaction;
                command.CommandText = cmdText;

                value = await command.ExecuteScalarAsync();
            }
            //}
            //catch (OleDbException olex)
            //{
            //    throw OleDbErrorHandlerHelper.ThrowOleException(olex, cmdText);
            //}

            return value.ConvertToType<TResult>();
        }

        public IDbDataParameter CreateParam(string paramName, object value, Type valueType)
        {
            IDbDataParameter param2 = new SqlParameter(paramName, value ?? DBNull.Value)
            {
                SqlDbType = MapToSqlDBType(valueType)
            };
            return param2;
        }

        public IDbDataParameter CreateParam(string paramName, object value, Type valueType, ParameterDirection direction)
        {
            IDbDataParameter param = new SqlParameter(paramName, value ?? DBNull.Value)
            {
                SqlDbType = MapToSqlDBType(valueType),
                Direction = direction
            };
            return param;
        }

        private SqlDbType MapToSqlDBType(Type type)
        {
            if (Nullable.GetUnderlyingType(type) != null)
            {
                type = Nullable.GetUnderlyingType(type);
            }
            if (type == typeof(byte)) return SqlDbType.TinyInt;
            else if (type == typeof(sbyte)) return SqlDbType.TinyInt;
            else if (type == typeof(byte[])) return SqlDbType.Binary;
            else if (type.IsEnum || type == typeof(short) || type == typeof(ushort)) return SqlDbType.SmallInt;
            //else if (type == typeof(ushort)) return SqlDbType.SmallInt;
            else if (type == typeof(int) || type == typeof(uint)) return SqlDbType.Int;
            //else if (type == typeof(uint)) return SqlDbType.Int;
            else if (type == typeof(long) || type == typeof(ulong)) return SqlDbType.BigInt;
            //else if (type == typeof(ulong)) return SqlDbType.BigInt;
            else if (type == typeof(float) || type == typeof(double)) return SqlDbType.Float;
            //else if (type == typeof(double)) return SqlDbType.Double;
            else if (type == typeof(decimal)) return SqlDbType.Decimal;
            else if (type == typeof(bool)) return SqlDbType.Bit;
            //else if (type == typeof(DateTime)) return SqlDbType.Date;
            else if (type == typeof(DateTime)) return SqlDbType.DateTime;
            else if (type == typeof(TimeSpan)) return SqlDbType.Timestamp;
            else if (type == typeof(char) || type == typeof(string)) return SqlDbType.VarChar;
            else if (type == typeof(Guid)) return SqlDbType.UniqueIdentifier;
            else if (type == typeof(DateTimeOffset)) return SqlDbType.DateTimeOffset;
            else
                throw new NotImplementedException($"Not implemeted for {type.Name}");
        }

        public async Task<DataTable> GetDataTableAsync(CommandType commandType, string commandText, List<SqlParameter> parameters = null)
        {
            return await GetDataTableAsync(commandType, commandText, parameters == null ? null : parameters.ToArray());
        }

        #region DB schema

        public List<string> GetTables()
        {
            List<string> tables = new List<string>();
            DataTable dt = _connection.GetSchema("Tables", new string[] { null, null, null, "BASE TABLE" });
            foreach (DataRow dr in dt.Rows)
            {
                tables.Add(dr["TABLE_NAME"].ToString());
            }
            return tables;
        }

        //public TableDefinition GetTableDefinition(string tableName)
        //{
        //    TableDefinition td = null;
        //    DataTable dt = _connection.GetSchema("Tables", new string[] { null, null, null, "BASE TABLE" });
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        if (dr["TABLE_NAME"].ToString() == tableName)
        //        {
        //            td = new TableDefinition(tableName);
        //        }
        //    }
        //    return td;
        //}

        public TableDefinition GetTableDefinition(string tableName)
        {
            TableDefinition td = null;
            if (CheckTableExistance(tableName, out string dbTableName))
            {
                td = new TableDefinition(dbTableName);
                td.ColumnDefinitions = GetColumns(tableName);
                td.indexDefinitions = GetIndexes(tableName);
                td.PrimaryKeyDefinition = GetPrimaryKey(tableName);
            }
            return td;
        }

        public List<ColumnDefinition> GetColumns(string tableName)
        {
            #region THIS SECTION IS ONLY USABLE WHEN WE NEED Numeric_Precision OF A COLUMN
            //{
            //    List<string> tables = GetTables();
            //    string[] restrictionValues = new string[] { null, null, tableName, null };
            //    DataTable dt1 = _connection.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, restrictionValues);
            //    var columns1 = dt1.ConvertDataTableToObject<ColumnDefinition>().OrderBy(x => x.Ordinal_Position).ToList();
            //}
            #endregion

            DataTable dt = GetColumnsWithAllProperties(tableName);
            List<ColumnDefinition> columns = new List<ColumnDefinition>();
            foreach (DataColumn dataColumn in dt.Columns)
            {
                columns.Add(new ColumnDefinition()
                {
                    Column_Name = dataColumn.ColumnName,
                    Data_Type = ADODBContextHelper.SystemTypeToDbType(dataColumn.DataType),
                    System_Type = dataColumn.DataType,
                    Character_Maximum_Length = dataColumn.MaxLength,
                    Is_Nullable = dataColumn.AllowDBNull,
                    //Numeric_Precision = 
                    Auto_Increment = dataColumn.AutoIncrement,
                    Auto_Increment_Seed = Math.Max(1, (int)dataColumn.AutoIncrementSeed),
                    Auto_Increment_Step = (int)dataColumn.AutoIncrementStep,
                    Primary_Key = dt.PrimaryKey.Contains(dataColumn),
                    Ordinal_Position = dataColumn.Ordinal,
                });
            }
            return columns;
        }

        public List<IndexDefinition> GetIndexes(string tableName)
        {
            List<IndexDefinition> indexes = new List<IndexDefinition>();
            //string[] restrictionValues = new string[] { null, null, tableName, null };
            //DataTable dt = _connection.GetOleDbSchemaTable(OleDbSchemaGuid.Indexes, restrictionValues);
            //DataTable schemaIndexes = _connection.GetSchema("Indexes");

            //DataTable dt = _connection.GetOleDbSchemaTable(OleDbSchemaGuid.Indexes, restrictionValues);
            //DataTable schemaIndexes = _connection.GetSchema();
            //List<IndexDataTable> idt = schemaIndexes.ConvertDataTableToObject<IndexDataTable>();
            var idt = ExecuteList<IndexDataTable>($@"SELECT T.name as Table_Name, I.name as Index_Name, AC.Name as Column_Name, IC.key_ordinal as COLUMN_ORDINAL,
		                                                   PRIMARY_KEY = case when I.type_desc = 'CLUSTERED' Then 1 when I.type_desc = 'NONCLUSTERED' THEN 0 ELSE null End,
		                                                   I.is_unique as [UNIQUE]
                                                      FROM sys.tables as T 
                                                           INNER JOIN sys.indexes as I on T.[object_id] = I.[object_id] 
                                                           INNER JOIN sys.index_columns as IC on IC.[object_id] = I.[object_id] and IC.[index_id] = I.[index_id] 
                                                           INNER JOIN sys.all_columns as AC on IC.[object_id] = AC.[object_id] and IC.[column_id] = AC.[column_id] 
                                                      --ORDER BY T.name, I.name, IC.key_ordinal
                                                      WHERE LOWER(T.name) = '{tableName.ToLower()}'");
            foreach (var row in idt.Where(x => x.TABLE_NAME == tableName && x.PRIMARY_KEY == false)
                                   .GroupBy(x => new { x.INDEX_NAME, x.PRIMARY_KEY, x.UNIQUE }))
            {
                indexes.Add(new IndexDefinition
                {
                    IndexName = row.Key.INDEX_NAME,
                    PRIMARY_KEY = row.Key.PRIMARY_KEY,
                    UNIQUE = row.Key.UNIQUE,
                    IndexColumnNames = row.Select(x => x.COLUMN_NAME).ToList()
                });
            }
            return indexes;
        }

        public string GetPrimaryKeyName(string tableName)
        {
            var idt = ExecuteList<IndexDataTable>($@"SELECT T.name as Table_Name, I.name as Index_Name, AC.Name as Column_Name, IC.key_ordinal as COLUMN_ORDINAL,
		                                                   PRIMARY_KEY = case when I.type_desc = 'CLUSTERED' Then 1 when I.type_desc = 'NONCLUSTERED' THEN 0 ELSE null End,
		                                                   I.is_unique as [UNIQUE]
                                                      FROM sys.tables as T 
                                                           INNER JOIN sys.indexes as I on T.[object_id] = I.[object_id] 
                                                           INNER JOIN sys.index_columns as IC on IC.[object_id] = I.[object_id] and IC.[index_id] = I.[index_id] 
                                                           INNER JOIN sys.all_columns as AC on IC.[object_id] = AC.[object_id] and IC.[column_id] = AC.[column_id] 
                                                      --ORDER BY T.name, I.name, IC.key_ordinal
                                                      WHERE LOWER(T.name) = '{tableName.ToLower()}'");
            int counter = 0;
            string primaryKeyName = string.Empty;
            foreach (var row in idt.Where(x => x.PRIMARY_KEY).GroupBy(x => new { x.INDEX_NAME, x.PRIMARY_KEY, x.UNIQUE }))
            {
                IndexDefinition indexDefinition = new IndexDefinition()
                {
                    IndexName = row.Key.INDEX_NAME,
                    PRIMARY_KEY = row.Key.PRIMARY_KEY,
                    UNIQUE = row.Key.UNIQUE,
                    IndexColumnNames = row.Select(x => x.COLUMN_NAME).ToList()
                };
                primaryKeyName = row.Key.INDEX_NAME;
                counter++;
            }
            return primaryKeyName;
        }

        public DataTable GetColumnsWithAllProperties(string tableName)
        {
            string sql = $"SELECT * FROM [{tableName}]";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, _connection);
            SqlCommand sqlCommand = new SqlCommand(sql, _connection);
            adapter.SelectCommand = sqlCommand;
            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            DataTable dt = new DataTable();
            adapter.FillSchema(dt, SchemaType.Source);

            return dt;
        }

        public PrimaryKeyDefinition GetPrimaryKey(string tableName)
        {
            DataTable dt = GetColumnsWithAllProperties(tableName);
            string primaryKeyName = GetPrimaryKeyName(tableName);
            PrimaryKeyDefinition primaryKeyDefinition = new PrimaryKeyDefinition()
            {
                TableName = tableName,
                PrimaryKeyName = primaryKeyName,
                Auto_Increment = dt.PrimaryKey.Select(x => x.AutoIncrement).FirstOrDefault(),
                PrimaryKeyFields = dt.PrimaryKey.Select(x => x.ColumnName).ToList()
            };
            return primaryKeyDefinition;
        }

        //public List<ColumnDefinition> GetPrimaryKeys(string TableName)
        //{
        //    DataTable dt = GetColumnsWithAllProperties(TableName);
        //    List<ColumnDefinition> primaryKeys = new List<ColumnDefinition>();
        //    foreach (DataColumn dc in dt.PrimaryKey)
        //    {
        //        primaryKeys.Add(new ColumnDefinition()
        //        {
        //            Column_Name = dc.ColumnName,
        //            Data_Type = ADODBContextHelper.SystemTypeToOleDbType(dc.DataType),
        //            Character_Maximum_Length = dc.MaxLength,
        //            Is_Nullable = dc.AllowDBNull,
        //            //Numeric_Precision = 
        //            Auto_Increament = dc.AutoIncrement,
        //            Auto_Increment_Seed = (int)dc.AutoIncrementSeed,
        //            Auto_Increment_Step = (int)dc.AutoIncrementStep,
        //            Primary_Key = dt.PrimaryKey.Contains(dc),
        //            Ordinal_Position = dc.Ordinal,
        //        });
        //    }
        //    return primaryKeys;
        //}

        public bool CheckTableExistance(string tableName, out string dbTableName)
        {
            List<string> tableNames = GetTables();
            dbTableName = tableNames?.FirstOrDefault(x => x.ToLower() == tableName.ToLower());
            return dbTableName != null;
        }

        //public bool ChangeTableOwner(string sourceTableName)
        //{
        //    var tableNameParts = sourceTableName.Split('-');
        //    var schemaName = tableNameParts[0];
        //    var tableName = tableNameParts[2];

        //    ExecuteNonQuery($@"ALTER SCHEMA [{schemaName}] TRANSFER dbo.[{sourceTableName}]", null);
        //    ExecuteNonQuery($@"EXEC sp_rename '[{schemaName}].[{sourceTableName}]', '{tableName}';", null);
        //    return true;
        //}

        public bool UpdateTableDefinition(TableDefinition installTableDef)
        {
            bool result = false;
            string tableName = installTableDef.TableName;
            TableDefinition userTableDef = GetTableDefinition(tableName);
            if (userTableDef == null)
            {
                userTableDef = new TableDefinition(tableName);
                ExecuteNonQuery($"CREATE TABLE [{tableName}]", null);
                result = true;
            }
            foreach (ColumnDefinition cd in installTableDef.ColumnDefinitions)
            {
                AddOrUpdateColumn(userTableDef, cd);
            }
            foreach (IndexDefinition id in installTableDef.indexDefinitions)
            {
                AddOrUpdateIndex(tableName, id);
            }
            AddPrimaryKey(tableName, installTableDef.PrimaryKeyDefinition);
            return result;
        }

        public bool CheckColumnExistance(TableDefinition userTableDef, ColumnDefinition installColumnDef, out ColumnDefinition userColumnDef)
        {
            bool result = false;
            userColumnDef = null;
            List<ColumnDefinition> userColumnDefs = userTableDef.ColumnDefinitions;
            userColumnDef = userColumnDefs?.FirstOrDefault(x => x.Column_Name.ToLower() == installColumnDef.Column_Name.ToLower());
            if (userColumnDef != null)
            {
                result = true;
            }
            return result;
        }

        public bool CheckColumnChanged(ColumnDefinition userColumnDefinition, ColumnDefinition installColumnDefinition, out Dictionary<string, string> columns)
        {
            var fields = typeof(ColumnDefinition).GetProperties().Select(x => x.Name).ToList();
            columns = new Dictionary<string, string>();
            foreach (var name in fields)
            {
                if (name == "Ordinal_Position")
                {
                    continue;
                }
                string userValue = userColumnDefinition.GetType().GetProperty(name).GetValue(userColumnDefinition, null)?.ToString() ?? string.Empty;
                string installValue = installColumnDefinition.GetType().GetProperty(name).GetValue(installColumnDefinition, null)?.ToString() ?? string.Empty;
                if (!userValue.Equals(installValue, StringComparison.OrdinalIgnoreCase)) // (userValue != installValue)
                {
                    columns.Add(name, $"[{installValue}] [{userValue}]");
                }
            }
            return columns.Count > 0;
        }

        public void AddOrUpdateColumn(TableDefinition userTableDef, ColumnDefinition installColumnDef)
        {
            if (CheckColumnExistance(userTableDef, installColumnDef, out ColumnDefinition userColumnDef))
            {
                UpdateColumn(userTableDef, userColumnDef, installColumnDef);
                return;
            }

            string columnType = ADODBContextHelper.ColumnDefinitionToSQLDbTypeString(installColumnDef);
            string unique = installColumnDef.Unique && !installColumnDef.Auto_Increment && !installColumnDef.Primary_Key ? "UNIQUE" : string.Empty;
            //string autoIncreament = installColumnDef.Auto_Increament ? $"IDENTITY({installColumnDef.Auto_Increment_Seed}, {installColumnDef.Auto_Increment_Step})" : string.Empty;
            string nullStr = !installColumnDef.Is_Nullable && !installColumnDef.Auto_Increment && !installColumnDef.Primary_Key ? "NOT NULL" : string.Empty;

            string sql = $@"ALTER TABLE [{userTableDef.TableName}]
                            ADD [{installColumnDef.Column_Name}] {columnType} {nullStr} {unique} ";
            ExecuteNonQuery(sql, null);

            //if (installColumnDef.Primary_Key)
            //{
            //    sql = $"ALTER TABLE {userTableDef.TableName} ADD CONSTRAINT PK_{tableName}_{installColumnDef.Column_Name} PRIMARY KEY([{installColumnDef.Column_Name}])";
            //    ExecuteNonQuery(sql, null);
            //}
        }

        private (List<IndexDefinition> indexDefs, PrimaryKeyDefinition primaryKeyDef) GetAssociatedConstraints(string tableName, string field)
        {
            List<IndexDefinition> indexDefs = GetIndexes(tableName);
            List<IndexDefinition> associatedConstraintsIndexs = new List<IndexDefinition>();
            PrimaryKeyDefinition associatedConstrainsPrimaryKey = null;
            foreach (IndexDefinition idx in indexDefs)
            {
                if (idx.IndexColumnNames.Contains(field))
                {
                    associatedConstraintsIndexs.Add(idx);
                }
            }
            PrimaryKeyDefinition primaryKeyDef = GetPrimaryKey(tableName);
            if (primaryKeyDef != null && primaryKeyDef.PrimaryKeyFields.Contains(field))
            {
                associatedConstrainsPrimaryKey = primaryKeyDef;
            }
            return (associatedConstraintsIndexs, associatedConstrainsPrimaryKey);
        }

        public void UpdateColumn(TableDefinition userTableDef, ColumnDefinition userColumnDef, ColumnDefinition installColumnDef)
        {
            if (CheckColumnChanged(userColumnDef, installColumnDef, out Dictionary<string, string> misMatchColumns))
            {
                if (misMatchColumns.Count == 1) // && userColumnDef.Is_Nullable != installColumnDef.Is_Nullable)
                {
                    if (installColumnDef.Primary_Key == true || installColumnDef.Auto_Increment == true)
                    {
                        return;
                    }
                }
                try
                {
                    string columnType = ADODBContextHelper.ColumnDefinitionToSQLDbTypeString(installColumnDef);
                    string unique = installColumnDef.Unique && !installColumnDef.Auto_Increment && !installColumnDef.Primary_Key ? "UNIQUE" : string.Empty;
                    //string autoIncreament = installColumnDef.Auto_Increament ? $"IDENTITY({installColumnDef.Auto_Increment_Seed}, {installColumnDef.Auto_Increment_Step})" : string.Empty;
                    string nullStr = !installColumnDef.Is_Nullable && !installColumnDef.Auto_Increment ? "NOT NULL" : string.Empty; //&& !installColumnDef.Primary_Key 

                    string sql = $@"ALTER TABLE [{userTableDef.TableName}]
                            ALTER COLUMN [{installColumnDef.Column_Name}] {columnType} {nullStr} {unique} ";

                    ExecuteNonQuery(sql, null);
                }
                catch (SqlException ex)
                {
                    try
                    {
                        string dummyColumn = installColumnDef.Column_Name + "_bak";

                        if (!userTableDef.ColumnDefinitions.Any(x => x.Column_Name.ToLower() == dummyColumn))
                        {
                            // Check and save the constraints which has this field associated
                            // This is because we need to delete this constraints before deleting this field
                            var saveConstraints = GetAssociatedConstraints(userTableDef.TableName, installColumnDef.Column_Name);

                            string columnType = ADODBContextHelper.ColumnDefinitionToSQLDbTypeString(installColumnDef);
                            string unique = installColumnDef.Unique && !installColumnDef.Auto_Increment && !installColumnDef.Primary_Key ? "UNIQUE" : string.Empty;
                            //string autoIncreament = installColumnDef.Auto_Increament ? $"IDENTITY({installColumnDef.Auto_Increment_Seed}, {installColumnDef.Auto_Increment_Step})" : string.Empty;
                            string nullStr = !installColumnDef.Is_Nullable && !installColumnDef.Auto_Increment && !installColumnDef.Primary_Key ? "NOT NULL" : string.Empty;

                            string columnTypeDummy = columnType;
                            if (installColumnDef.Auto_Increment)
                            {
                                columnTypeDummy = "INTEGER";
                            }
                            string sql = $@"ALTER TABLE {userTableDef.TableName} ADD COLUMN [{dummyColumn}] {columnTypeDummy} {nullStr} {unique} ";
                            ExecuteNonQuery(sql, null);

                            // copy all the data from this field to dummy field
                            sql = $"UPDATE {userTableDef.TableName} SET [{dummyColumn}] = [{installColumnDef.Column_Name}]";
                            ExecuteNonQuery(sql, null);

                            // Delete the constraints first
                            if (saveConstraints.primaryKeyDef != null)
                            {
                                DeletePrimaryKey(userTableDef.TableName, saveConstraints.primaryKeyDef);
                            }
                            if (saveConstraints.indexDefs != null)
                            {
                                foreach (IndexDefinition idx in saveConstraints.indexDefs)
                                {
                                    DeleteIndex(userTableDef.TableName, idx.IndexName);
                                }
                            }

                            // delete this field
                            DeleteColumn(userTableDef, userColumnDef);

                            // Add this field again with updated datatype
                            string updatedColumnType = columnType;
                            if (installColumnDef.Auto_Increment)
                            {
                                updatedColumnType = "INTEGER";
                            }
                            sql = $"ALTER TABLE {userTableDef.TableName} ADD COLUMN [{installColumnDef.Column_Name}] {updatedColumnType} {nullStr} {unique} ";
                            ExecuteNonQuery(sql, null);

                            sql = $"UPDATE {userTableDef.TableName} SET {installColumnDef.Column_Name} = {dummyColumn}";
                            ExecuteNonQuery(sql, null);

                            if (installColumnDef.Auto_Increment)
                            {
                                sql = $"ALTER TABLE {userTableDef.TableName} ALTER COLUMN [{installColumnDef.Column_Name}] {columnType} {nullStr} {unique}";
                                ExecuteNonQuery(sql, null);
                            }

                            // Restore the primary key and indexes
                            if (saveConstraints.primaryKeyDef != null)
                            {
                                AddPrimaryKeyReTry(userTableDef.TableName, saveConstraints.primaryKeyDef);
                            }
                            if (saveConstraints.indexDefs != null)
                            {
                                foreach (IndexDefinition idx in saveConstraints.indexDefs)
                                {
                                    AddIndex(userTableDef.TableName, idx);
                                }
                            }

                            // Delete dummy column
                            sql = $"ALTER TABLE {userTableDef.TableName} DROP COLUMN {userColumnDef.Column_Name + "_bak"}";
                            ExecuteNonQuery(sql, null);
                        }
                    }
                    catch (Exception ex1)
                    {
                        throw new Exception($"Update column failed for Table:{userTableDef.TableName} Column:{installColumnDef.Column_Name}", new Exception(ex1.Message, ex));
                    }
                }
            }
        }

        public void DeleteColumn(TableDefinition userTableDef, ColumnDefinition installColumnDef)
        {
            if (CheckColumnExistance(userTableDef, installColumnDef, out _) == true)
            {
                string sql = $"ALTER TABLE {userTableDef.TableName} DROP COLUMN {installColumnDef.Column_Name}";
                ExecuteNonQuery(sql, null);
            }
        }

        public bool DeleteTable(string tableName)
        {
            bool deletedStatus = false;
            if (CheckTableExistance(tableName, out _))
            {
                try
                {
                    string sql = $"DROP TABLE [{tableName}]";
                    ExecuteNonQuery(sql, null);
                    deletedStatus = true;
                }
                catch (Exception ex)
                {

                }
            }
            return deletedStatus;
        }

        public bool DeleteTableData(string tableName)
        {
            bool deletedStatus = false;
            if (CheckTableExistance(tableName, out _))
            {
                string sql = $"DELETE FROM {tableName}";
                ExecuteNonQuery(sql, null);
                deletedStatus = true;
            }
            return deletedStatus;
        }

        public bool GetIndexByNameOrColumns(string tableName, IndexDefinition indexDefinition, out string indexNameOnTable)
        {
            var existOrNot = GetIndexByNameOrColumns(tableName, null, indexDefinition.IndexColumnNames.ToArray());
            indexNameOnTable = existOrNot.indexNameOnTable;
            return existOrNot.isExist;
        }

        public (bool isExist, string indexNameOnTable) GetIndexByNameOrColumns(string tableName, string indexName, params string[] fields)
        {
            if (!CheckTableExistance(tableName, out _))
            {
                return (false, null);
            }
            List<IndexDefinition> indexDefinitions = GetIndexes(tableName);
            if (indexDefinitions != null && indexDefinitions.Count > 0)
            {
                if (!string.IsNullOrEmpty(indexName) && indexDefinitions.FirstOrDefault(x => x.IndexName == indexName) != null)
                {
                    return (true, indexName);
                }
                else if (fields != null)
                {
                    foreach (IndexDefinition indexDefinition in indexDefinitions)
                    {
                        if (indexDefinition.IndexColumnNames.Count == fields.Length && indexDefinition.IndexColumnNames.All(x => fields.Any(y => y == x)))
                        {
                            return (true, indexDefinition.IndexName);
                        }
                    }
                }
            }
            return (false, null);
        }

        public (bool exist, IndexDefinition IndexDefinition) CheckIndexExistance(string tableName, IndexDefinition sourceIndexDef, out Dictionary<string, string> missmatches)
        {
            missmatches = new Dictionary<string, string>();

            List<IndexDefinition> userIndexDefs = GetIndexes(tableName);
            return CheckIndexExistance(sourceIndexDef, userIndexDefs, out missmatches);
        }

        public (bool exist, IndexDefinition IndexDefinition) CheckIndexExistance(IndexDefinition sourceIndexDef, List<IndexDefinition> destinationIndexes, out Dictionary<string, string> missmatches)
        {
            bool indexExist = false;
            IndexDefinition matchIndexDefinition = null;
            missmatches = new Dictionary<string, string>();

            if (destinationIndexes != null && destinationIndexes.Count > 0)
            {
                matchIndexDefinition = destinationIndexes.FirstOrDefault(x => x.IndexName.ToLower() == sourceIndexDef.IndexName.ToLower());
                if (matchIndexDefinition != null)
                {
                    indexExist = true;
                }

                if (indexExist)
                {
                    if (matchIndexDefinition.PRIMARY_KEY != sourceIndexDef.PRIMARY_KEY)
                        missmatches.Add(nameof(sourceIndexDef.PRIMARY_KEY), "[" + sourceIndexDef.PRIMARY_KEY + "] " + "[" + matchIndexDefinition.PRIMARY_KEY + "]");

                    if (matchIndexDefinition.UNIQUE != sourceIndexDef.UNIQUE)
                        missmatches.Add(nameof(sourceIndexDef.UNIQUE), "[" + sourceIndexDef.UNIQUE + "] " + "[" + matchIndexDefinition.UNIQUE + "]");

                    if (matchIndexDefinition.CLUSTERED != sourceIndexDef.CLUSTERED)
                        missmatches.Add(nameof(sourceIndexDef.CLUSTERED), "[" + sourceIndexDef.CLUSTERED + "] " + "[" + matchIndexDefinition.CLUSTERED + "]");

                    if (matchIndexDefinition.IndexColumnNames.Count != sourceIndexDef.IndexColumnNames.Count
                        || matchIndexDefinition.IndexColumnNames.Any(x => sourceIndexDef.IndexColumnNames.All(y => y.ToLower() == x.ToLower())))
                    {
                        missmatches.Add(nameof(sourceIndexDef.IndexColumnNames),
                            "[" + string.Join(",", sourceIndexDef.IndexColumnNames) + "] " + "[" + string.Join(",", matchIndexDefinition.IndexColumnNames) + "]");
                    }
                }
            }
            return (indexExist, matchIndexDefinition);
        }

        public void AddOrUpdateIndex(string tableName, IndexDefinition indexDefinition)
        {
            //try
            //{
            if (GetIndexByNameOrColumns(tableName, indexDefinition, out string indexNameOnTable) == true)
            {
                DeleteIndex(tableName, indexNameOnTable);
            }
            string uniqueIndex = indexDefinition.UNIQUE ? "UNIQUE" : string.Empty;
            string sql = $"CREATE {uniqueIndex} INDEX IDX_{string.Join("_", indexDefinition.IndexColumnNames)} ON [{tableName}] ({string.Join(",", indexDefinition.IndexColumnNames.Select(x => "[" + x + "]"))})";
            ExecuteNonQuery(sql.ToString(), null);
            //}
            //catch (Exception ex)
            //{

            //}
        }

        public void AddOrUpdateIndex(string tableName, params string[] fields)
        {
            //try
            //{
            string indexName = "";
            if (string.IsNullOrEmpty(indexName))
            {
                indexName = $"IDX_{string.Join("_", fields)}";
            }
            if (GetIndexByNameOrColumns(tableName, null, fields).isExist == true)
            {
                IndexDefinition indexDefinition = new IndexDefinition()
                {
                    IndexName = indexName,
                    IndexColumnNames = fields.ToList()
                };
                DeleteIndex(tableName, indexName);
            }
            string sql = $"CREATE INDEX {indexName} ON [{tableName}] ({string.Join(",", fields.Select(x => "[" + x + "]"))})";
            ExecuteNonQuery(sql, null);
            //}
            //catch (Exception ex)
            //{

            //}
        }

        private void AddIndex(string tableName, IndexDefinition indexDefinition)
        {
            string sql = $"CREATE INDEX {indexDefinition.IndexName} ON [{tableName}] ({string.Join(",", indexDefinition.IndexColumnNames.Select(x => "[" + x + "]"))})";
            ExecuteNonQuery(sql, null);
        }

        //public void UpdateIndex(string tableName, IndexDefinition indexDefinition) // Didn't work
        //{
        //    string sql = $"ALTER INDEX [{indexDefinition.IndexName}] ON [{tableName}] ({string.Join(",", indexDefinition.IndexColumnNames)})";
        //    ExecuteNonQuery(sql.ToString(), null);
        //}

        private void DeleteIndex(string tableName, string indexName)
        {
            //string sql = $"ALTER TABLE [{tableName}] DROP CONSTRAINT {indexName}";
            string sql = $"DROP INDEX {indexName} ON [{tableName}]";
            ExecuteNonQuery(sql, null);
        }

        private string MakeIndexName(string tableName, string[] fields)
        {
            if (fields.Length == 0) throw new Exception("Can't create index for empty fields");

            var tables = tableName.Split('-');
            var tablen = tableName.Replace("-", ""); // tables.Length > 1 ? tables[tables.Length - 1] : tableName;

            return $"PK_{tablen}_{string.Join("_", fields)}";
        }

        public void AddPrimaryKey(string tableName, PrimaryKeyDefinition primaryKeyDef)
        {
            if (primaryKeyDef == null || primaryKeyDef.PrimaryKeyFields == null || primaryKeyDef.PrimaryKeyFields.Count == 0)
            {
                return;
            }
            string shouldBePrimaryKeyName = MakeIndexName(tableName, primaryKeyDef.PrimaryKeyFields.ToArray());// $"PK_{tableName}_{string.Join("_", primaryKeyDef.PrimaryKeyFields)}";
            if (CheckPrimaryKeyExistance(tableName, primaryKeyDef, out string primaryKeyName))
            {
                if (!string.IsNullOrEmpty(primaryKeyName) && primaryKeyName != shouldBePrimaryKeyName)
                {
                    DeletePrimaryKey(tableName, primaryKeyDef);
                }
                else
                {
                    return;
                }
            }
            try
            {
                primaryKeyDef.PrimaryKeyName = shouldBePrimaryKeyName;
                AddPrimaryKeyReTry(tableName, primaryKeyDef);
            }
            catch (SqlException sqlex)
            {
                if (DbErrorHelper.IndexAlreadyExist(sqlex))
                {
                    try
                    {
                        DeleteIndex(tableName, MakeIndexName(tableName, primaryKeyDef.PrimaryKeyFields.ToArray())); // $"PK_{tableName}_{string.Join("_", string.Join("_", primaryKeyDef.PrimaryKeyFields))}");
                        AddPrimaryKeyReTry(tableName, primaryKeyDef);
                    }
                    catch (SqlException sqlex1)
                    {
                        throw;
                    }
                }
            }
        }

        public void AddPrimaryKeyReTry(string tableName, PrimaryKeyDefinition primaryKeyDef)
        {
            string sql = $"ALTER TABLE [{tableName}] ADD CONSTRAINT {primaryKeyDef.PrimaryKeyName} PRIMARY KEY ({string.Join(",", primaryKeyDef.PrimaryKeyFields.Select(x => "[" + x + "]"))})";
            ExecuteNonQuery(sql, null);
        }

        public void DeletePrimaryKey(string tableName, PrimaryKeyDefinition primaryKeyDef)
        {
            if (!CheckPrimaryKeyExistance(tableName, primaryKeyDef, out string primaryKeyName))
            {
                return;
            }
            try
            {
                string sql = $"ALTER TABLE [{tableName}] DROP CONSTRAINT [{primaryKeyDef.PrimaryKeyName}]";
                ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {

            }
        }

        public bool CheckPrimaryKeyExistance(string tableName, PrimaryKeyDefinition installPrimaryKeyDefinition, out string primaryKeyName)
        {
            //List<string> primaryKeys = GetPrimaryKeys(tableName);
            //for (int i = 0; i < fields.Length; i++)
            //{
            //    if (primaryKeys.Contains(fields[i]) == false)
            //    {
            //        return false;
            //    }
            //}
            //return true;
            PrimaryKeyDefinition userPrimaryKeyDefinition = GetPrimaryKey(tableName);
            primaryKeyName = null;
            if (userPrimaryKeyDefinition != null)
            {
                if (userPrimaryKeyDefinition.PrimaryKeyFields.Count == installPrimaryKeyDefinition.PrimaryKeyFields.Count
                     && userPrimaryKeyDefinition.PrimaryKeyFields.All(x => installPrimaryKeyDefinition.PrimaryKeyFields.Any(y => y == x)))
                {
                    primaryKeyName = userPrimaryKeyDefinition.PrimaryKeyName;
                    return true;
                }
            }
            return false;
        }


        #endregion

        public void Dispose()
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction = null;
            }
            //if (_command != null)
            //{
            //    _command.Dispose();
            //    _command = null;
            //}
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                _connection.Close();
                //_connection = null;
            }
        }
    }
}
