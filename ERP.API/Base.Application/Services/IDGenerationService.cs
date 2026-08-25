using System.Data;
using System.Globalization;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.System;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Enums;
using Microsoft.Data.SqlClient;

namespace Base.Application.Services;

public class IDGenerationService(
    IBaseRepository<GlobalID> globalIdRepository,
    IBaseRepository<IDGenScheme> idGenSchemeRepository
) : IIDGenerationService
{
    #region GlobalID

    private bool IDGenSchemeExists(ModuleTypeEnum moduleID)
    {
        object value = globalIdRepository.ExecuteScalar<int>(
            $"SELECT MAX(IDSchemeID) Column1 FROM IDGenSchemes WHERE ModuleID={moduleID}"
        );
        if (value == null || value == DBNull.Value)
            return false;

        return true;
    }

    public async Task<int> GetCurrentID(
        string objectID,
        string itemID,
        DateTime? idForDate,
        int? idForMonth,
        int? idForYear
    )
    {
        string whereClause = string.Empty;

        if (idForDate != null && idForDate.Value != DateTime.MinValue)
            whereClause = string.Format(
                " AND IDForDate='{0}'",
                idForDate.Value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)
            );
        else
            whereClause = " AND IDForDate IS NULL";

        if (idForMonth != null && idForMonth.Value > 0)
            whereClause += string.Format(" AND IDForMonth={0}", idForMonth.Value);
        else
            whereClause += " AND IDForMonth IS NULL";

        if (idForYear != null && idForYear.Value > 0)
            whereClause += string.Format(" AND IDForYear={0}", idForYear.Value);
        else
            whereClause += " AND IDForYear IS NULL";

        string commandText =
            $"SELECT MAX(CurrentID) Column1 FROM GlobalID WHERE ObjectID='{objectID}' AND ItemID='{itemID}' {whereClause}";
        object currentID = await globalIdRepository.ExecuteRawSQL<RetVal<int>>(commandText);

        if (currentID == null || currentID == DBNull.Value)
            return 1;

        return Convert.ToInt32(currentID);
    }

    private int GetMaxID(
        string objectID,
        string itemID,
        DateTime? idForDate,
        int? idForMonth,
        int? idForYear
    )
    {
        object maxID = null;
        try
        {
            maxID = globalIdRepository.ExecuteScalar<int>(
                string.Format($"SELECT MAX({itemID}) Column1 FROM {objectID}")
            );
            if (maxID == null || maxID == DBNull.Value)
                maxID = 0;
        }
        catch { }

        return Convert.ToInt32(maxID) + 1;
    }

    private async Task SetCurrentID(
        bool isNew,
        string objectID,
        string itemID,
        DateTime? idForDate,
        int? idForMonth,
        int? idForYear,
        int currentID
    )
    {
        if (isNew)
        {
            await globalIdRepository.ExecuteRawCommand(
                $@"INSERT INTO GlobalID(ObjectID, ItemID, IDForYear, IDForMonth, IDForDate, CurrentID)
                                                 VALUES('{objectID}', '{itemID}', {idForYear}, {idForMonth}, '{idForDate.Value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)}', currentID)"
            );
        }
        else
        {
            string whereClause = string.Empty;
            if (idForDate != null && idForDate.Value != DateTime.MinValue)
                whereClause = string.Format(
                    " AND IDForDate='{0}'",
                    idForDate.Value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)
                );
            else
                whereClause = " AND IDForDate IS NULL";

            if (idForMonth != null && idForMonth.Value > 0)
                whereClause += string.Format(" AND IDForMonth={0}", idForMonth.Value);
            else
                whereClause += " AND IDForMonth IS NULL";

            if (idForYear != null && idForYear.Value > 0)
                whereClause += string.Format(" AND IDForYear={0}", idForYear.Value);
            else
                whereClause += " AND IDForYear IS NULL";

            await globalIdRepository.ExecuteRawCommand(
                $"UPDATE GlobalID SET CurrentID={currentID} WHERE ObjectID='{objectID}' AND ItemID='{itemID}' {whereClause}"
            );
        }
    }

    private int GetID(
        string objectID,
        string itemID,
        DateTime? idForDate,
        int? idForMonth,
        int? idForYear,
        int blockLength = 1
    )
    {
        int id = 0;
        SqlParameter[] p = new SqlParameter[]
        {
            new()
            {
                ParameterName = "@ObjectID",
                SqlDbType = SqlDbType.VarChar,
                Value = objectID,
                Direction = ParameterDirection.Input,
            },
            new()
            {
                ParameterName = "@ItemID",
                SqlDbType = SqlDbType.VarChar,
                Value = itemID,
                Direction = ParameterDirection.Input,
            },
            new()
            {
                ParameterName = "@IDForYear",
                SqlDbType = SqlDbType.Int,
                Value = idForYear ?? (object)DBNull.Value,
                Direction = ParameterDirection.Input,
            },
            new()
            {
                ParameterName = "@IDForMonth",
                SqlDbType = SqlDbType.Int,
                Value = idForMonth ?? (object)DBNull.Value,
                Direction = ParameterDirection.Input,
            },
            new()
            {
                ParameterName = "@IDForDate",
                SqlDbType = SqlDbType.Int,
                Value = idForDate ?? (object)DBNull.Value,
                Direction = ParameterDirection.Input,
            },
            new()
            {
                ParameterName = "@BlockLength",
                SqlDbType = SqlDbType.SmallInt,
                Value = blockLength,
                Direction = ParameterDirection.Input,
            },
            new()
            {
                ParameterName = "@NewID",
                SqlDbType = SqlDbType.Int,
                Value = id,
                Direction = ParameterDirection.Output,
            },
        };
        id = globalIdRepository.ExecuteScalar<int>(
            "[dbo].[GetID] @ObjectID, @ItemID, @IDForYear, @IDForMonth, @IDForDate, @BlockLength, @NewID",
            p
        );

        if (p[6].Value != null && p[6].Value != DBNull.Value)
            id = Convert.ToInt32(p[6].Value);

        return id;
    }

    private async Task<int> GetID(
        string objectID,
        string itemID,
        DateTime? daily,
        int? monthly,
        int? yearly,
        bool testPurpose,
        int blockLength = 1
    )
    {
        if (string.IsNullOrWhiteSpace(objectID))
            throw new Exception("ObjectID must be non null and non empty string.");

        if (string.IsNullOrWhiteSpace(itemID))
            throw new Exception("itemID must be non null and non empty string.");

        int newID = 0;
        try
        {
            if (testPurpose)
            {
                newID = await GetCurrentID(objectID, itemID, daily, monthly, yearly);
            }
            else
            {
                newID = GetID(objectID, itemID, daily, monthly, yearly, blockLength);
            }
        }
        catch (Exception e)
        {
            throw new Exception(e.Message, e);
        }

        return newID;
    }

    private string getValue(string tag, int? year, int? month, DateTime? date, string dateFmt)
    {
        string value = string.Empty;
        DateTime tmpDate = DateTime.Today;

        if (
            tag.ToUpper().Equals("{YEAR}")
            || tag.ToUpper().Equals("{YEAR2}")
            || tag.ToUpper().Equals("{YEAR4}")
        )
        {
            if (year != null && year.HasValue)
                tmpDate = new DateTime(year.Value, 1, 1);

            if (tag.EndsWith("2}"))
                value = tmpDate.ToString("yy");
            else
                value = tmpDate.ToString("yyyy");
        }
        else if (
            tag.ToUpper().Equals("{MONTH}")
            || tag.ToUpper().Equals("{MONTH1}")
            || tag.ToUpper().Equals("{MONTH2}")
            || tag.ToUpper().Equals("{MONTH3}")
        )
        {
            if (month != null && month.HasValue)
                tmpDate = new DateTime(tmpDate.Year, month.Value, 1);

            if (tag.ToUpper().EndsWith("3}"))
                value = tmpDate.ToString("MMM");
            else if (tag.ToUpper().EndsWith("2}"))
                value = tmpDate.ToString("MM");
            else
                value = tmpDate.Month.ToString("0");
        }
        else if (
            tag.ToUpper().Equals("{DAY}")
            || tag.ToUpper().Equals("{DAY1}")
            || tag.ToUpper().Equals("{DAY2}")
        )
        {
            if (date != null && date.HasValue)
                tmpDate = date.Value;

            if (tag.ToUpper().EndsWith("1}"))
                value = tmpDate.ToString("d");
            else
                value = tmpDate.ToString("dd");
        }
        else if (tag.ToUpper().StartsWith("{DATE}"))
        {
            if (date != null && date.HasValue)
                tmpDate = date.Value;

            if (string.IsNullOrEmpty(dateFmt))
                dateFmt = "ddMMyyyy";

            value = tmpDate.ToString(dateFmt);
        }

        return value;
    }

    private string pargeTag(string tag, int? year, int? month, DateTime? date, string dateFmt)
    {
        bool tagStart = false;
        string value = string.Empty;
        string curentTag = string.Empty;
        for (int i = 0; i < tag.Length; i++)
        {
            if (tag[i] == '{')
            {
                tagStart = true;
                curentTag = tag[i].ToString();
            }
            else if (tagStart)
            {
                curentTag += tag[i].ToString();
                if (tag[i] == '}')
                {
                    tagStart = false;
                    value += getValue(curentTag, year, month, date, dateFmt);
                }
            }
            else
            {
                value += tag[i].ToString();
            }
        }

        return value;
    }

    /*
    private IDataReader GetGlobalID(bool checkElse, string objectID, string itemID, DateTime? idForDate, int? idForMonth, int? idForYear, bool like)
    {
        string whereClause = string.Empty;

        if (!string.IsNullOrEmpty(objectID))
        {
            if (like)
                whereClause = SQLParser.TagSQL(whereClause) + string.Format("ObjectID LIKE '%{0}%'", objectID.Replace("'", "''"));
            else
                whereClause = SQLParser.TagSQL(whereClause) + SQLParser.MakeSQL("ObjectID=%s", objectID);
        }

        if (!string.IsNullOrEmpty(itemID))
        {
            if (like)
                whereClause = SQLParser.TagSQL(whereClause) + string.Format("ItemID LIKE '%{0}%'", itemID.Replace("'", "''"));
            else
                whereClause = SQLParser.TagSQL(whereClause) + SQLParser.MakeSQL("ItemID=%s", itemID);
        }

        if (idForDate != null && idForDate.Value != DateTime.MinValue)
            whereClause = SQLParser.TagSQL(whereClause) + string.Format("IDForDate='{0}'", idForDate.Value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture));
        else if (checkElse)
            whereClause = SQLParser.TagSQL(whereClause) + "IDForDate IS NULL";

        if (idForMonth != null && idForMonth.Value > 0)
            whereClause = SQLParser.TagSQL(whereClause) + string.Format("IDForMonth={0}", idForMonth.Value);
        else if (checkElse)
            whereClause = SQLParser.TagSQL(whereClause) + "IDForMonth IS NULL";

        if (idForYear != null && idForYear.Value > 0)
            whereClause = SQLParser.TagSQL(whereClause) + string.Format("IDForYear={0}", idForYear.Value);
        else if (checkElse)
            whereClause = SQLParser.TagSQL(whereClause) + "IDForYear IS NULL";
        if (checkElse)
            return _repository.ExecuteReader("SELECT * FROM GlobalID %q ORDER BY ObjectID ASC, ItemID ASC, IDForYear DESC, IDForMonth DESC, IDForDate DESC", whereClause);
        else
            return _repository.ExecuteReader(string.Format("SELECT ObjectID, ItemID, MAX(IDForYear) IDForYear, MAX(IDForMonth) IDForMonth, MAX(IDForDate) IDForDate, CurrentID"
              + "{0}FROM GlobalID %q{0}GROUP BY ObjectID, ItemID, CurrentID"
              + "{0}ORDER BY ObjectID ASC, ItemID ASC, IDForYear DESC, IDForMonth DESC, IDForDate DESC", Environment.NewLine), whereClause);
    }*/

    #region Generate ID

    public async Task<string> GenerateIDAsync(ModuleTypeEnum moduleID)
    {
        var generatedID = await GenerateIDAsync(
            moduleID,
            string.Empty,
            null,
            null,
            null,
            false,
            null
        );

        return generatedID;
    }

    public async Task<string> GenerateIDAsync(
        ModuleTypeEnum moduleID,
        int? year,
        int? month,
        DateTime? date,
        bool testPurpose,
        params object[] instances
    )
    {
        string generatedID = await GenerateIDAsync(
            moduleID,
            string.Empty,
            year,
            month,
            date,
            testPurpose,
            instances
        );
        return generatedID;
    }

    public async Task<string> GenerateIDAsync(
        ModuleTypeEnum moduleID,
        string replaceItemIDByThis,
        int? year,
        int? month,
        DateTime? date,
        bool testPurpose,
        params object[] instances
    )
    {
        string generatedID = string.Empty;

        try
        {
            #region Setup object

            IDGenScheme scheme = await idGenSchemeRepository.FindAsync(x => x.ModuleID == moduleID);

            if (
                scheme == null
                || string.IsNullOrWhiteSpace(scheme.ObjectID)
                || string.IsNullOrWhiteSpace(scheme.ItemID)
            )
                throw new DataException(
                    string.Format(
                        "There is no setup for module {0} to generate ID.",
                        moduleID.ToString()
                    )
                );

            if (!scheme.IsActive)
                throw new DataException(
                    string.Format("ID Setup for module {0} is discontinued.", moduleID.ToString())
                );

            if (
                instances != null
                && instances.Count() > 0
                && !string.IsNullOrWhiteSpace(scheme.InheritedObject)
                && !string.IsNullOrWhiteSpace(scheme.InheritedProperty)
            )
            {
                if (
                    instances.Count() != scheme.InheritedObject.Split(',').Length
                    || instances.Count() != scheme.InheritedProperty.Split(',').Length
                )
                    throw new DataException(
                        string.Format(
                            "Number comma separated object(s): {0} and property(ies): {1} do not same.",
                            scheme.InheritedObject,
                            scheme.InheritedProperty
                        )
                    );
            }

            #endregion

            #region Get NextID

            if (!string.IsNullOrEmpty(replaceItemIDByThis))
                scheme.ItemID = replaceItemIDByThis;

            int newID = 0;
            if (scheme.InitializePeriod == IDInitializePeriodEnum.Daily)
            {
                if (date != null && date.HasValue)
                    newID = await GetID(
                        scheme.ObjectID,
                        scheme.ItemID,
                        date,
                        null,
                        null,
                        testPurpose
                    );
                else
                    newID = await GetID(
                        scheme.ObjectID,
                        scheme.ItemID,
                        DateTime.Today,
                        null,
                        null,
                        testPurpose
                    );
            }
            else if (scheme.InitializePeriod == IDInitializePeriodEnum.Monthly)
            {
                if (month != null && month.HasValue)
                    newID = await GetID(
                        scheme.ObjectID,
                        scheme.ItemID,
                        null,
                        month.Value,
                        null,
                        testPurpose
                    );
                else
                    newID = await GetID(
                        scheme.ObjectID,
                        scheme.ItemID,
                        null,
                        (DateTime.Today.Year * 100 + DateTime.Today.Month),
                        null,
                        testPurpose
                    );
            }
            else if (scheme.InitializePeriod == IDInitializePeriodEnum.Yearly)
            {
                if (year != null && year.HasValue)
                    newID = await GetID(
                        scheme.ObjectID,
                        scheme.ItemID,
                        null,
                        null,
                        year.Value,
                        testPurpose
                    );
                else
                    newID = await GetID(
                        scheme.ObjectID,
                        scheme.ItemID,
                        null,
                        null,
                        DateTime.Today.Year,
                        testPurpose
                    );
            }
            else
            {
                newID = await GetID(scheme.ObjectID, scheme.ItemID, null, null, null, testPurpose);
            }

            #endregion

            #region Prefix
            if (!string.IsNullOrWhiteSpace(scheme.Prefix))
                generatedID = string.Format(
                    "{0}{1}",
                    pargeTag(scheme.Prefix, year, month, date, scheme.DateFormat),
                    scheme.Separator
                );

            #endregion

            #region Inherited object

            if (
                instances != null
                && instances.Count() > 0
                && !string.IsNullOrWhiteSpace(scheme.InheritedObject)
                && !string.IsNullOrWhiteSpace(scheme.InheritedProperty)
            )
            {
                string[] objects = scheme.InheritedObject.Split(',');
                string[] properties = scheme.InheritedProperty.Split(',');
                for (int idx = 0; idx < instances.Length; idx++)
                {
                    if (!instances[idx].GetType().Name.ToUpper().Equals(objects[idx].ToUpper()))
                        continue;

                    object value = instances[idx]
                        .GetType()
                        .GetProperty(properties[idx])
                        .GetValue(instances[idx], null);
                    decimal dValue = 0;
                    if (
                        value != null
                        && !value.ToString().StartsWith("0")
                        && Decimal.TryParse(value.ToString(), out dValue)
                    ) //&& Global.NumericFunctions.IsNumeric(value))
                    {
                        decimal rem = Convert.ToDecimal(value);
                        rem = (rem * 100) % 100;
                        if (rem > 0)
                            value = Convert.ToDecimal(value).ToString("0.00");
                        else
                            value = Convert.ToInt64(value).ToString("0");
                    }

                    if (value != null)
                        generatedID += string.Format("{0}{1}", value, scheme.Separator);
                }
                if (scheme.NotGenSerialNo)
                    generatedID = generatedID.Remove(generatedID.LastIndexOf(scheme.Separator), 1);
                objects = null;
                properties = null;
            }
            instances = null;

            #endregion

            #region Make serial
            if (!scheme.NotGenSerialNo)
            {
                if (string.IsNullOrWhiteSpace(scheme.SerialFormat))
                    generatedID += string.Format("{0}", newID);
                else
                    generatedID += string.Format("{0}", newID.ToString(scheme.SerialFormat));
            }
            #endregion

            #region Postfix

            if (!string.IsNullOrWhiteSpace(scheme.Postfix))
                generatedID += string.Format(
                    "{0}{1}",
                    scheme.Separator,
                    pargeTag(scheme.Postfix, year, month, date, scheme.DateFormat)
                );

            #endregion

            scheme = null;
        }
        catch (Exception e)
        {
            throw new Exception(e.Message, e);
        }

        return generatedID;
    }

    #endregion

    #endregion
}
