namespace Hourin.Izuna;
public class Izuna {
    public delegate bool FilterOpt(Record r);

    public static Izuna From<T>()
    {
        Izuna table = new();

        var properties = typeof(T).GetProperties();
        foreach (var property in properties) {
            var name = property.Name;
            var type = FieldType.FromType(property.PropertyType);
            table.AddField(new Field(name, type));
        }

        return table;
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

    public Izuna AddFrom<T>(T r)
    {
        Record record = new();

        // This probably will never happen, but I gotta silence
        // the compiler somehow.
        if (r == null)
            return this;

        var props = r.GetType().GetProperties();
        foreach (var prop in props) {
            var name = prop.Name;
            var value = prop.GetValue(r);

            if (value == null)
                throw new ArgumentNullException();

            record.Set(FindField(name), value);
        }

        return AddRecord(record);
    }

    public T ConvertTo<T>(Record r) where T : new()
    {
        T obj = new T();
        var props = typeof(T).GetProperties();

        foreach (var prop in props) {
            var name = prop.Name;
            Field field = FindField(name);
            object? value = r.Get(field);

            if (value != null && prop.CanWrite)
                prop.SetValue(obj, Convert.ChangeType(value, prop.PropertyType));
            else
                throw new ArgumentException();
        }

        return obj;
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

    public int Delete(FilterOpt cond)
    {
        var list = _records.Where(r => cond(r.Value)).ToList();
        foreach (var item in list)
            _records.Remove(item.Key);
        return list.Count;
    }

    public void DeleteByPk(object value)
    {
        if (_pk == null)
            throw new ArgumentNullException();

        int hash = value.GetHashCode();
        if (_records.TryGetValue(hash, out var _))
            _records.Remove(hash);
    }

    public IEnumerable<Record> Select(FilterOpt cond)
        => _records.Values.Where(r => cond(r));

    public IEnumerable<Record> Select() => _records.Values;

    private Dictionary<int, Field> _fields = new();
    private Dictionary<int, Record> _records = new();
    private int? _pk = null;
};

