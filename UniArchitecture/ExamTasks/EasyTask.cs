namespace UniArchitecture.ExamTasks;

public sealed class EasyTask : IExamTask
{
    public string Kind => "лесна";
    public string Describe() => "Колко е 2 + 2? (Подсказка: погледнете под чина.)";
}
