namespace Hourin.Izuna;
public class Field {
    public enum Type {
        Int,
        Boolean,
        String,
    };

    public string name {get; private set;}
    public Type type {get; private set;}

    public Field(string name, Type type)
    {
        this.name = name;
        this.type = type;
    }

    public bool CompatibleWith(object data)
    {
        return type switch {
            Type.Int => data is int,
            Type.Boolean => data is bool,
            Type.String => data is string,
            _ => false,
        };
    }

    public override int GetHashCode()
    {
        return name.GetHashCode();
    }

    public static implicit operator int(Field f)
    {
        return f.GetHashCode();
    }
};

