using Microsoft.Extensions.DependencyInjection;
using parserCbRf.Models;
using parserCbRf.Services;
using parserCbRf.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;

namespace parserCbRf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IParserService _parserService;
        private readonly ILoggerService _loggerService;
        private Timer _loggingTimer;
        private string _status;
        private bool _isLoading;

        public ObservableCollection<CurrencyRate> CurrencyRates { get; } = new ObservableCollection<CurrencyRate>();
        public ObservableCollection<MetalRate> MetalRates { get; } = new ObservableCollection<MetalRate>();

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public RelayCommand UpdateCommand { get; }

        public MainViewModel(IParserService parserService, ILoggerService loggerService)
        {
            _parserService = parserService;
            _loggerService = loggerService;

            UpdateCommand = new RelayCommand(async () => await UpdateRatesAsync());

            _ = UpdateRatesAsync();
        }

        private async Task UpdateRatesAsync()
        {
            try
            {
                Status = "Загрузка данных...";

                var currencies = await _parserService.GetCurrencyRatesAsync();
                var metals = await _parserService.GetMetalRatesAsync();

                CurrencyRates.Clear();
                MetalRates.Clear();

                foreach (var currency in currencies)
                {
                    CurrencyRates.Add(currency);
                }

                foreach (var metal in metals)
                {
                    MetalRates.Add(metal);
                }

                Status = $"Данные обновлены: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                Status = "Ошибка при загрузке данных";
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}