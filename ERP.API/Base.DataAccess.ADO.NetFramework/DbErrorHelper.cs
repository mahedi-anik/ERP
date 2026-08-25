using System;
using System.Data.SqlClient;

namespace Base.DataAccess.ADO.NetFramework
{
    public class OleDBLockException : Exception
    {
        public OleDBLockException(string message, Exception ex) : base(message, ex)
        {
        }
        public OleDBLockException(Exception ex) : base(ex.Message, ex)
        {
        }
    }

    public class SqlDBLockException : Exception
    {
        public SqlDBLockException(string message, SqlException ex) : base(message, ex)
        {
        }
        public SqlDBLockException(SqlException ex) : base(ex.Message, ex)
        {
        }
    }

    public static class DbErrorHelper
    {
        public const int DB_RETRY_COUNT = 50; // probiere anzahl mal
        public const int DB_RETRY_WAIT = 500; // sekunden zwischen versuche
        public const int DB_RETRY_WAIT1 = 200; // sekunden zwischen versuche

        public static bool IsLockError(SqlException sqlex)
        {
            if (sqlex.Errors.Count == 0)
                return false;

            var error = sqlex.Errors[0];

            // check for
            bool lockError = false;
            if (error.Number == -99) //Not implemented
            {
                lockError = true;
            }

            return lockError;
        }

        public static bool IndexAlreadyExist(SqlException sqlex)
        {
            if (sqlex.Errors.Count == 0)
                return false;

            var error = sqlex.Errors[0];

            // check for
            //  2714 - 
            bool lockError = false;
            if (error.Number == 2714)
            {
                lockError = true;
            }

            return lockError;
        }

        public static Exception ThrowSQLException(SqlException sqlex, string optionalMessage)
        {
            if (IsLockError(sqlex))
                return new SqlDBLockException(sqlex.Message + " " + optionalMessage, sqlex);

            return sqlex;
        }
    }
}