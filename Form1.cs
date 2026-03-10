using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Napoleon_Web_Browser
{
    public partial class frmNavegador : Form
    {
        public frmNavegador()
        {
            InitializeComponent();
        }

        private void btnIr_Click(object sender, EventArgs e)
        {
            //Aqui se verifica si el texto ingresado en el cuadro de texto comienza con "http://" o "https://".
            //Si es así, se utiliza la URL tal cual. De lo contrario, se le agrega "http://" al inicio para formar una URL válida.
            navegadorWeb.Source = new Uri(txtURL.Text.StartsWith("http://") || txtURL.Text.StartsWith("https://") ? txtURL.Text : "http://" + txtURL.Text);
        }

        private void txtURL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Llama al evento del botón "Ir" para navegar a la URL ingresada.
                btnIr_Click(sender, e);
                // Evita que el sonido de "ding" se reproduzca al presionar Enter.
                e.Handled = true;
                // Evita que el cuadro de texto procese la tecla Enter como un carácter.
                e.SuppressKeyPress = true;
            }

        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
          //ir hacia atras en el historial de navegación
           navegadorWeb.GoBack();
        }

        private void btnAdelante_Click(object sender, EventArgs e)
        {   
            //Ir hacia delante en el navegador.
            navegadorWeb.GoForward();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            navegadorWeb.Refresh();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            navegadorWeb.Stop();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            try
            {
                string homePath = System.IO.Path.Combine(Application.StartupPath, @"Homepage\home.html");
                navegadorWeb.Source = new Uri(homePath, UriKind.Absolute);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido cargar la página de inicio: " + ex.Message);
            }
        }

        private void frmNavegador_KeyDown(object sender, KeyEventArgs e)
        {
            //f5 para actualizar
            if (e.KeyCode == Keys.F5)
            {
                navegadorWeb.Refresh();
            }

            if (e.KeyCode == Keys.Escape)
            {
                navegadorWeb.Stop();
            }

            if ((e.KeyCode == Keys.Alt) && (e.KeyCode == Keys.D))
            {
                // Acción para Alt + D
                txtURL.Focus();
            }
        }

        private void frmNavegador_Load(object sender, EventArgs e)
        {
            try
            {
                // Suscribir al evento de navegación completada
                navegadorWeb.NavigationCompleted += NavigadorWeb_NavigationCompleted;

                string homePath = System.IO.Path.Combine(Application.StartupPath, @"Homepage\home.html");
                navegadorWeb.Source = new Uri(homePath, UriKind.Absolute);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido cargar la página de inicio: " + ex.Message);
            }
        }

        private void NavigadorWeb_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            // Actualizar txtURL con la URL actual del navegador
            if (navegadorWeb.Source != null)
            {
                txtURL.Text = navegadorWeb.Source.AbsoluteUri;
            }
        }

    }
}
