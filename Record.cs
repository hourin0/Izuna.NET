namespace Hourin.Izuna;
public class Record {
    public Record Set(Field field, object data)
    {
        if (!field.CompatibleWith(data))
            throw new ArgumentException();

        _data[field] = data;
        return this;
    }

    public object Get(Field field)
        => _data.TryGetValue(field, out var value)
        ?value
        :throw new KeyNotFoundException();

    public T Get<T>(Field field)
        => _data.TryGetValue(field, out var value)
        ?(T)value
        :throw new KeyNotFoundException();

    public object? TryGet(Field field)
        => _data.TryGetValue(field, out var value)
        ?value
        :null;

    public T? TryGet<T>(Field field)
        => _data.TryGetValue(field, out var value)
        ?(T)value
        :default;

    public override int GetHashCode()
    {
        return (_pk == null)
            ?_data.GetHashCode()
            :_data[(int)_pk].GetHashCode();
    }

    private Dictionary<int, object> _data = new();
    private int? _pk = null;
};

