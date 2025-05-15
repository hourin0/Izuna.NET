namespace Hourin.Izuna;
public class Record {
    public Record Set(Field field, object data)
    {
        if (!field.CompatibleWith(data)) {
            throw new ArgumentException();
        }

        _data[field] = data;
        return this;
    }

    public object Get(Field field)
    {
        return _data.TryGetValue(field, out var value)
            ?value
            :throw new KeyNotFoundException();
    }

    private Dictionary<int, object> _data = new();
};

