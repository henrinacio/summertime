using System;
using System.Collections.Generic;
using System.Text;
using VehicleManagement.Core.Enums;

namespace VehicleManagement.Core.Entities.Vehicles
{
    public class Car : Vehicle
    {
        public int Doors { get; set; }
        public override VehicleType Type => VehicleType.Car;

        public override string GetDetails()
        {
            return $"Car: {Brand?.Name ?? "-"} {Model}, Year: {Year}, License Plate: {LicensePlate}, Doors: {Doors}";
        }
    }
}
