using VehicleManagement.Core.Services;
using VehicleManagement.UI.Views;

namespace VehicleManagement.UI.Forms
{
    public partial class MainForm : Form
    {
        private readonly BrandsView _brandsView;
        private readonly VehiclesView _vehiclesView;

        public MainForm(BrandService brandService, VehicleService vehicleService)
        {
            InitializeComponent();

            _brandsView = new BrandsView(brandService) { Dock = DockStyle.Fill };
            _vehiclesView = new VehiclesView(vehicleService, brandService) { Dock = DockStyle.Fill };
        }

        private async void OnBrandsButtonClick(object sender, EventArgs e)
        {
            await ShowViewAsync(_brandsView);
        }
        
        private async void OnVehiclesButtonClick(object sender, EventArgs e)
        {
            await ShowViewAsync(_vehiclesView);
        }

        private async Task ShowViewAsync(UserControl view)
        {
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(view);

            await ((IView)view).LoadAsync();
        }
    }
}
