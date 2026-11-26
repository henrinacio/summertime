using System;
using System.Collections.Generic;
using System.Text;
using VehicleManagement.Core.Enums;

namespace VehicleManagement.Core.Entities.Vehicles
{
    public class Truck : Vehicle
    {
        public decimal LoadCapacity { get; set; }
        public override VehicleType Type => VehicleType.Truck;

        public override string GetDetails()
        {
            return $"Truck: {Brand?.Name ?? "-"} {Model}, Year: {Year}, License Plate: {LicensePlate}, Load Capacity: {LoadCapacity}kg";
        }
    }
}
