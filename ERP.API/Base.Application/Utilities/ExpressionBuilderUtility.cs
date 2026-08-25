using System.Linq.Expressions;
using System.Text;
using Base.Domain.Entities.System;
using Base.Domain.Enums;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace Base.Application.Utilities;

/// <summary>
/// Enables the efficient, dynamic composition of query predicates.
/// </summary>
public static class ExpressionBuilderUtility
{
    /// <summary>
    /// Creates a predicate that evaluates to true.
    /// </summary>
    public static Expression<Func<T, bool>> True<T>()
    {
        return param => true;
    }

    /// <summary>
    /// Creates a predicate that evaluates to false.
    /// </summary>
    public static Expression<Func<T, bool>> False<T>()
    {
        return param => false;
    }

    /// <summary>
    /// Creates a predicate expression from the specified lambda expression.
    /// </summary>
    public static Expression<Func<T, bool>> Create<T>(Expression<Func<T, bool>> predicate)
    {
        return predicate;
    }

    /// <summary>
    /// Combines the first predicate with the second using the logical "and".
    /// </summary>
    public static Expression<Func<T, bool>> And<T>(
        this Expression<Func<T, bool>> first,
        Expression<Func<T, bool>> second
    )
    {
        if (first == null)
            return second;

        return first.Compose(second, Expression.AndAlso);
    }

    /// <summary>
    /// Combines the first predicate with the second using the logical "or".
    /// </summary>
    public static Expression<Func<T, bool>> Or<T>(
        this Expression<Func<T, bool>> first,
        Expression<Func<T, bool>> second
    )
    {
        if (first == null)
            return second;

        return first.Compose(second, Expression.OrElse);
    }

    /// <summary>
    /// Negates the predicate.
    /// </summary>
    public static Expression<Func<T, bool>> Not<T>(this Expression<Func<T, bool>> expression)
    {
        var negated = Expression.Not(expression.Body);
        return Expression.Lambda<Func<T, bool>>(negated, expression.Parameters);
    }

    /// <summary>
    /// Combines the first expression with the second using the specified merge function.
    /// </summary>
    static Expression<T> Compose<T>(
        this Expression<T> first,
        Expression<T> second,
        Func<Expression, Expression, Expression> merge
    )
    {
        // zip parameters (map from parameters of second to parameters of first)
        var map = first
            .Parameters.Select((f, i) => new { f, s = second.Parameters[i] })
            .ToDictionary(p => p.s, p => p.f);

        // replace parameters in the second lambda expression with the parameters in the first
        var secondBody = ParameterRebinder.ReplaceParameters(map, second.Body);

        // create a merged lambda expression with parameters from the first expression
        return Expression.Lambda<T>(merge(first.Body, secondBody), first.Parameters);
    }

