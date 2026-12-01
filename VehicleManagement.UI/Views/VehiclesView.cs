using Serilog;
using VehicleManagement.Core.Entities.Vehicles;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Services;
using VehicleManagement.Core.Entities;
using VehicleManagement.UI.Forms;
using VehicleManagement.UI.Helpers;

namespace VehicleManagement.UI.Views
{
    public partial class VehiclesView : UserControl, IView
    {
        private readonly VehicleService _vehicleService;
        private readonly BrandService _brandService;

        public VehiclesView(VehicleService vehicleService, BrandService brandService)
        {
            InitializeComponent();

            vehiclesGrid.AutoGenerateColumns = false;

            _vehicleService = vehicleService;
            _brandService = brandService;
        }

        public async Task LoadAsync()
        {
            try
            {
                var vehicles = await _vehicleService.GetAllAsync();
                vehiclesGrid.DataSource = vehicles;
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception), 
                    "Veículos", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Failed to load vehicles");
                MessageBox.Show(
                    "Não foi possível carregar os veículos.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OnGridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (vehiclesGrid.Rows[e.RowIndex].DataBoundItem is not Vehicle vehicle)
            {
                return;
            }

            if (e.ColumnIndex == brandColumn.Index)
            {
                e.Value = vehicle.Brand?.Name ?? "-";
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == typeColumn.Index)
            {
                e.Value = VehicleTypeNames.GetDisplayName(vehicle.Type);
                e.FormattingApplied = true;
            }
        }

        private async void OnAddButtonClick(object sender, EventArgs e)
        {
            await OpenEditFormAsync(null);
        }

        private async void OnGridCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (vehiclesGrid.Rows[e.RowIndex].DataBoundItem is not Vehicle vehicle)
            {
                return;
            }

            if (e.ColumnIndex == editColumn.Index)
            {
                await OpenEditFormAsync(vehicle);
            }
            else if (e.ColumnIndex == deleteColumn.Index)
            {
                await DeleteVehicleAsync(vehicle);
            }
        }

        private async Task OpenEditFormAsync(Vehicle? vehicle)
        {
            IReadOnlyList<Brand> brands;

            try
            {
                brands = await _brandService.GetAllAsync();
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception), 
                    "Veículos", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);

                return;
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Failed to load brands for the vehicle form");
                MessageBox.Show(
                    "Não foi possível carregar as marcas.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (brands.Count == 0)
            {
                MessageBox.Show(
                    "Cadastre uma marca antes de cadastrar veículos.",
                    "Veículos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using var form = new VehicleEditForm(_vehicleService, brands, vehicle);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                await LoadAsync();
            }
        }

        private async Task DeleteVehicleAsync(Vehicle vehicle)
        {
            var confirmation = MessageBox.Show(
                $"Deseja excluir o veículo {vehicle.LicensePlate}?",
                "Excluir veículo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            vehiclesGrid.Enabled = false;

            try
            {
                await _vehicleService.DeleteAsync(vehicle.Id);
                await LoadAsync();
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception), 
                    "Veículos", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
            catch (Exception exception)
            {
                Log.Error(
                    exception, 
                    "Failed to delete vehicle {VehicleId}", 
                    vehicle.Id);
                MessageBox.Show(
                    "Não foi possível excluir o veículo.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                vehiclesGrid.Enabled = true;
            }
        }
    }
}
