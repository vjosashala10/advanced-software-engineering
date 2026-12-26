public interface IReservationStore
{
    void Save(Reservation reservation);
    int Count();
}