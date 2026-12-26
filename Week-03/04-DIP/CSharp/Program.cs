namespace DipLab;

public static class Program
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    static string StudentScreen(IBooking access) =>
        access.Reserve(new Student("Student1", "STUDENT"));

    static int AdminScreen(IAdministration access) => access.Count();

    public static void Main()
    {
        
        var card = new Card();
        var seats = new Seats();
        var pricing = new Pricing();
        var store = new MemoryStore();
        var sms = new Sms();
        var course = new Course();

       
        var service = new ReservationService(
            card,
            seats,
            pricing,
            store,
            sms,
            course
        );

        string first = StudentScreen(service);
        string second = service.Reserve(
            new Student("Student2", "STANDARD")
        );

        Console.WriteLine(
            $"Student1 {first} Student2 {second} [{string.Join(", ", card.Charges)}]"
        );

        Check(first == "CONFIRMED" && second == "FULL", "Kapaciteti");

        Check(
            card.Charges.SequenceEqual(new[] { 9000 }) &&
            course.Seats == 0,
            "Pagesa"
        );

        Check(
            store.Rows.Count == 1 &&
            store.Rows[0].Student == "Student1",
            "Ruajtja"
        );

        Check(
            sms.Messages.SequenceEqual(new[]
            {
                "Student1, Java Advanced u konfirmua për 90,00 €"
            }),
            "SMS"
        );

        Check(AdminScreen(service) == 1, "Administrimi");

        Console.WriteLine("All checks passed!");
    }
}
