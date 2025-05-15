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
        int hash = r.GetHashCode();
        if (_pk != null) {
            var key = r.TryGet(FindField((int)_pk));
            if (key == null)
                throw new ArgumentNullException();
            hash = key.GetHashCode();
        }

        _records[hash] = r;
        return this;
    }

    public IEnumerable<Record> Select(FilterOpt cond)
        => _records.Values.Where(r => cond(r));

    public IEnumerable<Record> Select() => _records.Values;

    private Dictionary<int, Field> _fields = new();
    private Dictionary<int, Record> _records = new();
    private int? _pk = null;
};

