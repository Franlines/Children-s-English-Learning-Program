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
using System.Windows.Threading;

namespace ProyectoEvaluación.Pages
{
    public partial class Colores2 : Page
    {
        private DispatcherTimer timer;
        private String name;
        private int puntacionColores;
        private int fallos = 0;

        public Colores2(String name, int puntuacion)
        {
            this.name = name;
            this.puntacionColores = puntuacion;
            InitializeComponent();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox redComboBox = Red;
            ComboBox brownComboBox = Brown;
            ComboBox blueComboBox = Blue;

            if (redComboBox.SelectedItem != null && 
                brownComboBox.SelectedItem != null && 
                blueComboBox.SelectedItem != null)
            {
                ComboBoxItem redSelectedItem = redComboBox.SelectedItem as ComboBoxItem;
                ComboBoxItem brownSelectedItem = brownComboBox.SelectedItem as ComboBoxItem;
                ComboBoxItem blueSelectedItem = blueComboBox.SelectedItem as ComboBoxItem;

                bool isRedCorrect = redSelectedItem.Content.ToString() == redComboBox.Name;
                bool isBrownCorrect = brownSelectedItem.Content.ToString() == brownComboBox.Name;
                bool isBlueCorrect = blueSelectedItem.Content.ToString() == blueComboBox.Name;

                if (isRedCorrect && isBrownCorrect && isBlueCorrect)
                {
                    ResultTextBlock.Text = "¡Correcto!";
                    ResultTextBlock.Foreground = Brushes.Green;
                    if (fallos < 2) { 
                    puntacionColores++;
                    }
                    StartTimer();
                }
                else
                {
                    ResultTextBlock.Text = "Intenta de nuevo.";
                    ResultTextBlock.Foreground = Brushes.Red;
                    fallos++;
                }
            }
        }
        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop(); 
            NavigationService.Navigate(new Colores3(name, puntacionColores));
        }

        private void ReiniciarColor(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Esto volverá a comenzar el tema de Colores",
                "¿Estás seguro/a?",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );
            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new Colores1(name));
            }
        }

        private void Reiniciar(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Colores2(name, puntacionColores));
        }
    }
}
