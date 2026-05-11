using System.Text;
using TallerSemana3.Models;
using TallerSemana3.Services;

namespace TallerSemana3.Views;

public partial class ResumenContactoPage : ContentPage
{
    Contacto contacto;
    ArchivoService service = new();

    public ResumenContactoPage(Contacto c)
    {
        InitializeComponent();
        contacto = c;

        Mostrar();
    }

    void Mostrar()
    {
        lblNombre.Text = contacto.Nombres;
        lblApellido.Text = contacto.Apellidos;
        lblCorreo.Text = contacto.Correo;
        lblSalario.Text = "Salario: " + contacto.Salario;

        decimal iess = contacto.Salario * 0.0945m;
        lblIESS.Text = "IESS: " + iess;
    }

    private async void OnExportar(object sender, EventArgs e)
    {
        decimal iess = contacto.Salario * 0.0945m;

        string ruta = service.Guardar(contacto, iess);

        await DisplayAlert("OK", "Guardado en:\n" + ruta, "OK");
    }
}