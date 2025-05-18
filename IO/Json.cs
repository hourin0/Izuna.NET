using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hourin.Izuna.IO;
public class IzunaJsonSe : IIzunaSe {
    public string SaveRecord(Record r)
        => JsonSerializer.Serialize(r.ToDto(), _opt);

    public string SaveField(Field f)
        => JsonSerializer.Serialize(f.ToDto(), _opt);

    public string SaveIzuna(Izuna i)
        => JsonSerializer.Serialize(i.ToDto(), _opt);

    public Record LoadRecord(string data)
    {
        var dto = JsonSerializer.Deserialize<RecordDTO>(data, _opt)
            ??throw new InvalidOperationException();
        return Record.FromDto(dto);
    }

    public Field LoadField(string data)
    {
        var dto = JsonSerializer.Deserialize<FieldDTO>(data, _opt)
            ??throw new InvalidOperationException();
        return Field.FromDto(dto);
    }

    public Izuna LoadIzuna(string data)
    {
        var dto = JsonSerializer.Deserialize<IzunaDTO>(data, _opt)
            ??throw new InvalidOperationException();
        return Izuna.FromDto(dto);
    }

    private JsonSerializerOptions _opt = new() {
        WriteIndented = true,
    };
};

