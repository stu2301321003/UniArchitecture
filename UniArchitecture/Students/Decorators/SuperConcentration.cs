using UniArchitecture.ExamTasks;

namespace UniArchitecture.Students.Decorators;

public sealed class SuperConcentration(IStudent inner) : StudentDecorator(inner)
{
    public override IReadOnlyList<string> Superpowers =>
        [.. Inner.Superpowers, "свръхконцентрация"];

    public override void Solve(IExamTask task)
    {
        Console.WriteLine($"  ⚡ {Name} активира свръхконцентрация – светът замлъква.");
        Inner.Solve(task);
    }
}
