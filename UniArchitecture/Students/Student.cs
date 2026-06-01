using UniArchitecture.Arrival;
using UniArchitecture.ExamTasks;

namespace UniArchitecture.Students;

public class Student(string name, StudentType type, IArrivalStrategy arrival) : IStudent
{
    public string Name { get; } = name;
    public StudentType Type { get; } = type;
    public virtual IReadOnlyList<string> Superpowers => [];

    public void ArriveAtUniversity() => arrival.ArriveAt(this);

    public virtual void Solve(IExamTask task)
    {
        Console.WriteLine($"  {Name} чете условието: \"{task.Describe()}\"");
        Console.WriteLine($"  {Name} се захваща със задачата без специални суперсили.");
    }
}
