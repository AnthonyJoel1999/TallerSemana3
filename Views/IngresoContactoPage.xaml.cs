using TallerSemana3.Models;

namespace TallerSemana3.Views;

public partial class IngresoContactoPage : ContentPage
{
    public IngresoContactoPage()
    {
        InitializeComponent();
    }

    private async void OnGuardar(object sender, EventArgs e)
    {
        // VALIDACIONES BÁSICAS
        if (pickerTipo.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Seleccione tipo ID", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtId.Text))
        {
            await DisplayAlert("Error", "Ingrese ID", "OK");
            return;
        }

        if (!decimal.TryParse(txtSalario.Text, out decimal salario) || salario <= 0)
        {
            await DisplayAlert("Error", "Salario inválido", "OK");
            return;
        }

        Contacto c = new Contacto
        {
            TipoIdentificacion = pickerTipo.SelectedItem.ToString(),
            Identificacion = txtId.Text,
            Nombres = txtNombres.Text,
            Apellidos = txtApellidos.Text,
            FechaNacimiento = dpFecha.Date,
            Correo = txtCorreo.Text,
            Salario = salario
        };

        await Navigation.PushAsync(new ResumenContactoPage(c));
    }
}