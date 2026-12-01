using Serilog;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Services;
using VehicleManagement.UI.Forms;
using VehicleManagement.UI.Helpers;

namespace VehicleManagement.UI.Views
{
    public partial class BrandsView : UserControl, IView
    {
        private readonly BrandService _brandService;

        public BrandsView(BrandService brandService)
        {
            InitializeComponent();

            brandsGrid.AutoGenerateColumns = false;

            _brandService = brandService;
        }

        public async Task LoadAsync()
        {
            try
            {
                var brands = await _brandService.GetAllAsync();
                brandsGrid.DataSource = brands;
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception), 
                    "Marcas", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Failed to load brands.");
                MessageBox.Show(
                    "Não foi possível carregar as marcas.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void OnAddButtonClick(object sender, EventArgs e)
        {
            addButton.Enabled = false;

            try
            {
                var brand = new Brand { Name = nameTextBox.Text };

                await _brandService.AddAsync(brand);

                nameTextBox.Clear();
                await LoadAsync();
                nameTextBox.Focus();
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception),
                    "Marcas", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);

                nameTextBox.Focus();
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Failed to add brand.");
                MessageBox.Show(
                    "Não foi possível adicionar a marca.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                addButton.Enabled = true;
            }
        }

        private void OnNameTextBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                addButton.PerformClick();
            }
        }

        private async void OnGridCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var brand = brandsGrid.Rows[e.RowIndex].DataBoundItem as Brand;

            if (brand == null)
            {
                return;
            }

            if (e.ColumnIndex == deleteColumn.Index)
            {
                await DeleteBrandAsync(brand);
            }
            else if (e.ColumnIndex == editColumn.Index)
            {
                await EditBrandAsync(brand);
            }
        }

        private async Task DeleteBrandAsync(Brand brand)
        {
            var confirmation = MessageBox.Show(
                $"Deseja excluir a marca \"{brand.Name}\"?",
                "Excluir marca",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            brandsGrid.Enabled = false;

            try
            {
                await _brandService.DeleteAsync(brand.Id);
                await LoadAsync();
            }
            catch (BusinessException exception)
            {
                MessageBox.Show(
                    ErrorMessages.GetMessage(exception),
                    "Marcas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception exception)
            {
                Log.Error(
                    exception,
                    "Failed to delete brand {BrandId}", brand.Id);
                MessageBox.Show(
                    "Não foi possível excluir a marca.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                brandsGrid.Enabled = true;
            }
        }

        private async Task EditBrandAsync(Brand brand)
        {
            using var form = new BrandEditForm(_brandService, brand);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                await LoadAsync();
            }
        }
    }
}
