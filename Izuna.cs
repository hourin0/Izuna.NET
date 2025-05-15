namespace Hourin.Izuna;
public class Izuna {
    public delegate bool FilterOpt(Record r);

    public Field AddField(Field f)
    {
        int hash = f.GetHashCode();
        _fields[hash] = f;
        return f;
    }

    public Izuna AddRecord(Record r)
    {
        _records.Add(r);
        return this;
    }

    public IEnumerable<Record> Select(FilterOpt cond)
        => _records.Where(r => cond(r));

    public IEnumerable<Record> Select() => _records;

    private Dictionary<int, Field> _fields = new();
    private HashSet<Record> _records = new();
};

