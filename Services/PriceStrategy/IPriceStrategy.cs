namespace PharmacyApp.Services
{
    public interface IPriceStrategy
    {
        decimal CalculatePrice(decimal basePrice, int quantity);
    }
}
