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

    public static FieldType FromString(string s)
        => s switch {
            "Char" => new FieldType(DataType.Char),
            "ShortInt" => new FieldType(DataType.ShortInt),
            "Int" => new FieldType(DataType.Int),
            "Bool" => new FieldType(DataType.Bool),
            "String" => new FieldType(DataType.String),

            _ => throw new ArgumentException()
        };

    public override string ToString() => _kind.ToString();

    private DataType _kind;
};

