namespace Hourin.Izuna;
public class Izuna {
    int AddField(Field f)
    {
        int hash = f.GetHashCode();
        _fields[hash] = f;
        return hash;
    }

    private Dictionary<int, Field> _fields = new();
    private HashSet<Record> _records = new();
};

