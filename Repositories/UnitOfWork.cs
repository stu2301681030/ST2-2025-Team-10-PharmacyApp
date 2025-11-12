using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _ctx;

        public UnitOfWork(AppDbContext ctx)
        {
            _ctx = ctx;
            Medicines = new Repository<Medicine>(_ctx);
            Suppliers = new Repository<Supplier>(_ctx);
            Customers = new Repository<Customer>(_ctx);
            Orders = new Repository<Order>(_ctx);
            OrderItems = new Repository<OrderItem>(_ctx);
        }

        public IRepository<Medicine> Medicines { get; }
        public IRepository<Supplier> Suppliers { get; }
        public IRepository<Customer> Customers { get; }
        public IRepository<Order> Orders { get; }
        public IRepository<OrderItem> OrderItems { get; }

        public async Task<int> CommitAsync() => await _ctx.SaveChangesAsync();
    }
}
