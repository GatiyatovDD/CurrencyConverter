using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CurrencyService _currencyService;
        private CurrencyResponse? _currentRates;
        private DateTime _selectedDate = DateTime.Today;
        private DateTime _realDate = DateTime.Today;
        private Currency? _selectedFromCurrency;
        private Currency? _selectedToCurrency;
        private decimal _amount;
        private decimal _convertedAmount;
        private bool _isBusy;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<Currency> Currencies { get; } = new();
        public ObservableCollection<Currency> FilteredCurrencies { get; } = new();

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (_selectedDate != value)
                {
                    _selectedDate = value;
                    OnPropertyChanged();
                    LoadCurrencyRates();
                }
            }
        }

        public DateTime RealDate
        {
            get => _realDate;
            set
            {
                if (_realDate != value)
                {
                    _realDate = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsDateDifferent));
                }
            }
        }
        public bool IsDateDifferent => _selectedDate != _realDate;
        public Currency? SelectedFromCurrency
        {
            get => _selectedFromCurrency;
            set
            {
                if (_selectedFromCurrency != value)
                {
                    _selectedFromCurrency = value;
                    OnPropertyChanged();
                    ConvertCurrency();
                }
            }
        }

        public Currency? SelectedToCurrency
        {
            get => _selectedToCurrency;
            set
            {
                if (_selectedToCurrency != value)
                {
                    _selectedToCurrency = value;
                    OnPropertyChanged();
                    ConvertCurrency();
                }
            }
        }

        public decimal Amount
        {
            get => _amount;
            set
            {
                if (_amount != value)
                {
                    _amount = value;
                    OnPropertyChanged();
                    ConvertCurrency();
                }
            }
        }

        public decimal ConvertedAmount
        {
            get => _convertedAmount;
            set
            {
                if (_convertedAmount != value)
                {
                    _convertedAmount = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainViewModel()
        {
            _currencyService = new CurrencyService();
            LoadCurrencyRates();
        }

        private async void LoadCurrencyRates()
        {
            IsBusy = true;

            try
            {
                _currentRates = await _currencyService.GetCurrencyRatesAsync(SelectedDate);

                RealDate = _currentRates.Date;
                if (_currentRates?.Valute != null)
                {
                    Currencies.Clear();
                    FilteredCurrencies.Clear();

                    foreach (var currency in _currentRates.Valute.Values.OrderBy(c => c.CharCode))
                    {
                        Currencies.Add(currency);
                        FilteredCurrencies.Add(currency);
                    }

                    // Это по умолчанию значения
                    SelectedFromCurrency = Currencies.FirstOrDefault(c => c.CharCode == "USD");
                    SelectedToCurrency = Currencies.FirstOrDefault(c => c.CharCode == "RUB");

                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ConvertCurrency()
        {
            if (SelectedFromCurrency == null || SelectedToCurrency == null || Amount == 0)
            {
                ConvertedAmount = 0;
                return;
            }

            try
            {
                ConvertedAmount = _currencyService.ConvertCurrency(
                    Amount,
                    SelectedFromCurrency,
                    SelectedToCurrency);
            }
            catch (Exception ex)
            {
                ConvertedAmount = 0;
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}