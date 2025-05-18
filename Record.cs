namespace Hourin.Izuna;
public class Record {
    public IO.RecordDTO ToDto()
    {
        return new IO.RecordDTO {
            data = _data,
        };
    }

    public static Record FromDto(IO.RecordDTO dto)
    {
        var r = new Record();
        r._data = dto.data;
        return r;
    }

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

    private Dictionary<int, object> _data = new();
};

