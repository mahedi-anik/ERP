using System.Data;

namespace Base.Application.Utilities;

public static class DataTableUtility
{
    //public static DataTable ToDataTable<T>(T item)
    //{
    //    var dataTable = new DataTable(typeof(T).Name);
    //    var properties = typeof(T).GetProperties();

    //    foreach (var prop in properties)
    //    {
    //        dataTable.Columns.Add(
    //            prop.Name,
    //            Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType
    //        );
    //    }

    //    var row = dataTable.NewRow();
    //    foreach (var prop in properties)
    //    {
    //        row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
    //    }

    //    dataTable.Rows.Add(row);

    //    return dataTable;
    //}

    public static DataTable ToDataTable<T>(IEnumerable<T> items)
    {
        var dataTable = new DataTable(typeof(T).Name);
        var properties = typeof(T).GetProperties();

        foreach (var prop in properties)
        {
            dataTable.Columns.Add(
                prop.Name,
                Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType
            );
        }

        foreach (var item in items)
        {
            var row = dataTable.NewRow();
            foreach (var prop in properties)
            {
                row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
            }
            dataTable.Rows.Add(row);
        }

        return dataTable;
    }
}
