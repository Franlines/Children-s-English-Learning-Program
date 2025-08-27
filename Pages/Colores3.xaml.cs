using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ProyectoEvaluación.Pages
{
    public partial class Colores3 : Page
    {
        private DispatcherTimer timer;
        private string selectedColor = "";
        private TextBlock selectedText;
        private string name;
        private int puntuacionColores;
        private int contadorAciertos = 0;
        public Colores3(string name, int puntuacion)
        {
            this.name = name;
            this.puntuacionColores = puntuacion;
            InitializeComponent();
        }

        private void recogerTexto(object sender, MouseButtonEventArgs e)
        {
            selectedText = (TextBlock)sender;
            selectedText.Opacity = 0.2f;
            selectedColor = selectedText.Text;
        }

        private void comprobarColor(object sender, MouseButtonEventArgs e)
        {
            Rectangle rectangle = (Rectangle)sender;
                if (rectangle.Name.Equals(selectedColor))
                {
                    rectangle.Stroke = new SolidColorBrush(Colors.Green);
                    rectangle.StrokeThickness = 5;
                    selectedText.Visibility = Visibility.Hidden;
                    contadorAciertos++;
                    if (contadorAciertos == 9)
                    {
                    TextoSuperior.Text = "¡Bien Hecho!";
                    TextoSuperior.Foreground = Brushes.Green;
                    puntuacionColores++;
                        StartTimer();
                    }
                }
                else if(selectedText!= null)
                {
                    selectedText.Opacity = 1;
                    selectedText = null;
                    selectedColor = "BadColor";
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
            NavigationService.Navigate(new ResultadoColores(name, puntuacionColores)); 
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
            NavigationService.Navigate(new Colores3(name, puntuacionColores));
        }
    }
}
