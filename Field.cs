namespace Hourin.Izuna;
public class Field {
    public string name {get; private set;}
    public FieldType type {get; private set;}

    public IO.FieldDTO ToDto()
    {
        return new IO.FieldDTO {
            name = name,
            type = type.ToString()
        };
    }

    public static Field FromDto(IO.FieldDTO dto)
    {
        Console.WriteLine(dto.type);
        return new Field(dto.name, FieldType.FromString(dto.type));
    }

    public Field(string name, DataType type)
    {
        this.name = name;
        this.type = new FieldType(type);
    }

    public Field(string name, FieldType type)
    {
        this.name = name;
        this.type = type;
    }

    public bool CompatibleWith(object data)
        => type.CompatibleWith(data);

    public override int GetHashCode()
    {
        return name.GetHashCode();
    }

    public static implicit operator int(Field f)
    {
        return f.GetHashCode();
    }
};

