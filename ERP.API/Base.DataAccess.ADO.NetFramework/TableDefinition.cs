using System;
using System.Collections.Generic;

namespace Base.DataAccess.ADO.NetFramework
{
    public enum DBColumnType
    {
        //case "Boolean":
        //    return OleDbType.Boolean;
        Boolean = 0,
        //case "Byte":
        //    return OleDbType.TinyInt;
        TinyInt = 1,
        //case "Int16":
        //    return OleDbType.SmallInt;
        SmallInt = 2,
        //case "Int32":
        //case "Int64":
        //    return OleDbType.Integer;
        Integer = 3,
        BigInt = 4,
        //case "String":
        //case "Char":
        //    return OleDbType.WChar;
        WChar = 5, //It will be VarChar when we completely move to sql
        //case "Single":
        //        return OleDbType.Single;
        Single = 6, //This will be Float
        //case "Double":
        //    return OleDbType.Double;
        Double = 7,
        Decimal = 8,
        //case "DateTime":
        //    return OleDbType.DBDate;
        DBDate = 9, //This will be DateTime when we completely move to sql
        //case "Byte[]":
        //    return OleDbType.VarBinary;
        VarBinary = 10,
        DateTimeOffset = 11
    }

    public class IndexDataTable
    {
        public string TABLE_NAME { get; set; }
        public string INDEX_NAME { get; set; }
        public string COLUMN_NAME { get; set; }
        public bool PRIMARY_KEY { get; set; }
        public bool UNIQUE { get; set; }
        public bool CLUSTERED { get; set; }
    }

    public class TableDefinition
    {
        public string TableName { get; set; }
        public List<ColumnDefinition> ColumnDefinitions { get; set; }
        public List<IndexDefinition> indexDefinitions { get; set; }
        public PrimaryKeyDefinition PrimaryKeyDefinition { get; set; }

        public TableDefinition(string tableName)
        {
            TableName = tableName;
            ColumnDefinitions = new List<ColumnDefinition>();
            indexDefinitions = new List<IndexDefinition>();
            PrimaryKeyDefinition = new PrimaryKeyDefinition();
        }

        /*
        public string GenerateCreateTableSql()
        {
            StringBuilder sql = new StringBuilder();
            sql.Append($"CREATE TABLE {TableName} (");
            bool isFirst = true;
            List<string> primaryKeys = new List<string>();
            foreach (var column in ColumnDefinitions)
            {
                if (isFirst == false) sql.Append(",");
                isFirst = false;
                string columnType = ADODBContextHelper.ColumnDefinitionToOleDbTypeString(column);
                string unique = column.Unique && !column.Auto_Increament && !column.Primary_Key ? "UNIQUE" : string.Empty;
                //string autoIncreament = column.Auto_Increament ? $"IDENTITY({column.Auto_Increment_Seed}, {column.Auto_Increment_Step})" : string.Empty;
                string nullStr = !column.Is_Nullable && !column.Auto_Increament && !column.Primary_Key ? "NOT NULL" : string.Empty;

                sql.Append($"[{column.Column_Name}] {columnType} {nullStr} {unique} ");

                if (column.Primary_Key)
                {
                    primaryKeys.Add(column.Column_Name);
                    //string primary = $"CONSTRAINT PK_{column.Column_Name} PRIMARY KEY([{column.Column_Name}])";
                    //sql.Append(primary);
                }
            }
            sql.Append(")");

            return sql.ToString();
        }

        public string GenerateCreateTableIndexSql(IndexDefinition indexDefinition)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append($"CREATE INDEX [{indexDefinition.IndexName}] ON {TableName} (");
            bool isFirst = true;
            foreach (string indexColumnName in indexDefinition.IndexColumnNames)
            {
                if (isFirst == false) sql.Append(", ");
                isFirst = false;
                sql.Append(indexColumnName);
            }
            sql.Append(")");
            return sql.ToString();
        }*/
    }

    public class PrimaryKeyDefinition
    {
        public string TableName { get; set; }
        public string PrimaryKeyName { get; set; }
        public bool Auto_Increment { get; set; }
        public List<string> PrimaryKeyFields { get; set; }
    }

    public class IndexDefinition
    {
        public string IndexName { get; set; }
        public bool PRIMARY_KEY { get; set; }
        public bool UNIQUE { get; set; }
        public bool CLUSTERED { get; set; }
        public List<string> IndexColumnNames { get; set; }

        public IndexDefinition()
        {
            IndexColumnNames = new List<string>();
        }
    }

    public class ColumnDefinition
    {
        public string Column_Name { get; set; }
        public int Ordinal_Position { get; set; }
        public bool Is_Nullable { get; set; }
        public DBColumnType Data_Type { get; set; }
        public Type System_Type { get; set; }
        public int? Character_Maximum_Length { get; set; }
        public int? Numeric_Precision { get; set; }
        //public int COLUMN_FLAGS { get; set; }
        public bool Primary_Key { get; set; }
        public bool Auto_Increment { get; set; }
        public int Auto_Increment_Seed { get; set; }
        public int Auto_Increment_Step { get; set; }
        public bool Unique { get; set; }

        public ColumnDefinition()
        {
            Is_Nullable = true;
            Character_Maximum_Length = -1;
            Auto_Increment_Seed = 1;
            Auto_Increment_Step = 1;
        }
    }
}
