using PharmacyApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace PharmacyApp.Services
{
  
    public static class OrderFactory
    {
        public static Order CreateOrder(int customerId, IEnumerable<(int medicineId, int qty, decimal unitPrice)> items)
        {
            var order = new Order
            {
                CustomerId = customerId,
                OrderItems = items.Select(i => new OrderItem
                {
                    MedicineId = i.medicineId,
                    Quantity = i.qty,
                    UnitPrice = i.unitPrice
                }).ToList()
            };
            return order;
        }
    }
}
