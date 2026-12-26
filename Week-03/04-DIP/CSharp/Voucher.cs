namespace DipLab;

public sealed class Voucher : IPayment
{
    public bool Charge(int cents) => cents > 0;
}