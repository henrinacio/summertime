namespace VehicleManagement.Core.Enums
{
    public enum BusinessErrorCode
    {
        Unknown,

        BrandNameRequired,
        BrandNameDuplicate,
        BrandNameTooLong,
        BrandInUse,
        BrandNotFound,

        VehicleBrandRequired,
        VehicleBrandNotFound,
        VehicleModelRequired,
        VehicleLicensePlateRequired,
        VehicleLicensePlateDuplicate,
        VehicleLicensePlateInvalidFormat,
        VehicleYearOutOfRange,
        VehicleDoorsInvalid,
        VehicleEngineCapacityInvalid,
        VehicleLoadCapacityInvalid,
        VehicleTypeInvalid,
        VehicleNotFound,

        RequiredFieldMissing,
        TextTooLong
    }
}
