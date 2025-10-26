using VehicleApi.Models;

namespace VehicleApi.Interfaces
{
    public interface IVehicle
    {
        Task<List<Vehicle>> GetAllVehiclesAsync();
        Task<Vehicle> GetVehicleByIdAsync(int id);
        Task AddVehicleAsync(Vehicle vehicle);
        Task UpdateVehicleAsync(int id, Vehicle vehicle);
        Task DeleteVehicleAsync(int id);
    }
}
