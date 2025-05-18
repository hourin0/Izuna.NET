namespace Hourin.Izuna.IO;
public interface IIzunaSe {
    string SaveRecord(Record record);
    string SaveField(Field field);
    string SaveIzuna(Izuna izuna);

    Record LoadRecord(string data);
    Field LoadField(string data);
    Izuna LoadIzuna(string data);
};

