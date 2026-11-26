using System;
using System.Collections.Generic;
using System.Text;
using VehicleManagement.Core.Enums;

namespace VehicleManagement.Core.Entities.Vehicles
{
    public class Motorcycle : Vehicle
    {
        public int EngineCapacity { get; set; }
        public override VehicleType Type => VehicleType.Motorcycle;

        public override string GetDetails()
        {
            return $"Motorcycle: {Brand?.Name ?? "-"} {Model}, Year: {Year}, License Plate: {LicensePlate}, Engine Capacity: {EngineCapacity}cc";
        }
    }
}
