namespace Hourin.Izuna;
public class Izuna {
    public delegate bool FilterOpt(Record r);

    public Field AddField(Field f, bool is_primary=false)
    {
        int hash = f.GetHashCode();

        if (is_primary) {
            if (_pk != null)
                throw new ArgumentException();
            _pk = hash;
        }

        _fields[hash] = f;
        return f;
    }

    public Field FindField(string name)
        => _fields.Values.FirstOrDefault(f => f.name == name)
        ??throw new ArgumentOutOfRangeException();

    public Field FindField(int hash)
        => _fields.TryGetValue(hash, out var f)
        ?f
        :throw new ArgumentOutOfRangeException();

    public bool FieldPresent(int hash) => _fields.ContainsKey(hash);

    public bool FieldPresent(Field t) => FieldPresent(t.GetHashCode());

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
    private int? _pk = null;
};

