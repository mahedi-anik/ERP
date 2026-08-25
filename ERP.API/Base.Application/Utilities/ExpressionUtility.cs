using System.Linq.Expressions;
using System.Reflection;

namespace Base.Application.Extensions;

public static class ExpressionUtility
{
    public static string ToStringWithCapturedValues<T>(this Expression<Func<T, bool>>? expression)
    {
        if (expression is null)
        {
            return string.Empty;
        }

        var capturedValues = new Dictionary<string, object?>();

        var expressionVisitor = new ReplaceCapturedVariablesVisitor(capturedValues: capturedValues);

        expressionVisitor.Visit(node: expression);

        var expressionString = expression.ToString();

        if (capturedValues.Count != 0)
        {
            foreach (var item in capturedValues.Where(x => x.Value is not null))
            {
                var value_string = item.Value?.ToString();

                var expressionValue = value_string?.Replace(oldValue: "\"", newValue: string.Empty);

                if (expressionValue is not null)
                    expressionString = expressionString.Replace(
                        oldValue: item.Key,
                        newValue: expressionValue
                    );
            }
        }

        return expressionString.ToString();
    }

    public class ReplaceCapturedVariablesVisitor(Dictionary<string, object?> capturedValues)
        : ExpressionVisitor
    {
        protected override Expression VisitMember(MemberExpression node)
        {
            if (
                node.Expression is ConstantExpression constantExpression
                && node.Member is FieldInfo fieldInfo
            )
            {
                var capturedValue = fieldInfo.GetValue(obj: constantExpression.Value);

                if (!capturedValues.ContainsKey(key: node.ToString()) && capturedValue is not null)
                {
                    capturedValues.Add(
                        key: node.ToString(),
                        value: TypeConversionUtility.ConvertToTypeValue(
                            propertyName: node.Member.Name,
                            type: fieldInfo.FieldType,
                            value: capturedValue,
                            serialize: true
                        )
                    );
                }
            }

            return base.VisitMember(node: node);
        }
    }
}
