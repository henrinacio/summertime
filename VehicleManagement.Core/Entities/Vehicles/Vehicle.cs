using System;
using System.Collections.Generic;
using System.Text;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Enums;

namespace VehicleManagement.Core.Entities.Vehicles
{
    public abstract class Vehicle
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
        public abstract VehicleType Type { get; }

        public abstract string GetDetails();
    }
}
