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
    /// <summary>
    /// Lógica de interacción para Numeros3.xaml
    /// </summary>
    public partial class Numeros3 : Page
    {
        Dictionary<string, bool> result = new Dictionary<string, bool>
{
    {"first", false},
    {"second", false},
    {"third", false},
    {"fourth", false},
    {"fifth", false},
    {"sixth", false},
    {"seventh", false},
    {"eighth", false},
    {"ninth", false},
    {"tenth", false}
};
        string name;
        int aciertos = 0;
        int puntuacionColores;
        int puntuacionNumeros;
        public Numeros3(string name, int puntuacionColores, int puntuacionNumeros)
        {
            this.name = name;
            InitializeComponent();
            this.puntuacionColores = puntuacionColores;
            this.puntuacionNumeros = puntuacionNumeros;
        }

        private void myTextBoxChanged(object sender, TextChangedEventArgs e)
        {
            TextBox myTextBox = (TextBox)sender;
            string userInput = myTextBox.Text.ToLower();
            if (userInput == myTextBox.Name)
            {
                myTextBox.Background = Brushes.Green;
                result[userInput] = true;
                if (AreAllTrue(result))
                {
                    puntuacionNumeros++;
                    NavigationService.Navigate(new Resultado_Matematicas(name, puntuacionColores, puntuacionNumeros));
                }
            }
        }

        public bool AreAllTrue(Dictionary<string, bool> dictionary)
        {
            return dictionary.Values.All(value => value);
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

        private void Reiniciar(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Numeros3(name, puntuacionColores, puntuacionNumeros));
        }
    }
}
