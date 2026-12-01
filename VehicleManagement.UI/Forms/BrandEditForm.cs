using Serilog;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Services;
using VehicleManagement.UI.Helpers;

namespace VehicleManagement.UI.Forms
{
    public partial class BrandEditForm : Form
    {
        private readonly BrandService _brandService;
        private readonly int _brandId;
        public BrandEditForm(BrandService brandService, Brand brand)
        {
            InitializeComponent();

            _brandService = brandService;
            _brandId = brand.Id;
            titleLabel.Text = $"Você está editando a marca {brand.Name}";
            newNameTextBox.Text = brand.Name;
            newNameTextBox.SelectAll();
        }

        private async void OnSaveButtonClick(object sender, EventArgs e)
        {
            saveButton.Enabled = false;

            try
            {
                var brand = new Brand { 
                    Id = _brandId, 
                    Name = newNameTextBox.Text };

                await _brandService.UpdateAsync(brand);

                DialogResult = DialogResult.OK;
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception),
                    "Editar marca", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                newNameTextBox.Focus();
            }
            catch (Exception exception)
            {
                Log.Error(
                    exception,
                    "Failed to update brand {BrandId}",
                    _brandId);
                MessageBox.Show(
                    "Não foi possível salvar a marca.",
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
