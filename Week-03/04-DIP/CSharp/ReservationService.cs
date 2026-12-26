namespace DipLab;

public sealed class ReservationService : IBooking, IAdministration
{
    private readonly IPayment payment;
    private readonly ISeats seats;
    private readonly IPricing pricing;
    private readonly IReservationStore store;
    private readonly INotifier notifier;

    public Course Course { get; }

    public ReservationService(
        IPayment payment,
        ISeats seats,
        IPricing pricing,
        IReservationStore store,
        INotifier notifier,
        Course course)
    {
        this.payment = payment;
        this.seats = seats;
        this.pricing = pricing;
        this.store = store;
        this.notifier = notifier;
        Course = course;
    }

    public string Reserve(Student student)
    {
        if (!seats.Available(Course))
            return "FULL";

        int total = pricing.Price(student.Plan, Course.Fee);

        if (!payment.Charge(total))
            return "DECLINED";

        var row = new Reservation(student.Name, Course.Title, total);

        seats.Take(Course);
        store.Save(row);
        notifier.Send(row);

        return "CONFIRMED";
    }

    public int Count() => store.Count();

    public void AddSeats(int number)
    {
        if (number <= 0)
            throw new ArgumentOutOfRangeException(nameof(number));

        Course.Seats += number;
    }
}