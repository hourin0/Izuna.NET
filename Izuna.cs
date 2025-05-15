namespace Hourin.Izuna;
public class Izuna {
    public int AddField(Field f)
    {
        int hash = f.GetHashCode();
        _fields[hash] = f;
        return hash;
    }

    public Izuna AddRecord(Record r)
    {
        _records.Add(r);
        return this;
    }

    public HashSet<Record> Select()
    {
        return _records;
    }

    private Dictionary<int, Field> _fields = new();
    private HashSet<Record> _records = new();
};

