// TODO: think of a better name combination for these enum and class.
namespace Hourin.Izuna;
public class FieldType {
    public FieldType(DataType k)
    {
        _kind = k;
    }

    public bool CompatibleWith(object data)
        => _kind switch {
            DataType.Int => data is int,
            DataType.Boolean => data is bool,
            DataType.String => data is string,
            _ => false,
        };

    public static FieldType FromType(System.Type type)
        // Why won't this let me use typeof(T)
        => type switch {
            var t when t == typeof(int) => new FieldType(DataType.Int),
            var t when t == typeof(bool) => new FieldType(DataType.Boolean),
            var t when t == typeof(string) =>
                new FieldType(DataType.String),
            _ => throw new ArgumentException()
        };

    private DataType _kind;
};

public enum DataType {
    Int,
    Boolean,
    String,
};

