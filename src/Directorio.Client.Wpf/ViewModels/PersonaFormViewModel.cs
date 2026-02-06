using Directorio.Client.Wpf.Api;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace Directorio.Client.Wpf.ViewModels;

public class PersonaFormViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
{
    private readonly DirectorioApiClient _api;
    private readonly ILogger<PersonaFormViewModel> _logger;

    private string _nombre = string.Empty;
    private string _apellidoPaterno = string.Empty;
    private string _apellidoMaterno = string.Empty;
    private string _identificacion = string.Empty;

    private string _statusMessage = "Listo.";
    private bool _isBusy;

    private bool _isRefreshing;
    private DateTime _lastSync = DateTime.MinValue;
    private int _totalPersonas;
    private int _selectedFacturas;

    private PersonaDto? _selectedPersona;

    public ObservableCollection<PersonaDto> Personas { get; } = new();

    private readonly Dictionary<string, List<string>> _errors = new();

    public PersonaFormViewModel(DirectorioApiClient api, ILogger<PersonaFormViewModel> logger)
    {
        _api = api;
        _logger = logger;

        SubmitCommand = new RelayCommand(Submit, () => CanSubmit);
        RefreshCommand = new RelayCommand(async () => await RefreshAsync(), () => !IsBusy);

        ValidateAll();
        UpdateComputed();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public RelayCommand SubmitCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public string SubmitButtonText => _isBusy ? "Enviando..." : "Enviar";

    public bool IsBusy => _isBusy || _isRefreshing;

    public string LastSyncText => _lastSync == DateTime.MinValue
        ? "Sin sincronizar"
        : $"Actualizado: {_lastSync:HH:mm:ss}";

    public int TotalPersonas
    {
        get => _totalPersonas;
        private set => Set(ref _totalPersonas, value);
    }

    public int SelectedFacturas
    {
        get => _selectedFacturas;
        private set => Set(ref _selectedFacturas, value);
    }

    public PersonaDto? SelectedPersona
    {
        get => _selectedPersona;
        set
        {
            if (Set(ref _selectedPersona, value))
                _ = RefreshSelectedPersonaFacturasAsync();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => Set(ref _statusMessage, value);
    }

    public bool CanSubmit => !_isBusy && !_isRefreshing && !HasErrors && HasRequiredValues();

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (Set(ref _nombre, value)) ValidateNombre();
        }
    }

    public string ApellidoPaterno
    {
        get => _apellidoPaterno;
        set
        {
            if (Set(ref _apellidoPaterno, value)) ValidateApellidoPaterno();
        }
    }

    public string ApellidoMaterno
    {
        get => _apellidoMaterno;
        set => Set(ref _apellidoMaterno, value);
    }

    public string Identificacion
    {
        get => _identificacion;
        set
        {
            if (Set(ref _identificacion, value)) ValidateIdentificacion();
        }
    }

    // Mensajes simples para el mockup
    public string ErrorNombre => GetFirstError(nameof(Nombre));
    public string ErrorApellidoPaterno => GetFirstError(nameof(ApellidoPaterno));
    public string ErrorIdentificacion => GetFirstError(nameof(Identificacion));

