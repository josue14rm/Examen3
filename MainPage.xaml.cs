namespace Examen3;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		if(EntNombre.Text=="")
		{
			LBSaludo.Text = "Escribe tu nombre";
			return;
		}else{
			String nombre = EntNombre.Text;
			LBSaludo.Text = "Hola " + nombre;
			return;
		}
	}
}
