using Microsoft.EntityFrameworkCore;
using Fleet.DAL;
using Fleet.Model;

namespace Fleet.Services
{
    public class DriverService : CrudService<Driver>
    {
        public DriverService(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<Driver> GetDriversWithVehicles()
        {
            return _context.Drivers
                .Include(d => d.AssignedVehicle)
                .ToList();
        }
    }
}
