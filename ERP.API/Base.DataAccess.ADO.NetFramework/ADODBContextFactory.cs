using System.Configuration;

namespace Base.DataAccess.ADO.NetFramework
{
    public static class ADODBContextFactory
    {
        private static object lockObject = new object();

        public static ADODBContext GetContext(string connectionString = null)
        {
            ADODBContext context = null;

            lock (lockObject)
            {
                if (connectionString == null)
                    connectionString = ConfigurationManager.ConnectionStrings["connStr"].ToString();

                context = new ADODBContext(connectionString);
                context.OpenConnection();
            }

            return context;
        }
    }
}