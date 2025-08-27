using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProyectoEvaluación.Pages
{
    /// <summary>
    /// Lógica de interacción para Pagina_Inicial.xaml
    /// </summary>
    public partial class Pagina_Inicial : Page
    {

        public Pagina_Inicial()
        {

                
        }

        // Evento para borrar el contenido del TextBox al obtener el foco
        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox != null && textBox.Text == "Me llamo...")
            {
                textBox.Text = string.Empty; // Borrar el texto
            }
        }

        // Evento para manejar la tecla Enter
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                String name = nombre.Text;
                NavigationService.Navigate(new Colores_Inicio(name));
            }
        }

        private void abrirDocumentacion(object sender, RoutedEventArgs e)
        {
            try
            {
                string rutaPDF = "E:\\Proyectos\\ProyectoEvaluación Diseño\\ProyectoEvaluación\\Documentacion.pdf"; //Cambiar por la que corresponda

                if (System.IO.File.Exists(rutaPDF))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = rutaPDF,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("El archivo PDF no se encontró.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al abrir el PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
