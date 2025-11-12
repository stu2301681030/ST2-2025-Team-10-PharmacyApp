namespace PharmacyApp.Services
{
   
    public class BulkDiscountStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int quantity)
        {
            var total = basePrice * quantity;
            if (quantity >= 10) total *= 0.9m; 
            return total;
        }
    }
}
