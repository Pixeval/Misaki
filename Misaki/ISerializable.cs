namespace Misaki;

public interface ISerializable : IMisakiModel
{
    string Serialize();

    string SerializeKey { get; }
}
