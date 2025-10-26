using Microsoft.EntityFrameworkCore;
using VehicleApi.Data;
using VehicleApi.Interfaces;
using VehicleApi.Models;

namespace VehicleApi.Services
{
    public class VehicleService : IVehicle
    {
        private ApiDbContext dbContext;

        public VehicleService()
        {
            dbContext = new ApiDbContext();
        }

        public async Task AddVehicleAsync(Vehicle vehicle)
        {
            await dbContext.Vehicles.AddAsync(vehicle);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteVehicleAsync(int id)
        {
            var vehicle = await dbContext.Vehicles.FindAsync(id);
            dbContext.Vehicles.Remove(vehicle);
            await dbContext.SaveChangesAsync();
        }

        public async Task<List<Vehicle>> GetAllVehiclesAsync()
        {
            var vehicles = await dbContext.Vehicles.ToListAsync();
            return vehicles;
        }

        public async Task<Vehicle> GetVehicleByIdAsync(int id)
        {
            var vehicle = await dbContext.Vehicles.FindAsync(id);
            return vehicle;
        }

        public async Task UpdateVehicleAsync(int id, Vehicle vehicle)
        {
            var vehicleObject = await dbContext.Vehicles.FindAsync(id);
            vehicleObject.Length = vehicle.Length;
            vehicleObject.Width = vehicle.Width;
            vehicleObject.Height = vehicle.Height;
            vehicleObject.Name = vehicle.Name;
            vehicleObject.ImageUrl = vehicle.ImageUrl;
            vehicleObject.Price = vehicle.Price;
            vehicleObject.Displacement = vehicle.Displacement;
            await dbContext.SaveChangesAsync();
        }
    }
}
