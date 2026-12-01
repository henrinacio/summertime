using VehicleManagement.Core.Enums;
using VehicleManagement.Core.Exceptions;

namespace VehicleManagement.UI.Helpers
{
    public static class ErrorMessages
    {
        public static string GetMessage(BusinessException exception)
        {
            return exception.ErrorCode switch
            {
                BusinessErrorCode.BrandNameRequired => "O nome da marca é obrigatório.",
                BusinessErrorCode.BrandNameDuplicate => "Já existe uma marca com este nome.",
                BusinessErrorCode.BrandNameTooLong => "O nome da marca é muito longo (máximo de 100 caracteres).",
                BusinessErrorCode.BrandInUse => "Esta marca está vinculada a veículos e não pode ser excluída.",
                BusinessErrorCode.BrandNotFound => "Marca não encontrada.",

                BusinessErrorCode.VehicleBrandRequired => "Selecione uma marca.",
                BusinessErrorCode.VehicleBrandNotFound => "A marca selecionada não existe.",
                BusinessErrorCode.VehicleModelRequired => "O modelo é obrigatório.",
                BusinessErrorCode.VehicleLicensePlateRequired => "A placa é obrigatória.",
                BusinessErrorCode.VehicleLicensePlateDuplicate => "Já existe um veículo com esta placa.",
                BusinessErrorCode.VehicleLicensePlateInvalidFormat => "A placa deve seguir o formato ABC1234 ou ABC1D23.",
                BusinessErrorCode.VehicleYearOutOfRange => "O ano deve estar entre 1950 e o ano atual.",
                BusinessErrorCode.VehicleDoorsInvalid => "Informe o número de portas (maior que zero).",
                BusinessErrorCode.VehicleEngineCapacityInvalid => "Informe as cilindradas (maior que zero).",
                BusinessErrorCode.VehicleLoadCapacityInvalid => "Informe a capacidade de carga (maior que zero).",
                BusinessErrorCode.VehicleTypeInvalid => "Tipo de veículo inválido.",
                BusinessErrorCode.VehicleNotFound => "Veículo não encontrado.",

                BusinessErrorCode.RequiredFieldMissing => "Um campo obrigatório não foi preenchido.",
                BusinessErrorCode.TextTooLong => "Um dos textos informados é muito longo.",

                _ => "Ocorreu um erro. Tente novamente."
            };
        }
    }
}
