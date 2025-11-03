using TiendaNueva.Models;
using TiendaNueva.Services;

namespace TiendaNueva;

public partial class ConsultaIndividualPage : ContentPage
{
    private List<Cliente> clientes = new();
    private int indiceActual = 0;

    public ConsultaIndividualPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        clientes = await ClienteService.CargarClientesAsync();

        if (clientes.Any())
        {
            indiceActual = 0;
            MostrarCliente(clientes[indiceActual]);
        }
        else
        {
            await DisplayAlert("Aviso", "No hay clientes disponibles.", "OK");
        }
    }

    private void OnBuscarChanged(object sender, TextChangedEventArgs e)
    {
        var texto = e.NewTextValue.ToLower();

        var resultado = clientes.FirstOrDefault(c =>
            c.Nombre.ToLower().Contains(texto) ||
            c.Apellidos.ToLower().Contains(texto) ||
            c.Correo.ToLower().Contains(texto));

        if (resultado != null)
        {
            indiceActual = clientes.IndexOf(resultado);
            MostrarCliente(resultado);
        }
    }

    private void MostrarCliente(Cliente cliente)
    {
        NombreLabel.Text = cliente.NombreCompleto;
        CorreoLabel.Text = cliente.Correo;
        CiudadLabel.Text = cliente.Ciudad;
        ComentariosLabel.Text = cliente.Comentarios;

    }

    private void OnAnteriorClicked(object sender, EventArgs e)
    {
        if (indiceActual > 0)
        {
            indiceActual--;
            MostrarCliente(clientes[indiceActual]);
        }
    }

    private void OnSiguienteClicked(object sender, EventArgs e)
    {
        if (indiceActual < clientes.Count - 1)
        {
            indiceActual++;
            MostrarCliente(clientes[indiceActual]);
        }
    }
}