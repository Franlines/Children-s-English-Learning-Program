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

namespace ProyectoEvaluación.Pages
{


    public partial class Resultado_Matematicas : Page
    {
        string name;
        int puntuacionColores;
        int puntuacionNumeros;
        public Resultado_Matematicas(string name, int puntuacionColores, int puntuacionNumeros)
        {
            this.name = name;
            this.puntuacionColores = puntuacionColores;
            this.puntuacionNumeros = puntuacionNumeros;
            InitializeComponent();
            Titulo.Text = "¡Enhorabuena " + name + "!";
            TextoPuntuacion.Text = "Has sacado una puntuacion de " + puntuacionNumeros.ToString() + "/3";
        }

        private void ReiniciarNumero(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Esto volverá a comenzar el tema de Números",
                "¿Estás seguro/a?",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            // Si el usuario hace clic en "Sí", navegar a la nueva página
            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new Numeros1(name, puntuacionColores));
            }
        }

        private void Finalizar(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
