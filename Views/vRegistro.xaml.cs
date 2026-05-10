using System.Text.RegularExpressions;

namespace dcasagalloT2.Views;

public partial class vRegistro : ContentPage
{
    public vRegistro()
    {
        InitializeComponent();
    }

    private async void btnGuardarUsuario_Clicked(object sender, EventArgs e)
    {
        // Validación picker seleccionado
        if (pIdentificacion.SelectedIndex == -1)
        {
            DisplayAlertAsync("Error", "Elige una identificación.", "Cerrar");
            return;
        }

        // Validación campos vacíos
        if (string.IsNullOrWhiteSpace(txtidentificacion.Text) ||
            string.IsNullOrWhiteSpace(txtNombres.Text) ||
            string.IsNullOrWhiteSpace(txtApellidos.Text) ||
            string.IsNullOrWhiteSpace(txtCorreo.Text) ||
            string.IsNullOrWhiteSpace(txtSalario.Text))
        {
            DisplayAlertAsync("Error", "Debe completar todos los campos.", "Cerrar");
            return;
        }

        string tipoIdentificacion = pIdentificacion.Items[pIdentificacion.SelectedIndex];
        string identificacion = txtidentificacion.Text.Trim();

        // Validar identificación según el tipo
        if (tipoIdentificacion == "CI")
        {
            if (!Regex.IsMatch(identificacion, @"^\d{10}$"))
            {
                DisplayAlertAsync("Error", "La CI debe contener exactamente 10 números.", "Cerrar");
                return;
            }
        }
        else if (tipoIdentificacion == "RUC")
        {
            if (!Regex.IsMatch(identificacion, @"^\d{13}$"))
            {
                DisplayAlertAsync("Error", "El RUC debe contener exactamente 13 números.", "Cerrar");
                return;
            }
        }
        else if (tipoIdentificacion == "Pasaporte")
        {
            if (string.IsNullOrWhiteSpace(identificacion))
            {
                DisplayAlertAsync("Error", "Ingrese el pasaporte.", "Cerrar");
                return;
            }
        }

        // Validar salario
        if (!decimal.TryParse(txtSalario.Text, out decimal salario))
        {
            await DisplayAlert("Error", "El salario debe contener solo números.", "Cerrar");
            return;
        }

        // Solo letras
        if (!Regex.IsMatch(txtNombres.Text, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") ||
            !Regex.IsMatch(txtApellidos.Text, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
        {
            DisplayAlertAsync("Error", "Los nombres y apellidos deben contener solo letras.", "Cerrar");
            return;
        }

        // Validar formato de correo
        if (!Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            DisplayAlertAsync("Error", "Ingrese un correo válido.", "Cerrar");
            return;
        }

        // Envío de datos
        string nombres_registro = txtNombres.Text.Trim();
        string apellidos_registro = txtApellidos.Text.Trim();
        string fecha_registro = dpFecha.Date.ToString(); 
        string correo_registro = txtCorreo.Text.Trim();

        decimal aporte = salario * 0.0945m;

        Navigation.PushAsync(new Views.vHome(
            tipoIdentificacion,
            identificacion,
            nombres_registro,
            apellidos_registro,
            fecha_registro,
            correo_registro,
            salario,
            aporte
        ));
    }
}