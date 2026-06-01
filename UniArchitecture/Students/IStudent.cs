using UniArchitecture.ExamTasks;

namespace UniArchitecture.Students;

public interface IStudent
{
    string Name { get; }
    StudentType Type { get; }
    IReadOnlyList<string> Superpowers { get; }
    void ArriveAtUniversity();
    void Solve(IExamTask task);
}
