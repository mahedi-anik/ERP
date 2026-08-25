using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;

namespace Base.DataAccess.ADO.NetFramework
{
    public static class ADODBContextHelper
    {
        public static int SIZE_OF_MEMO_FIELD = 536870910;

        public static DBColumnType SystemTypeToDbType(Type type)
        {
            switch (type.Name)
            {
                case "Byte":
                    return DBColumnType.TinyInt;
                case "Boolean":
                    return DBColumnType.Boolean;
                case "Int16":
                    return DBColumnType.SmallInt;
                case "Int32":
                    return DBColumnType.Integer;
                case "Int64":
                    return DBColumnType.BigInt;
                case "Char":
                case "String":
                    return DBColumnType.WChar;
                case "Double":
                    return DBColumnType.Double;
                case "Decimal":
                    return DBColumnType.Decimal;
                case "DateTime":
                    return DBColumnType.DBDate;
                case "Single":
                    return DBColumnType.Single;
                case "Byte[]":
                    return DBColumnType.VarBinary;
                case "DateTimeOffset":
                    return DBColumnType.DateTimeOffset;
                default:
                    throw new NotImplementedException($"Error to convert from System.Type {type} to DBColumnType");
            }
        }

        public static List<T> MapDataReaderToList<T>(this IDataReader reader) where T : class
        {
            List<T> list = new List<T>();
            while (reader.Read())
            {
                list.Add(CreateObjectFromReader<T>(reader));
            }
            return list;
        }

        public static T MapDataReaderToObject<T>(this IDataReader reader) where T : class
        {
            T obj = default(T);
            if (reader.Read())
            {
                obj = CreateObjectFromReader<T>(reader);
            }
            return obj;
        }

