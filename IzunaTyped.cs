namespace Hourin.Izuna;
public class IzunaTyped<T> where T : new() {
    public delegate bool FilterOpt(T t);

    public IzunaTyped()
    {
        _table = new();

        var properties = typeof(T).GetProperties();
        foreach (var property in properties) {
            var name = property.Name;
            var type = FieldType.FromType(property.PropertyType);
            _table.AddField(new Field(name, type));
        }
    }

    public IzunaTyped<T> AddRecord(T r)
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

            record.Set(_table.FindField(name), value);
        }

        _table.AddRecord(record);
        return this;
    }

    public T ConvertFrom(Record r)
    {
        T obj = new T();
        var props = typeof(T).GetProperties();

        foreach (var prop in props) {
            var name = prop.Name;
            Field field = _table.FindField(name);
            object? value = r.Get(field);

            if (value != null && prop.CanWrite) {
                var converted = Convert.ChangeType(
                    value,
                    prop.PropertyType);
                prop.SetValue(obj, converted);
            }
            else
                throw new ArgumentException();
        }

        return obj;
    }

    public int Delete(FilterOpt cond)
        => _table.Delete(r => cond(ConvertFrom(r)));

    public void DeleteByPk(object value)
        => _table.DeleteByPk(value);

    public T FindByPk(object value)
    {
        return ConvertFrom(_table.FindByPk(value));
    }

    public T? TryFindByPk(object value)
    {
        Record? r = _table.TryFindByPk(value);
        return (r != null)?ConvertFrom(r):default;
    }

    public IEnumerable<T> Select()
    {
        return _table.Select()
            .Select(r => ConvertFrom(r));
    }

    public IEnumerable<T> Select(FilterOpt cond)
    {
        return _table.Select(r => cond(ConvertFrom(r)))
            .Select(r => ConvertFrom(r));
    }

    private Izuna _table;
}

