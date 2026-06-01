using UniArchitecture.Students;

namespace UniArchitecture.Arrival;

public sealed class RunningAndHoppingArrival : IArrivalStrategy
{
    public void ArriveAt(IStudent student) =>
        Console.WriteLine($"{student.Name} пристига тичайки и подскачайки – задъхан, но навреме.");
}
