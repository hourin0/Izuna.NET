namespace Hourin.Izuna.IO;

public class RecordDTO {
    public Dictionary<int, object> data {get; set;} = new();
    public int? pk {get; set;} = new();
};

public class FieldDTO {
    required public string name {get; set;}
    required public FieldType type {get; set;}
};

public class IzunaDTO {
    public Dictionary<int, FieldDTO> fields {get; set;} = new();
    public Dictionary<int, RecordDTO> records {get; set;} = new();
    public int? pk {get; set;} = null;
};

