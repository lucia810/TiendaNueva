using TiendaNueva.Models;
using TiendaNueva.Services;

namespace TiendaNueva;

public partial class ConsultaListaPage : ContentPage
{
    private List<Cliente> todosLosClientes = new();

    public ConsultaListaPage()
    {
        InitializeComponent();
        CargarClientes();
    }

    private async void CargarClientes()
    {
        todosLosClientes = await ClienteService.CargarClientesAsync();

        // Cargar ciudades únicas en el Picker
        var ciudades = todosLosClientes.Select(c => c.Ciudad).Distinct().OrderBy(c => c).ToList();
        ciudades.Insert(0, "Todas");
        CiudadPicker.ItemsSource = ciudades;
        CiudadPicker.SelectedIndex = 0;

        ActualizarLista();
    }

    private void CiudadPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        ActualizarLista();
    }

    private void VipSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        ActualizarLista();
    }

    private void ActualizarLista()
    {
        var ciudadSeleccionada = CiudadPicker.SelectedItem?.ToString();
        var soloVIP = VipSwitch.IsToggled;

        var filtrados = todosLosClientes.Where(c =>
            (ciudadSeleccionada == "Todas" || c.Ciudad == ciudadSeleccionada) &&
            (!soloVIP || c.EsVIP)).ToList();

        ClientesView.ItemsSource = filtrados;
    }
}