    public bool HasErrors => _errors.Any(kv => kv.Value.Count > 0);
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName)) return Enumerable.Empty<string>();
        return _errors.TryGetValue(propertyName, out var list) ? list : Enumerable.Empty<string>();
    }

    private async void Submit()
    {
        _isBusy = true;
        _logger.LogInformation("Envío de formulario iniciado");
        OnPropertyChanged(nameof(SubmitButtonText));
        UpdateComputed();
        StatusMessage = "Enviando datos al API...";

        try
        {
            var dto = new PersonaCreateDto
            {
                Nombre = Nombre.Trim(),
                ApellidoPaterno = ApellidoPaterno.Trim(),
                ApellidoMaterno = string.IsNullOrWhiteSpace(ApellidoMaterno) ? null : ApellidoMaterno.Trim(),
                Identificacion = Identificacion.Trim()
            };

            var (ok, message) = await _api.CreatePersonaAsync(dto);

            StatusMessage = message;

            if (ok)
            {
                _logger.LogInformation("Registro OK. Refrescando listado");
                Nombre = string.Empty;
                ApellidoPaterno = string.Empty;
                ApellidoMaterno = string.Empty;
                Identificacion = string.Empty;

                ValidateAll();
                UpdateComputed();

                await RefreshAsync();
            }
        }
        catch (HttpRequestException)
        {
            StatusMessage = "No se pudo conectar al API. ¿Ya está corriendo Directorio.Api?";
            _logger.LogWarning("No se pudo conectar al API (HttpRequestException)");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error inesperado: {ex.Message}";
            _logger.LogError(ex, "Error inesperado al enviar formulario");
        }
        finally
        {
            _isBusy = false;
            OnPropertyChanged(nameof(SubmitButtonText));
            UpdateComputed();
        }
    }

    public async Task InitializeAsync()
    {
        // Primera carga para que el usuario vea el listado al abrir la app
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (_isRefreshing) return;

        _isRefreshing = true;
        UpdateComputed();
        StatusMessage = "Actualizando listado...";

        try
        {
            var personas = await _api.GetPersonasAsync();

            Personas.Clear();
            foreach (var p in personas.OrderBy(p => p.ApellidoPaterno).ThenBy(p => p.Nombre))
                Personas.Add(p);

            TotalPersonas = Personas.Count;
            _lastSync = DateTime.Now;
            OnPropertyChanged(nameof(LastSyncText));

            // Si ya había selección, intenta re-seleccionarla
            if (SelectedPersona is not null)
            {
                SelectedPersona = Personas.FirstOrDefault(x => x.Identificacion == SelectedPersona.Identificacion);
            }

            await RefreshSelectedPersonaFacturasAsync();

            StatusMessage = $"Listo. Personas: {TotalPersonas}.";
            _logger.LogInformation("Listado actualizado. Total={Total}", TotalPersonas);
        }
        catch (HttpRequestException)
        {
            StatusMessage = "No se pudo conectar al API para obtener personas.";
            _logger.LogWarning("No se pudo conectar al API al refrescar listado");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al refrescar: {ex.Message}";
            _logger.LogError(ex, "Error al refrescar listado");
        }
        finally
        {
            _isRefreshing = false;
            OnPropertyChanged(nameof(LastSyncText));
            UpdateComputed();
        }
    }

    private async Task RefreshSelectedPersonaFacturasAsync()
    {
        if (SelectedPersona is null)
        {
            SelectedFacturas = 0;
            return;
        }

        try
        {
            var facturas = await _api.GetFacturasByPersonaAsync(SelectedPersona.Identificacion);
            SelectedFacturas = facturas.Count;
            _logger.LogInformation("Facturas para {Identificacion}: {Count}", SelectedPersona.Identificacion, SelectedFacturas);
        }
        catch
        {
            // No interrumpimos la UI por el dashboard
            SelectedFacturas = 0;
        }
    }

    private void ValidateAll()
    {
        ValidateNombre();
        ValidateApellidoPaterno();
        ValidateIdentificacion();
    }

    private void ValidateNombre()
    {
        ClearErrors(nameof(Nombre));

        if (string.IsNullOrWhiteSpace(Nombre))
            AddError(nameof(Nombre), "El nombre es obligatorio.");
        else if (Nombre.Trim().Length < 2)
            AddError(nameof(Nombre), "Ingresa un nombre válido.");

        OnPropertyChanged(nameof(ErrorNombre));
        UpdateComputed();
    }

    private void ValidateApellidoPaterno()
    {
        ClearErrors(nameof(ApellidoPaterno));

        if (string.IsNullOrWhiteSpace(ApellidoPaterno))
            AddError(nameof(ApellidoPaterno), "El apellido paterno es obligatorio.");

        OnPropertyChanged(nameof(ErrorApellidoPaterno));
        UpdateComputed();
    }

    private void ValidateIdentificacion()
    {
        ClearErrors(nameof(Identificacion));

        var id = Identificacion?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(id))
        {
            AddError(nameof(Identificacion), "La identificación es obligatoria.");
        }
        else if (id.Length < 4)
        {
            AddError(nameof(Identificacion), "Mínimo 4 caracteres.");
        }
        else if (id.Length > 30)
        {
            AddError(nameof(Identificacion), "Máximo 30 caracteres.");
        }

        OnPropertyChanged(nameof(ErrorIdentificacion));
        UpdateComputed();
    }

    private bool HasRequiredValues()
        => !string.IsNullOrWhiteSpace(Nombre)
           && !string.IsNullOrWhiteSpace(ApellidoPaterno)
           && !string.IsNullOrWhiteSpace(Identificacion);

    private void UpdateComputed()
    {
        OnPropertyChanged(nameof(CanSubmit));
        OnPropertyChanged(nameof(IsBusy));
        OnPropertyChanged(nameof(LastSyncText));
        SubmitCommand.RaiseCanExecuteChanged();
        RefreshCommand.RaiseCanExecuteChanged();
    }

    private string GetFirstError(string propertyName)
        => _errors.TryGetValue(propertyName, out var list) && list.Count > 0 ? list[0] : string.Empty;

    private void AddError(string propertyName, string error)
    {
        if (!_errors.TryGetValue(propertyName, out var list))
        {
            list = new List<string>();
            _errors[propertyName] = list;
        }

        if (!list.Contains(error))
        {
            list.Add(error);
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }
    }

    private void ClearErrors(string propertyName)
    {
        if (_errors.Remove(propertyName))
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
