using System.Reflection;

namespace HaselTweaks.Utils;

public static class SeStringExpressionCompat
{
    private static readonly MethodInfo? PlaceholderMethod =
        typeof(ReadOnlySeExpression).GetMethod("TryGetPlaceholderExpression", [typeof(byte).MakeByRefType()])
        ?? typeof(ReadOnlySeExpression).GetMethod("TryGetPlaceholderExpression", [typeof(ExpressionType).MakeByRefType()]);

    private static readonly Type? PlaceholderType = PlaceholderMethod?.GetParameters()[0].ParameterType.GetElementType();

    private static readonly object? PlaceholderDefault = PlaceholderType is null ? null : CreateArgument(PlaceholderType);

    private static readonly MethodInfo? ParameterMethod =
        typeof(ReadOnlySeExpression).GetMethod("TryGetParameterExpression", [typeof(byte).MakeByRefType(), typeof(ReadOnlySeExpression).MakeByRefType()])
        ?? typeof(ReadOnlySeExpression).GetMethod("TryGetParameterExpression", [typeof(ExpressionType).MakeByRefType(), typeof(ReadOnlySeExpression).MakeByRefType()]);

    private static readonly Type? ParameterType = ParameterMethod?.GetParameters()[0].ParameterType.GetElementType();

    private static readonly object? ParameterDefault = ParameterType is null ? null : CreateArgument(ParameterType);

    public static bool TryGetPlaceholderExpressionCompat(this ReadOnlySeExpression expression, out ExpressionType expressionType)
    {
        expressionType = default;

        if (PlaceholderMethod is null || PlaceholderDefault is null)
            return false;

        var args = new object?[] { PlaceholderDefault };

        if (PlaceholderMethod.Invoke(expression, args) is not true)
            return false;

        expressionType = (ExpressionType)Convert.ToInt32(args[0]);
        return true;
    }

    public static bool TryGetParameterExpressionCompat(this ReadOnlySeExpression expression, out ExpressionType expressionType, out ReadOnlySeExpression operand)
    {
        expressionType = default;
        operand = default;

        if (ParameterMethod is null || ParameterDefault is null)
            return false;

        var args = new object?[] { ParameterDefault, default(ReadOnlySeExpression) };

        if (ParameterMethod.Invoke(expression, args) is not true)
            return false;

        expressionType = (ExpressionType)Convert.ToInt32(args[0]);
        operand = (ReadOnlySeExpression)args[1]!;
        return true;
    }

    private static object CreateArgument(Type type)
        => type.IsEnum ? Enum.ToObject(type, 0) : Activator.CreateInstance(type)!;
}
