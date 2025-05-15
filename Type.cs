// TODO: think of a better name combination for these enum and class.
namespace Hourin.Izuna;

public enum DataType {
    Char,
    ShortInt,
    Int,
    Boolean,
    Bool = Boolean,
    String,
};

public class FieldType {
    public FieldType(DataType k)
    {
        _kind = k;
    }

    public bool CompatibleWith(object data)
        => _kind switch {
            DataType.Char => data is char,
            DataType.ShortInt => data is short,
            DataType.Int => data is int,
            DataType.Boolean => data is bool,
            DataType.String => data is string,
            _ => false,
        };

    public static FieldType FromType(System.Type type)
        // Why won't this let me use typeof(T)
        => type switch {
            var t when t == typeof(char) => new FieldType(DataType.Char),
            var t when t == typeof(short) => new FieldType(DataType.ShortInt),
            var t when t == typeof(int) => new FieldType(DataType.Int),
            var t when t == typeof(bool) => new FieldType(DataType.Bool),
            var t when t == typeof(string) =>
                new FieldType(DataType.String),
            _ => throw new ArgumentException()
        };

    public static implicit operator DataType(FieldType f)
    {
        return f._kind;
    }

    public static implicit operator FieldType(DataType d)
    {
        return new FieldType(d);
    }

    private DataType _kind;
};

