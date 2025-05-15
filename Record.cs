namespace Hourin.Izuna;
public class Record {
    Record Set(int field, object data)
    {
        _data[field] = data;
        return this;
    }

    object Get(int field)
    {
        return _data[field];
    }

    private Dictionary<int, object> _data = new();
};

