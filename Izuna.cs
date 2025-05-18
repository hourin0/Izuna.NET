namespace Hourin.Izuna;
public class Izuna {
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

    public void PrimaryKey(string name)
    {
        if (_pk != null)
            throw new ArgumentException();
        _pk = name.GetHashCode();
    }

    public void PrimaryKey(int hash)
    {
        if (_pk != null)
            throw new ArgumentException();
        _pk = hash;
    }

    public void PrimaryKey(Field f)
    {
        if (_pk != null)
            throw new ArgumentException();
        _pk = f.GetHashCode();
    }

    public Field FindField(string name)
        => _fields.Values.FirstOrDefault(f => f.name == name)
        ??throw new ArgumentOutOfRangeException();

    public Field FindField(int hash)
        => _fields.TryGetValue(hash, out var f)
        ?f
        :throw new ArgumentOutOfRangeException();

    public bool FieldPresent(string name)
        => _fields.ContainsKey(name.GetHashCode());

    public bool FieldPresent(int hash)
        => _fields.ContainsKey(hash);

    public bool FieldPresent(Field t)
        => FieldPresent(t.GetHashCode());

    private bool _IsDefaultVal(object val)
    {
        var type = val.GetType();
        return val.Equals(Activator.CreateInstance(type));
    }

    public Izuna AddRecord(Record r)
    {
        int hash = RecordHash(r);

        _records[hash] = r;
        return this;
    }

    public Record? TryFindByPk(object value)
    {
        if (_pk == null)
            throw new ArgumentNullException();

        int hash = value.GetHashCode();
        _records.TryGetValue(hash, out var record);
        return record;
    }

    public Record FindByPk(object value)
    {
        if (_pk == null)
            throw new ArgumentNullException();

        int hash = value.GetHashCode();
        if (_records.TryGetValue(hash, out var record))
            return record;
        throw new ArgumentOutOfRangeException();
    }

    public object GetPkVal(Record r)
    {
        if (_pk == null)
            throw new ArgumentNullException();
        return r.Get(FindField((int)_pk));
    }

    public object? TryGetPkVal(Record r)
    {
        if (_pk == null)
            return null;
        return r.TryGet(FindField((int)_pk));
    }

    public int RecordHash(Record r)
    {
        int hash = r.GetHashCode();
        if (_pk != null)
            hash = GetPkVal(r).GetHashCode();
        return hash;
    }

    public int Delete(IEnumerable<Record> rs)
    {
        int count = 0;
        foreach (var r in rs) {
            var hash = RecordHash(r);
            _records.Remove(hash);
            count++;
        }
        return count;
    }

    public bool Delete(Record r)
    {
        var hash = RecordHash(r);
        return _records.Remove(hash);
    }

    public void DeleteByPk(object value)
    {
        if (_pk == null)
            throw new ArgumentNullException();

        int hash = value.GetHashCode();
        if (_records.TryGetValue(hash, out var _))
            _records.Remove(hash);
    }

    public Izuna UpdatePk(object key, Field field, object data)
    {
        if (!_records.TryGetValue(key.GetHashCode(), out var r))
            return this;
        r.Set(field, data);
        _records[key.GetHashCode()] = r;
        return this;
    }

    public Izuna UpdatePkMult(object key, Dictionary<Field, object> v)
    {
        // Praying that the compiler automatically inlines these things.
        foreach (var (field, value) in v)
            UpdatePk(key, field, value);
        return this;
    }

    public int Update(IEnumerable<Record> rs, Field field, object data)
    {
        int count = 0;
        foreach (var r in rs) {
            int hash = RecordHash(r);
            _records[hash].Set(field, data);
            count++;
        }
        return count;
    }

    public int UpdateMult(
        IEnumerable<Record> rs,
        Dictionary<Field, object> v)
    {
        int count = 0;
        foreach (var r in rs) {
            int hash = RecordHash(r);
            foreach (var (field, val) in v)
                _records[hash].Set(field, val);
            count++;
        }
        return count;
    }

    public IEnumerable<Record> Records() => _records.Values;

    private Dictionary<int, Field> _fields = new();
    private Dictionary<int, Record> _records = new();
    private int? _pk = null;
};

