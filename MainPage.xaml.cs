using CurrencyConverter.ViewModels;

namespace CurrencyConverter
{
    public partial class MainPage : ContentPage
    {
        private MainViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();
            BindingContext = _viewModel;
        }

        private void OnSwapCurrenciesClicked(object sender, EventArgs e)
        {
            if (_viewModel?.SelectedFromCurrency != null && _viewModel?.SelectedToCurrency != null)
            {
                var temp = _viewModel.SelectedFromCurrency;
                _viewModel.SelectedFromCurrency = _viewModel.SelectedToCurrency;
                _viewModel.SelectedToCurrency = temp;
            }
        }
    }
}