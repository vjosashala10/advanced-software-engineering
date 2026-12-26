public interface ISeats
{
    bool Available(Course course);
    void Take(Course course);
}