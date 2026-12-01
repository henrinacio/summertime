using VehicleManagement.Core.Enums;

namespace VehicleManagement.UI.Helpers
{
    public static class VehicleTypeNames
    {
        public static string GetDisplayName(VehicleType type)
        {
            return type switch
            {
                VehicleType.Car => "Carro",
                VehicleType.Motorcycle => "Moto",
                VehicleType.Truck => "Caminhão",
                _ => type.ToString()
            };
        }
    }
}
