using System;
using System.Collections.Generic;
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
using System.Xml.Linq;

namespace ProyectoEvaluación.Pages
{
    /// <summary>
    /// Lógica de interacción para ResultadoColores.xaml
    /// </summary>
    public partial class ResultadoColores : Page
    {
        string name;
        int puntuacionColores;
        public ResultadoColores(string name, int puntuacion)
        {
            this.name = name;  
            this.puntuacionColores = puntuacion;
            InitializeComponent();
            if (puntuacion == 3)
            {
                Titulo.Text = "¡Enhorabuena " + name + "!";
            }
            else if (puntuacion == 2)
            {
                Titulo.Text = "¡Ya casi lo tenias " + name + "!";
            }
            else
            {
                Titulo.Text = "Vuelve a intentarlo. ¡Tú puedes " + name + "!";
            }
            TextoPuntuacion.Text = "Has sacado una puntuacion de " + puntuacion.ToString() + "/3";
        }

        private void ReiniciarColor(object sender, RoutedEventArgs e)
        {
            // Mostrar MessageBox de confirmación
            MessageBoxResult result = MessageBox.Show(
                "Esto volverá a comenzar el tema de Colores",
                "¿Estás seguro/a?",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            // Si el usuario hace clic en "Sí", navegar a la nueva página
            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new Colores1(name));
            }
        }

        private void Next(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Numeros_Inicio(name, puntuacionColores));
        }
    }
}