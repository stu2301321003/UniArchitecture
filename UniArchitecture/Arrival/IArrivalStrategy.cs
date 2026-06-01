using UniArchitecture.Students;

namespace UniArchitecture.Arrival;

public interface IArrivalStrategy
{
    void ArriveAt(IStudent student);
}
