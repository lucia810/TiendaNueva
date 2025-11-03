using TiendaNueva.Models;
using TiendaNueva.Services;

namespace TiendaNueva;

public partial class AltasPage : ContentPage
{
    private List<Cliente> clientes = new();

    public AltasPage()
    {
        InitializeComponent();
        _ = CargarClientes(); // Llamada segura al método async
    }

    private async Task CargarClientes()
    {
        try
        {
            clientes = await ClienteService.CargarClientesAsync();
            RefrescarLista();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudieron cargar los clientes: {ex.Message}", "OK");
        }
    }

    private void OnClienteSeleccionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Cliente seleccionado)
        {
            NombreEntry.Text = seleccionado.Nombre;
            ApellidosEntry.Text = seleccionado.Apellidos;
            CiudadEntry.Text = seleccionado.Ciudad;
            CorreoEntry.Text = seleccionado.Correo;
            ComentariosEditor.Text = seleccionado.Comentarios;
            VipSwitch.IsToggled = seleccionado.EsVIP;
        }
    }

    private async void OnAñadirClicked(object sender, EventArgs e)
    {
        if (!CamposValidos())
        {
            await DisplayAlert("Error", "Todos los campos deben estar llenos.", "OK");
            return;
        }

        if (clientes.Any(c => c.Correo.Equals(CorreoEntry.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlert("Error", "El cliente ya existe.", "OK");
            return;
        }

        var nuevo = new Cliente
        {
            Nombre = NombreEntry.Text.Trim(),
            Apellidos = ApellidosEntry.Text.Trim(),
            Ciudad = CiudadEntry.Text.Trim(),
            Correo = CorreoEntry.Text.Trim(),
            Comentarios = ComentariosEditor.Text.Trim(),
            EsVIP = VipSwitch.IsToggled
        };

        clientes.Add(nuevo);
        RefrescarLista();
        await DisplayAlert("Éxito", "Cliente añadido correctamente.", "OK");
        LimpiarCampos();
    }

    private async void OnModificarClicked(object sender, EventArgs e)
    {
        if (!CamposValidos())
        {
            await DisplayAlert("Error", "Todos los campos deben estar llenos.", "OK");
            return;
        }

        var cliente = clientes.FirstOrDefault(c => c.Correo.Equals(CorreoEntry.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (cliente == null)
        {
            await DisplayAlert("Error", "El cliente no existe.", "OK");
            return;
        }

        cliente.Nombre = NombreEntry.Text.Trim();
        cliente.Apellidos = ApellidosEntry.Text.Trim();
        cliente.Ciudad = CiudadEntry.Text.Trim();
        cliente.Comentarios = ComentariosEditor.Text.Trim();
        cliente.EsVIP = VipSwitch.IsToggled;

        RefrescarLista();
        await DisplayAlert("Éxito", "Cliente modificado correctamente.", "OK");
        LimpiarCampos();
    }

    private async void OnBorrarClicked(object sender, EventArgs e)
    {
        var cliente = clientes.FirstOrDefault(c => c.Correo.Equals(CorreoEntry.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (cliente == null)
        {
            await DisplayAlert("Error", "Debe seleccionar un cliente para borrar.", "OK");
            return;
        }

        clientes.Remove(cliente);
        RefrescarLista();
        await DisplayAlert("Éxito", "Cliente borrado correctamente.", "OK");
        LimpiarCampos();
    }

    private void OnLimpiarClicked(object sender, EventArgs e) => LimpiarCampos();

    private void LimpiarCampos()
    {
        NombreEntry.Text = string.Empty;
        ApellidosEntry.Text = string.Empty;
        CiudadEntry.Text = string.Empty;
        CorreoEntry.Text = string.Empty;
        ComentariosEditor.Text = string.Empty;
        VipSwitch.IsToggled = false;
        ClientesListView.SelectedItem = null;
    }

    private void RefrescarLista()
    {
        ClientesListView.ItemsSource = null;
        ClientesListView.ItemsSource = clientes.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombre).ToList();
    }

    private bool CamposValidos()
    {
        return !string.IsNullOrWhiteSpace(NombreEntry.Text) &&
               !string.IsNullOrWhiteSpace(ApellidosEntry.Text) &&
               !string.IsNullOrWhiteSpace(CiudadEntry.Text) &&
               !string.IsNullOrWhiteSpace(CorreoEntry.Text);
    }
}