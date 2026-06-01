using UniArchitecture.ExamTasks;

namespace UniArchitecture.Students.Decorators;

public abstract class StudentDecorator(IStudent inner) : IStudent
{
    protected IStudent Inner { get; } = inner;

    public string Name => Inner.Name;
    public StudentType Type => Inner.Type;
    public virtual IReadOnlyList<string> Superpowers => Inner.Superpowers;

    public void ArriveAtUniversity() => Inner.ArriveAtUniversity();
    public virtual void Solve(IExamTask task) => Inner.Solve(task);
}
