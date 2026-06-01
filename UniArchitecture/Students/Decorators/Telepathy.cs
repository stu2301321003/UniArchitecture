using UniArchitecture.ExamTasks;

namespace UniArchitecture.Students.Decorators;

public sealed class Telepathy(IStudent inner) : StudentDecorator(inner)
{
    public override IReadOnlyList<string> Superpowers =>
        [.. Inner.Superpowers, "телепатия"];

    public override void Solve(IExamTask task)
    {
        Console.WriteLine($"  🧠 {Name} чете мислите на отличника от първия чин.");
        Inner.Solve(task);
    }
}
