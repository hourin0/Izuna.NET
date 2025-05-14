namespace Hourin.Izuna;
public class Field {
    public string name {get; private set;}

    public Field(string name)
    {
        this.name = name;
    }

    public override int GetHashCode()
    {
        return name.GetHashCode();
    }
};

