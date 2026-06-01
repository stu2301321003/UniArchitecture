using UniArchitecture.ExamTasks;

namespace UniArchitecture.Students.Decorators;

public sealed class SpeedWriting(IStudent inner) : StudentDecorator(inner)
{
    public override IReadOnlyList<string> Superpowers =>
        [.. Inner.Superpowers, "бързопис"];

    public override void Solve(IExamTask task)
    {
        Inner.Solve(task);
        Console.WriteLine($"  ✒️  {Name} включва бързопис – химикалката пуши.");
    }
}
