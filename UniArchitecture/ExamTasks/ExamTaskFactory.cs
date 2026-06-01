using UniArchitecture.Students;

namespace UniArchitecture.ExamTasks;

public static class ExamTaskFactory
{
    public static IExamTask CreateFor(StudentType type) => type switch
    {
        StudentType.Vunderkind    => new FunTask(),
        StudentType.FitnessManiac => new IncomprehensibleTask(),
        StudentType.Kalitko       => new EasyTask(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Непознат тип студент.")
    };
}
