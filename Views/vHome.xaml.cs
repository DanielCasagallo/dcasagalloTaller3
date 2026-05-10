namespace dcasagalloT2.Views;

public partial class vHome : ContentPage
{
    string tipo_identificacion;
    string identificacion;
    string nombres;
    string apellidos;
    string fecha;
    string correo;
    decimal salario;
    decimal aporte;

	public vHome()
	{
		InitializeComponent();

    }

    public vHome(string tipo_identificacion_registro, string identificacion_registro, string nombres_registro, string apellidos_registro, string fecha_registro, string correo_registro, decimal salario_registro, decimal aporte_registro)
    {
        InitializeComponent();

        tipo_identificacion = tipo_identificacion_registro;
        identificacion = identificacion_registro;
        nombres = nombres_registro;
        apellidos = apellidos_registro;
        fecha = fecha_registro;
        correo = correo_registro;
        salario = salario_registro;
        aporte = aporte_registro;

        // Inicializar los labels con los datos
        lblIdentificación.Text = tipo_identificacion + ": " + identificacion;
        lblNombres.Text = "Nombre: " + nombres;
        lblApellidos.Text = "Apellidos: " + apellidos;
        lblFecha.Text = "Fecha: " + fecha;
        lblCorreo.Text = "Correo: " + correo;
        lblSalario.Text = "Salario: " + salario;
        lblAporteIESS.Text = "Aporte IESS: " + aporte_registro;
    }

    private void btnGuardar_Clicked(object sender, EventArgs e)
    {

        // Enviar todo a archivo TXT
        string contenido =
            $"Identificación: {tipo_identificacion} - {identificacion}\n" +
            $"Nombres: {nombres}\n" +
            $"Apellidos: {apellidos}\n" +
            $"Fecha: {fecha}\n" +
            $"Correo: {correo}\n" +
            $"Salario: {salario}\n" +
            $"Aporte IESS: {aporte}\n";

        string rutaArchivo = Path.Combine(FileSystem.AppDataDirectory, "registro.txt");

        File.WriteAllTextAsync(rutaArchivo, contenido);

        //await DisplayAlert("Éxito", $"Datos guardados correctamente en:\n{rutaArchivo}", "Cerrar");
        DisplayAlertAsync("Éxito", $"Datos guardados correctamente", "Cerrar");
    }
}