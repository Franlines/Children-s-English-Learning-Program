using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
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
    /// <summary>
    /// Lógica de interacción para Colores1.xaml
    /// </summary>
    public partial class Colores1 : Page
    {
        private String name;
        private DispatcherTimer timer;
        private int numeroFallos = 0;
        private int puntuacionColores = 0;
        public Colores1(String nombre)
        {
            this.name = nombre;
            InitializeComponent();
            SetRandomColor();
        }


        private void SetRandomColor()
        {
            // Lista de colores y nombres
            var colors = new (string Name, Brush Brush)[]
            {
            ("RED", Brushes.Red),
            ("GREEN", Brushes.Green),
            ("BLUE", Brushes.Blue),
            ("YELLOW", Brushes.Yellow)
            };

            // Seleccionar un color aleatorio
            var random = new Random();
            var selectedColor = colors[random.Next(colors.Length)];

            // Asignar el texto y el color al Run
            colorTextRun.Text = selectedColor.Name;
            colorTextRun.Foreground = selectedColor.Brush;
        }

        private void comprobar(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if(colorTextRun.Text == button.Name)
            {
                acierto();
            }
            else
            {
                fallar();
            }
        }

        private void acierto()
        {
            puntuacionColores++;
            Respuesta.Text = "¡EFECTIVAMENTE!";
            Respuesta.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0a5c0a")); // Color verde
            StartTimer();
        }

        private async void fallar()
        {
            if (numeroFallos < 1)
            {
                numeroFallos++;
                Respuesta.Text = "Error, prueba otra vez.";
                Respuesta.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")); // Color rojo
            }
            else
            {
                Respuesta.Text = "Error," + colorTextRun.Text + " es el color...";
                Respuesta.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000")); // Color rojo

                BLUE.Background = new SolidColorBrush(Colors.LightGray);
                BLUE.Opacity = 0.5;
                GREEN.Background = new SolidColorBrush(Colors.LightGray);
                GREEN.Opacity = 0.5;
                YELLOW.Background = new SolidColorBrush(Colors.LightGray);
                YELLOW.Opacity = 0.5;
                RED.Background = new SolidColorBrush(Colors.LightGray);
                RED.Opacity = 0.5;

                switch (colorTextRun.Text){
                    case "YELLOW":
                        YELLOW.Background = new SolidColorBrush(Colors.Yellow);
                        YELLOW.Opacity = 1;
                        break;
                    case "RED":
                        RED.Background = new SolidColorBrush(Colors.Red);
                        RED.Opacity = 1;
                        break;
                    case "GREEN":
                        GREEN.Background = new SolidColorBrush(Colors.Green);
                        GREEN.Opacity = 1;
                        break;
                    case "BLUE":
                        BLUE.Background = new SolidColorBrush(Colors.Blue);
                        BLUE.Opacity = 1;
                        break;
                }
                await Task.Delay(2000);
                StartTimer();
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
            timer.Stop(); // Detiene el temporizador
            NavigationService.Navigate(new Colores2(name, puntuacionColores)); // Navega a la página de destino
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

        private void Reiniciar(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Colores1(name));
        }
    }
}
