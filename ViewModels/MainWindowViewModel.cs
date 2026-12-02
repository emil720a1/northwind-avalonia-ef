using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NorthwindEfDesktop.Services;

namespace NorthwindEfDesktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private NorthwindQueryService? _service;
    [ObservableProperty] private string _userName = "root";
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _status = "Введіть дані для підключення до MySQL.";
    [ObservableProperty] private string _resultTitle = "Результати";
    [ObservableProperty] private bool _isConnected;
    [ObservableProperty] private bool _isBusy;
    public ObservableCollection<string> Results { get; } = new();

    [RelayCommand]
    private async Task ConnectAsync()
    {
        IsBusy = true;
        IsConnected = false;
        Results.Clear();
        try
        {
            var service = new NorthwindQueryService(UserName.Trim(), Password);
            if (!await service.CanConnectAsync()) { Status = "Не вдалося підключитися до бази."; return; }
            _service = service;
            IsConnected = true;
            Status = "Підключено до northwind_ef_practice. Оберіть запит.";
            Password = string.Empty;
        }
        catch (Exception ex) { _service = null; Status = $"Помилка підключення: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task RunQueryAsync(string? parameter)
    {
        if (_service is null || !int.TryParse(parameter, out var number)) return;
        IsBusy = true;
        try
        {
            var rows = await _service.ExecuteAsync(number);
            Results.Clear();
            foreach (var row in rows) Results.Add(row);
            ResultTitle = $"Запит {number} · рядків: {rows.Count}";
            Status = "Запит виконано.";
        }
        catch (Exception ex) { Status = $"Помилка запиту: {ex.Message}"; }
        finally { IsBusy = false; }
    }
}
