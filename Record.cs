namespace Hourin.Izuna;
public class Record {
    public Record Set(int field, object data)
    {
        _data[field] = data;
        return this;
    }

    public object Get(int field)
    {
        return _data[field];
    }

    private Dictionary<int, object> _data = new();
};

