using LAB_15_SMT;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Observer Design Pattern");

        StudyChannel channel = new StudyChannel("SMT Lab Channel");

        StudentSubscriber ahmed = new StudentSubscriber("Ahmed");
        StudentSubscriber fatima = new StudentSubscriber("Fatima");
        StudentSubscriber ali = new StudentSubscriber("Ali");

        channel.Subscribe(ahmed, "Ahmed");
        channel.Subscribe(fatima, "Fatima");
        channel.Subscribe(ali, "Ali");

        channel.UploadLecture("Sequence Diagrams");

        Console.WriteLine();
        channel.Unsubscribe(ali, "Ali");

        channel.UploadLecture("Design Patterns");
    }
}
