namespace TallerSemana3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new Views.IngresoContactoPage());
    }
}