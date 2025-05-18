namespace Hourin.Izuna;
public class Izuna {
    public IO.IzunaDTO ToDto()
    {
        return new IO.IzunaDTO {
            pk = _pk,
            fields = _fields.ToDictionary(
                r => r.Key,
                r => r.Value.ToDto()
            ),
            records = _records.ToDictionary(
                r => r.Key,
                r => r.Value.ToDto()
            )
        };
    }

    public static Izuna FromDto(IO.IzunaDTO dto)
    {
        var izn = new Izuna();
        izn._records = dto.records.ToDictionary(
            r => r.Key,
            r => Record.FromDto(r.Value)
        );
        izn._fields = dto.fields.ToDictionary(
            r => r.Key,
            r => Field.FromDto(r.Value)
        );
        izn._pk = dto.pk;
        return izn;
    }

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

    public void PrimaryKey(int hash)
    {
        if (_pk != null)
            throw new ArgumentException();
        _pk = hash;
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

    public Izuna UpdatePk(object key, params (Field f, object v)[] u)
        => UpdatePk(key, u.ToDictionary());

    public Izuna UpdatePk(object key, Dictionary<Field, object> v)
    {
        if (!_records.TryGetValue(key.GetHashCode(), out var r))
            return this;

        foreach (var (field, value) in v) {
            r.Set(field, value);
            _records[key.GetHashCode()] = r;
        }
        return this;
    }

    public int Update(
        IEnumerable<Record> rs,
        params (Field f, object v)[] u)
        => Update(rs, u.ToDictionary());

    public int Update(
        IEnumerable<Record> rs,
        Dictionary<Field, object> v)
    {
        int count = 0;

        foreach (var r in rs) {
            int hash = RecordHash(r);
            if (!_records.ContainsKey(hash))
                continue;

            foreach (var (field, val) in v)
                _records[hash].Set(field, val);

            count++;
        }

        return count;
    }

    internal Dictionary<int, Record> _RawRecords() => _records;
    internal Dictionary<int, Field> _RawFields() => _fields;

    public IEnumerable<Record> Records() => _records.Values;

    private Dictionary<int, Field> _fields = new();
    private Dictionary<int, Record> _records = new();
    private int? _pk = null;
};

