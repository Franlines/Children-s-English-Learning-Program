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
    /// <summary>
    /// Lógica de interacción para Numeros_Inicio.xaml
    /// </summary>
    public partial class Numeros_Inicio : Page
    {
        string name;
        int puntuacionColores;
        private DispatcherTimer timer;
        public Numeros_Inicio(string name, int puntuacionColores)
        {
            this.name = name;
            this.puntuacionColores = puntuacionColores;
            InitializeComponent();
            StartTimer();
        }
        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5); // Configura el tiempo a 5 segundos
            timer.Tick += Timer_Tick; // Suscribirse al evento Tick
            timer.Start(); // Inicia el temporizador
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop(); // Detiene el temporizador
            NavigationService.Navigate(new Numeros1(name, puntuacionColores)); // Navega a la página de destino
        }
    }
}