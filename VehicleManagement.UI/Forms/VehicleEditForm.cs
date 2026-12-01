using Serilog;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Entities.Vehicles;
using VehicleManagement.Core.Enums;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Services;
using VehicleManagement.UI.Helpers;

namespace VehicleManagement.UI.Forms
{
    public partial class VehicleEditForm : Form
    {
        private readonly VehicleService _vehicleService;
        private readonly Vehicle? _vehicle;

        public VehicleEditForm(
            VehicleService vehicleService,
            IReadOnlyList<Brand> brands,
            Vehicle? vehicle = null)
        {
            InitializeComponent();

            _vehicleService = vehicleService;
            _vehicle = vehicle;

            LoadBrands(brands);
            LoadTypes();

            if (_vehicle == null)
            {
                Text = "Novo veículo";
                titleLabel.Text = "Cadastre um novo veículo";
                yearNumericUpDown.Value = DateTime.Today.Year;
                UpdateSpecificField();
            }
            else
            {
                Text = "Editar veículo";
                titleLabel.Text = $"Você está editando o veículo {_vehicle.LicensePlate}";
                FillFields(_vehicle);
            }
        }

        private void LoadBrands(IReadOnlyList<Brand> brands)
        {
            brandComboBox.DisplayMember = nameof(Brand.Name);
            brandComboBox.ValueMember = nameof(Brand.Id);
            brandComboBox.DataSource = brands;
        }

        private void LoadTypes()
        {
            typeComboBox.DataSource = Enum.GetValues<VehicleType>()
                .Select(type => new { Type = type, Name = VehicleTypeNames.GetDisplayName(type) })
                .ToList();
            typeComboBox.DisplayMember = "Name";
            typeComboBox.ValueMember = "Type";
        }

        private VehicleType SelectedType => (VehicleType)typeComboBox.SelectedValue!;

        private void FillFields(Vehicle vehicle)
        {
            brandComboBox.SelectedValue = vehicle.BrandId;
            typeComboBox.SelectedValue = vehicle.Type;
            typeComboBox.Enabled = false;
            licensePlateTextBox.Text = vehicle.LicensePlate;
            modelTextBox.Text = vehicle.Model;
            yearNumericUpDown.Value = vehicle.Year;

            UpdateSpecificField();

            specificNumericUpDown.Value = vehicle switch
            {
                Car car => car.Doors,
                Motorcycle motorcycle => motorcycle.EngineCapacity,
                Truck truck => truck.LoadCapacity,
                _ => 1
            };
        }

        private void OnTypeSelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSpecificField();
        }

        private void UpdateSpecificField()
        {
            if (typeComboBox.SelectedValue is not VehicleType)
            {
                return;
            }

            switch (SelectedType)
            {
                case VehicleType.Car:
                    specificLabel.Text = "Portas";
                    specificNumericUpDown.DecimalPlaces = 0;
                    break;
                case VehicleType.Motorcycle:
                    specificLabel.Text = "Cilindradas (cc)";
                    specificNumericUpDown.DecimalPlaces = 0;
                    break;
                case VehicleType.Truck:
                    specificLabel.Text = "Carga (kg)";
                    specificNumericUpDown.DecimalPlaces = 2;
                    break;
            }
        }

        private Vehicle BuildVehicle()
        {
            Vehicle vehicle = SelectedType switch
            {
                VehicleType.Car => new Car { Doors = (int)specificNumericUpDown.Value },
                VehicleType.Motorcycle => new Motorcycle { EngineCapacity = (int)specificNumericUpDown.Value },
                VehicleType.Truck => new Truck { LoadCapacity = specificNumericUpDown.Value },
                _ => throw new InvalidOperationException("Unsupported vehicle type.")
            };

            vehicle.Id = _vehicle?.Id ?? 0;
            vehicle.BrandId = brandComboBox.SelectedValue is int brandId ? brandId : 0;
            vehicle.LicensePlate = licensePlateTextBox.Text;
            vehicle.Model = modelTextBox.Text;
            vehicle.Year = (int)yearNumericUpDown.Value;

            return vehicle;
        }

        private async void OnSaveButtonClick(object sender, EventArgs e)
        {
            saveButton.Enabled = false;

            try
            {
                var vehicle = BuildVehicle();

                if (_vehicle == null)
                {
                    await _vehicleService.AddAsync(vehicle);
                }
                else
                {
                    await _vehicleService.UpdateAsync(vehicle);
                }

                DialogResult = DialogResult.OK;
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception), 
                    Text, 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Failed to save vehicle {VehicleId}", _vehicle?.Id);
                MessageBox.Show(
                    "Não foi possível salvar o veículo.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                saveButton.Enabled = true;
            }
        }
    }
}
