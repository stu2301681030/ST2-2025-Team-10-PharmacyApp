namespace PharmacyApp.Services
{
   
    public class RegularPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int quantity) => basePrice * quantity;
    }
}
