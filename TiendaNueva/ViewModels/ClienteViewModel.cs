using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TiendaNueva.Models;
using TiendaNueva.Services;

namespace TiendaNueva.ViewModels;

public class ClienteViewModel : INotifyPropertyChanged
{
    // 🧾 Lista observable de clientes
    public ObservableCollection<Cliente> Clientes { get; set; } = new();

    // 👤 Cliente actualmente seleccionado
    public Cliente ClienteSeleccionado { get; set; }

    // 📋 Propiedades del formulario
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Ciudad { get; set; }
    public string Correo { get; set; }
    public string Comentarios { get; set; }
    public bool EsVIP { get; set; }

    // 💬 Mensaje informativo para el usuario
    public string Mensaje { get; set; }

    // 🎮 Comandos para la interfaz
    public ICommand AñadirCommand => new Command(AñadirCliente);
    public ICommand ModificarCommand => new Command(ModificarCliente);
    public ICommand BorrarCommand => new Command(BorrarCliente);
    public ICommand LimpiarCommand => new Command(LimpiarCampos);

    // 🚀 Constructor: carga los clientes al iniciar
    public ClienteViewModel()
    {
        _ = CargarClientesAsync();
    }

    // 📦 Carga de clientes desde el archivo
    private async Task CargarClientesAsync()
    {
        var lista = await ClienteService.CargarClientesAsync();
        foreach (var cliente in lista)
            Clientes.Add(cliente);
    }

    // ➕ Añadir nuevo cliente
    private void AñadirCliente()
    {
        if (CamposVacios())
        {
            MostrarMensaje("Todos los campos deben estar llenos.");
            return;
        }

        if (Clientes.Any(c => c.Correo == Correo))
        {
            MostrarMensaje("El cliente ya existe.");
            return;
        }

        var nuevo = new Cliente
        {
            Nombre = Nombre,
            Apellidos = Apellidos,
            Ciudad = Ciudad,
            Correo = Correo,
            Comentarios = Comentarios,
            EsVIP = EsVIP
        };

        Clientes.Add(nuevo);
        MostrarMensaje("Cliente añadido correctamente.");
        LimpiarCampos();
    }

    // ✏️ Modificar cliente existente
    private void ModificarCliente()
    {
        if (ClienteSeleccionado == null)
        {
            MostrarMensaje("Debe seleccionar un cliente.");
            return;
        }

        ClienteSeleccionado.Nombre = Nombre;
        ClienteSeleccionado.Apellidos = Apellidos;
        ClienteSeleccionado.Ciudad = Ciudad;
        ClienteSeleccionado.Correo = Correo;
        ClienteSeleccionado.Comentarios = Comentarios;
        ClienteSeleccionado.EsVIP = EsVIP;

        MostrarMensaje("Cliente modificado.");
        LimpiarCampos();
    }

    // ❌ Borrar cliente
    private void BorrarCliente()
    {
        if (ClienteSeleccionado == null)
        {
            MostrarMensaje("Debe seleccionar un cliente para borrar.");
            return;
        }

        Clientes.Remove(ClienteSeleccionado);
        MostrarMensaje("Cliente borrado correctamente.");
        LimpiarCampos();
    }

    // 🧼 Limpiar formulario
    private void LimpiarCampos()
    {
        Nombre = Apellidos = Ciudad = Correo = Comentarios = "";
        EsVIP = false;
        ClienteSeleccionado = null;
        OnPropertyChanged(null);
    }

    // 🔍 Validación de campos
    private bool CamposVacios() =>
        string.IsNullOrWhiteSpace(Nombre) ||
        string.IsNullOrWhiteSpace(Apellidos) ||
        string.IsNullOrWhiteSpace(Ciudad) ||
        string.IsNullOrWhiteSpace(Correo) ||
        string.IsNullOrWhiteSpace(Comentarios);

    // 📢 Mostrar mensaje y notificar cambio
    private void MostrarMensaje(string texto)
    {
        Mensaje = texto;
        OnPropertyChanged(nameof(Mensaje));
    }

    // 🔔 Notificación de cambios
    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged(string propiedad) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
}