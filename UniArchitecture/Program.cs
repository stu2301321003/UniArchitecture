using UniArchitecture.Arrival;
using UniArchitecture.Students;
using UniArchitecture.Students.Decorators;
using UniArchitecture.University;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Денят на контролното ===\n");

var university = University.Instance;
Console.WriteLine($"Домакин: {university.Name}\n");

IStudent ivan = new SuperConcentration(
    new Student("Иван (вундеркинд)", StudentType.Vunderkind, new RunningAndHoppingArrival()));

IStudent maria = new SpeedWriting(
    new Telepathy(
        new Student("Мария (фитнес маниак)", StudentType.FitnessManiac, new TeleportationArrival())));

IStudent petar = new Telepathy(
    new Student("Петър (калитко)", StudentType.Kalitko, new BusSleepingArrival()));

IStudent[] students = [ivan, maria, petar];

foreach (var student in students)
{
    Console.WriteLine($"--- {student.Name} ---");
    student.ArriveAtUniversity();
    university.Welcome(student);
    var powers = student.Superpowers.Count == 0 ? "никакви" : string.Join(", ", student.Superpowers);
    Console.WriteLine($"Суперсили: {powers}");
    university.AdministerExam(student);
    Console.WriteLine();
}

Console.WriteLine("Контролното приключи. Успех на всички!");
