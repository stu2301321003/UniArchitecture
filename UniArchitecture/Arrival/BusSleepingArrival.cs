using UniArchitecture.Students;

namespace UniArchitecture.Arrival;

public sealed class BusSleepingArrival : IArrivalStrategy
{
    public void ArriveAt(IStudent student) =>
        Console.WriteLine($"{student.Name} се събужда в автобуса на последната спирка и хуква към входа.");
}
