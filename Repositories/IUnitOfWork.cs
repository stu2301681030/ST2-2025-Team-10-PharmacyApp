using PharmacyApp.Models;
using System.Threading.Tasks;

namespace PharmacyApp.Repositories
{
   
    public interface IUnitOfWork
    {
        IRepository<Medicine> Medicines { get; }
        IRepository<Supplier> Suppliers { get; }
        IRepository<Customer> Customers { get; }
        IRepository<Order> Orders { get; }
        IRepository<OrderItem> OrderItems { get; }

        Task<int> CommitAsync();
    }
}
