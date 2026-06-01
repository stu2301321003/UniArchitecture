namespace UniArchitecture.ExamTasks;

public sealed class FunTask : IExamTask
{
    public string Kind => "забавна";
    public string Describe() => "Решете кръстословица за алгоритми с награда баница.";
}
