using Fleet.Model;
using Fleet.DAL;

namespace Fleet.Services
{
    public class OrderService : CrudService<Order>
    {
        public OrderService(ApplicationDbContext context) : base(context)
        {
        }
    }
}
