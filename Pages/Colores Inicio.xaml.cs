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
    /// Lógica de interacción para PaginaInicial2.xaml
    /// </summary>
    public partial class Colores_Inicio : Page
    {
        private String name;
        private DispatcherTimer timer;
        public Colores_Inicio(String nombre)
        {
            InitializeComponent();
            name = nombre;
            saludo.Text = "Hola " + nombre + " hoy vamos a aprender algunas cosas en inglés.";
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
            NavigationService.Navigate(new Colores1(name)); // Navega a la página de destino
        }
    }
}
