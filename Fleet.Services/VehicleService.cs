using Fleet.Model;
using Fleet.DAL;

namespace Fleet.Services
{
    public class VehicleService : CrudService<Vehicle>
    {
        public VehicleService(ApplicationDbContext context) : base(context)
        {
        }
    }
}