namespace UniArchitecture.ExamTasks;

public interface IExamTask
{
    string Kind { get; }
    string Describe();
}
