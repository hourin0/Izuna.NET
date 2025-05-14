namespace Hourin.Izuna;
public class Record {
    void Set(int field, object data)
    {
        _data[field] = data;
    }

    object Get(int field)
    {
        return _data[field];
    }

    private Dictionary<int, object> _data = new();
};