    public static async Task<Expression<Func<T, bool>>> GetExpression<T>(
        this List<FilterData> filters
    )
    {
        var stringBuilder = new StringBuilder();
        string sign = string.Empty;
        var listCount = 0;

        filters.ForEach(f =>
        {
            if (f.ConditionType == null)
                f.ConditionType = FilterConditionType.And;
        });

        foreach (
            FilterData filter in filters
                .OrderBy(o => o.ConditionType)
                .ThenBy(o => o.BatchId)
                .ThenBy(o => o.Sequence)
        )
        {
            #region Validation

            if (
                filter.ComparisionType != ComparisonTypeEnum.IsNull
                && filter.ComparisionType != ComparisonTypeEnum.IsNotNull
                && (
                    filter.ValueOne == null || string.IsNullOrWhiteSpace(filter.ValueOne.ToString())
                )
            )
            {
                continue;
            }
            if (
                filter.ComparisionType == ComparisonTypeEnum.GreaterThan
                || filter.ComparisionType == ComparisonTypeEnum.LessThan
                || filter.ComparisionType == ComparisonTypeEnum.GreaterOrEqualTo
                || filter.ComparisionType == ComparisonTypeEnum.LessOrEqualTo
            )
            {
                double result;
                if (!double.TryParse(filter.ValueOne, out result))
                    continue;
            }

            #endregion

            if (filter.ValueOne != null && filter.ValueOne is string)
            {
                filter.ValueOne = string.Format("\"{0}\"", filter.ValueOne);
            }
            if (filter.ValueTwo != null && filter.ValueTwo is string)
            {
                filter.ValueTwo = string.Format("\"{0}\"", filter.ValueTwo);
            }

            switch (filter.ComparisionType)
            {
                case ComparisonTypeEnum.EqualTo:
                case ComparisonTypeEnum.IsNull:
                    sign = "==";
                    break;
                case ComparisonTypeEnum.GreaterThan:
                    sign = ">";
                    break;
                case ComparisonTypeEnum.LessThan:
                    sign = "<";
                    break;
                case ComparisonTypeEnum.GreaterOrEqualTo:
                    sign = ">=";
                    break;
                case ComparisonTypeEnum.LessOrEqualTo:
                    sign = "<=";
                    break;
                case ComparisonTypeEnum.NotEqualTo:
                case ComparisonTypeEnum.IsNotNull:
                    sign = "!=";
                    break;
            }
            if (stringBuilder.Length == 0)
                stringBuilder.Append("f => ");
            if (
                filter.ConditionType == FilterConditionType.Or
                && filters.GetTotalFiltersInSingleBatch(filter.BatchId) > 1
            )
            {
                if (filter.Sequence == 1)
                {
                    if (stringBuilder.Length > 5)
                        stringBuilder.Append(" && ");
                    stringBuilder.Append("(");
                }
                else
                    stringBuilder.Append(" || ");
            }
            else if (stringBuilder.Length > 5)
                stringBuilder.Append(" && ");

            if (filter.ValueOne.GetType() == typeof(bool))
            {
                filter.ValueOne = filter.ValueOne.ToString().ToLower();
            }

            if (filter.ComparisionType == ComparisonTypeEnum.Between)
                stringBuilder.Append(
                    string.Format(
                        "f.{0} >= {1} && f.{0} <= {2}",
                        filter.PropertyName,
                        filter.ValueOne,
                        filter.ValueTwo
                    )
                );
            else if (
                filter.ComparisionType == ComparisonTypeEnum.Contains
                || filter.ComparisionType == ComparisonTypeEnum.DoesNotContain
            )
            {
                if (filter.ComparisionType == ComparisonTypeEnum.DoesNotContain)
                    stringBuilder.Append("!");
                stringBuilder.Append(
                    string.Format("f.{0}.Contains({1})", filter.PropertyName, filter.ValueOne)
                );
            }
            else if (filter.ComparisionType == ComparisonTypeEnum.ContainsInList)
            {
                listCount++;
                stringBuilder.Insert(
                    0,
                    string.Format("var list{0} = {1}.Split(','); ", listCount, filter.ValueOne)
                );
                stringBuilder.Append(
                    string.Format(
                        "list{0}.Select(int.Parse).ToList().Contains((int)f.{1})",
                        listCount,
                        filter.PropertyName
                    )
                );
            }
            else
                stringBuilder.Append(
                    string.Format(
                        "f.{0} {1} {2}",
                        filter.PropertyName,
                        sign,
                        (
                            filter.ComparisionType == ComparisonTypeEnum.IsNull
                            || filter.ComparisionType == ComparisonTypeEnum.IsNotNull
                        )
                            ? "null"
                            : filter.ValueOne
                    )
                );

            if (
                filter.ConditionType == FilterConditionType.Or
                && filter.Sequence > 1
                && filter.Sequence == filters.GetTotalFiltersInSingleBatch(filter.BatchId)
            )
                stringBuilder.Append(")");
        }

        if (stringBuilder.Length == 0)
            stringBuilder.Append("f => 1 == 1");
        var options = ScriptOptions
            .Default.AddReferences(typeof(T).Assembly)
            .WithImports("System.Linq");
        Expression<Func<T, bool>> filterExpression = await CSharpScript.EvaluateAsync<
            Expression<Func<T, bool>>
        >(stringBuilder.ToString(), options);
        return filterExpression;
    }

    private static short GetTotalFiltersInSingleBatch(this List<FilterData> filters, string batchId)
    {
        return (short)
            filters
                .Where(w => w.ConditionType == FilterConditionType.Or && w.BatchId == batchId)
                .Count();
    }

    class ParameterRebinder : ExpressionVisitor
    {
        readonly Dictionary<ParameterExpression, ParameterExpression> map;

        ParameterRebinder(Dictionary<ParameterExpression, ParameterExpression> map)
        {
            this.map = map ?? [];
        }

        public static Expression ReplaceParameters(
            Dictionary<ParameterExpression, ParameterExpression> map,
            Expression exp
        )
        {
            return new ParameterRebinder(map).Visit(exp);
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            if (map.TryGetValue(node, out ParameterExpression? replacement))
            {
                node = replacement;
            }

            return base.VisitParameter(node);
        }
    }
}
