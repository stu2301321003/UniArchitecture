using UniArchitecture.Students;

namespace UniArchitecture.Arrival;

public sealed class TeleportationArrival : IArrivalStrategy
{
    public void ArriveAt(IStudent student) =>
        Console.WriteLine($"{student.Name} се телепортира директно пред аудиторията – само лек дим остава.");
}
