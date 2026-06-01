using UniArchitecture.Students;
using UniArchitecture.ExamTasks;

namespace UniArchitecture.University;

public sealed class University
{
    private static readonly Lazy<University> _instance = new(() => new University());

    public static University Instance => _instance.Value;

    public string Name => "Единственият и неповторим Университет";

    private University() { }

    public void Welcome(IStudent student) =>
        Console.WriteLine($"{student.Name} влиза в {Name}.");

    public void AdministerExam(IStudent student)
    {
        var task = ExamTaskFactory.CreateFor(student.Type);
        Console.WriteLine($"{student.Name} получава задача от тип \"{task.Kind}\".");
        student.Solve(task);
    }
}