        internal static T CreateObjectFromReader<T>(IDataReader reader) where T : class
        {
            T obj = Activator.CreateInstance<T>();
            PropertyInfo[] properties = obj.GetType().GetProperties();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);
                SetPropertyValue(obj, properties, columnName, reader[i]);
            }
            return obj;
        }

        private static void SetPropertyValue<T>(T obj, PropertyInfo[] properties, string columnName, object value)
        {
            PropertyInfo property;
            if (!object.Equals(value, DBNull.Value) && PropertyExists(properties, columnName, out property))
            {
                if (value.GetType() == typeof(byte[])) // Added to handle dossier fax message entity
                {
                    property.SetValue(obj, value, null);
                }
                else
                {
                    object ob = ConvertToTypeValue(property.PropertyType, (IConvertible)value);
                    property.SetValue(obj, ob, null);
                }
            }
        }

        private static bool PropertyExists(PropertyInfo[] properties, string columnName, out PropertyInfo property)
        {
            property = properties.FirstOrDefault(f => f.Name.ToLower() == columnName.ToLower());
            return property != null;
        }

        public static T ConvertToType<T>(this object value)
        {
            T returnValue;

            if (value is T variable)
                returnValue = variable;
            else
                try
                {
                    //Handling Nullable types i.e, int?, double?, bool? .. etc
                    if (Nullable.GetUnderlyingType(typeof(T)) != null)
                    {
                        TypeConverter conv = TypeDescriptor.GetConverter(typeof(T));
                        returnValue = (T)conv.ConvertFrom(value);
                    }
                    else
                    {
                        returnValue = (T)Convert.ChangeType(value, typeof(T));
                    }
                }
                catch (Exception)
                {
                    returnValue = default(T);
                }

            return returnValue;
        }

        public static object ConvertToTypeValue(Type type, IConvertible value)
        {
            if (Nullable.GetUnderlyingType(type) != null)
            {
                type = Nullable.GetUnderlyingType(type);
            }
            if (type.IsEnum)
            {
                return Enum.Parse(type, value.ToString(), true);
            }
            else if (type == typeof(short) || type == typeof(short?))
            {
                return value.ToInt16(null);
            }
            else if (type == typeof(ushort) || type == typeof(ushort?))
            {
                return value.ToUInt16(null);
            }
            else if (type == typeof(int) || type == typeof(int?))
            {
                return value.ToInt32(null);
            }
            else if (type == typeof(uint) || type == typeof(uint?))
            {
                return value.ToUInt32(null);
            }
            else if (type == typeof(long) || type == typeof(long?))
            {
                return value.ToInt64(null);
            }
            else if (type == typeof(ulong) || type == typeof(ulong?))
            {
                return value.ToUInt64(null);
            }
            else if (type == typeof(decimal) || type == typeof(decimal?))
            {
                return value.ToDecimal(null);
            }
            else if (type == typeof(double) || type == typeof(double?))
            {
                return value.ToDouble(null);
            }
            else if (type == typeof(float) || type == typeof(float?))
            {
                return value.ToSingle(null);
            }
            else if (type == typeof(bool) || type == typeof(bool?))
            {
                return value.ToBoolean(null);
            }
            else if (type == typeof(byte) || type == typeof(byte?))
            {
                return value.ToByte(null);
            }
            else if (type == typeof(sbyte) || type == typeof(sbyte?))
            {
                return value.ToSByte(null);
            }
            else if (type == typeof(char) || type == typeof(char?))
            {
                return value.ToChar(null);
            }
            else if (type == typeof(DateTime) || type == typeof(DateTime?))
            {
                return value.ToDateTime(null);
            }
            else if (type == typeof(string))
            {
                return value.ToString(null);
            }
            return null;
        }

        public static string ColumnDefinitionToSQLDbTypeString(ColumnDefinition columnDefinition)
        {
            DBColumnType type = columnDefinition.Data_Type;
            switch (type)
            {
                case DBColumnType.Boolean:
                    return "BIT";
                case DBColumnType.TinyInt:
                    //case DBColumnType.UnsignedTinyInt:
                    return "TinyInt";
                //case DBColumnType.UnsignedSmallInt:
                case DBColumnType.SmallInt:
                    return "SMALLINT";
                //case DBColumnType.UnsignedInt:
                case DBColumnType.Integer:
                    return columnDefinition.Auto_Increment ? $"IDENTITY({columnDefinition.Auto_Increment_Seed},{columnDefinition.Auto_Increment_Step})" : "INTEGER";
                case DBColumnType.BigInt:
                    //case DBColumnType.UnsignedBigInt:
                    return "BigInt";
                //case DBColumnType.Single:
                //    return "SINGLE";
                case DBColumnType.Single:
                case DBColumnType.Double:
                    //case DBColumnType.Numeric:
                    //case DBColumnType.VarNumeric:
                    //case DBColumnType.Currency:                
                    return "FLOAT"; //Float & DOUBLE are equivalent in AccessDB.So both will work for Access
                case DBColumnType.Decimal:
                    return "Decimal";
                //case DBColumnType.Binary:
                //    return $"BINARY({columnDefinition.Character_Maximum_Length})";
                //case DBColumnType.LongVarBinary:
                case DBColumnType.VarBinary:
                    return "VarBinary";
                //case DBColumnType.BSTR:
                //case DBColumnType.Char:
                //case DBColumnType.LongVarChar:
                //case DBColumnType.LongVarWChar:
                case DBColumnType.WChar:
                    //case DBColumnType.VarWChar:
                    //case DBColumnType.WChar:
                    return (columnDefinition.Character_Maximum_Length >= SIZE_OF_MEMO_FIELD ? "VARCHAR(MAX)" : $"VARCHAR({columnDefinition.Character_Maximum_Length})");
                //case DBColumnType.Date:
                //    return "DATE";
                //case DBColumnType.DBDate:
                //case DBColumnType.Filetime:
                case DBColumnType.DBDate:
                    return "DATETIME";
                //case DBColumnType.DBTime:
                //    return "TIME";
                //case DBColumnType.Guid:
                //    return "UNIQUEIDENTIFIER";
                default:
                    throw new NotImplementedException("Invalid DBColumnType: " + type);
            }
        }
    }
}