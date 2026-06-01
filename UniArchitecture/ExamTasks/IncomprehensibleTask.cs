namespace UniArchitecture.ExamTasks;

public sealed class IncomprehensibleTask : IExamTask
{
    public string Kind => "непонятна";
    public string Describe() => "Докажете, че P = NP, използвайки само салфетка.";
}
