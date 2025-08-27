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
    /// Lógica de interacción para Numeros1.xaml
    /// </summary>
    public partial class Numeros1 : Page
    {
        string name;
        int numeroPregunta = 1;
        int puntuacionColores;
        int puntuacionNumeros = 0;
        int num1, num2, num3, resultado, respuestaCorrecta;
        Random rnd = new Random();
        Dictionary<int, string> numbersInEnglish = new Dictionary<int, string>(){
    { 1, "One" },
    { 2, "Two" },
    { 3, "Three" },
    { 4, "Four" },
    { 5, "Five" },
    { 6, "Six" },
    { 7, "Seven" },
    { 8, "Eight" },
    { 9, "Nine" },
    { 10, "Ten" },
    { 11, "Eleven" },
    { 12, "Twelve" },
    { 13, "Thirteen" },
    { 14, "Fourteen" },
    { 15, "Fifteen" },
    { 16, "Sixteen" },
    { 17, "Seventeen" },
    { 18, "Eighteen" },
    { 19, "Nineteen" },
    { 20, "Twenty" },
    { 21, "Twenty-one" },
    { 22, "Twenty-two" },
    { 23, "Twenty-three" },
    { 24, "Twenty-four" },
    { 25, "Twenty-five" },
    { 26, "Twenty-six" },
    { 27, "Twenty-seven" },
    { 28, "Twenty-eight" },
    { 29, "Twenty-nine" },
    { 30, "Thirty" },
    { 31, "Thirty-one" },
    { 32, "Thirty-two" },
    { 33, "Thirty-three" },
    { 34, "Thirty-four" },
{ 35, "Thirty-five" },
{ 36, "Thirty-six" },
{ 37, "Thirty-seven" },
{ 38, "Thirty-eight" },
{ 39, "Thirty-nine" },
{ 40, "Forty" },
{ 41, "Forty-one" },
{ 42, "Forty-two" },
{ 43, "Forty-three" },
{ 44, "Forty-four" },
{ 45, "Forty-five" },
{ 46, "Forty-six" },
{ 47, "Forty-seven" },
{ 48, "Forty-eight" },
{ 49, "Forty-nine" },
{ 50, "Fifty" },
{ 51, "Fifty-one" },
{ 52, "Fifty-two" },
{ 53, "Fifty-three" },
{ 54, "Fifty-four" },
{ 55, "Fifty-five" },
{ 56, "Fifty-six" },
{ 57, "Fifty-seven" },
{ 58, "Fifty-eight" },
{ 59, "Fifty-nine" },
{ 60, "Sixty" },
{ 61, "Sixty-one" },
{ 62, "Sixty-two" },
{ 63, "Sixty-three" },
{ 64, "Sixty-four" },
{ 65, "Sixty-five" },
{ 66, "Sixty-six" },
{ 67, "Sixty-seven" },
{ 68, "Sixty-eight" },
{ 69, "Sixty-nine" },
{ 70, "Seventy" },
{ 71, "Seventy-one" },
{ 72, "Seventy-two" },
{ 73, "Seventy-three" },
{ 74, "Seventy-four" },
{ 75, "Seventy-five" },
{ 76, "Seventy-six" },
{ 77, "Seventy-seven" },
{ 78, "Seventy-eight" },
{ 79, "Seventy-nine" },
{ 80, "Eighty" },
{ 81, "Eighty-one" },
{ 82, "Eighty-two" },
{ 83, "Eighty-three" },
{ 84, "Eighty-four" },
{ 85, "Eighty-five" },
{ 86, "Eighty-six" },
{ 87, "Eighty-seven" },
{ 88, "Eighty-eight" },
{ 89, "Eighty-nine" },
{ 90, "Ninety" },
{ 91, "Ninety-one" },
{ 92, "Ninety-two" },
{ 93, "Ninety-three" },
{ 94, "Ninety-four" },
{ 95, "Ninety-five" },
{ 96, "Ninety-six" },
{ 97, "Ninety-seven" },
{ 98, "Ninety-eight" },
{ 99, "Ninety-nine" },
{ 100, "One hundred" }
};
        public Numeros1(string name, int puntuacionColores)
        {
            this.name = name;
            this.puntuacionColores = puntuacionColores;
            InitializeComponent();
            nuevaPregunta();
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
            NavigationService.Navigate(new Numeros1(name, puntuacionColores));
        }

        private void asignarDatos()
        {
            switch (respuestaCorrecta)
            {
                case 1:
                    Respuesta1.Content = numbersInEnglish[resultado];
                    Respuesta2.Content = numbersInEnglish[resultado + 1];
                    Respuesta3.Content = numbersInEnglish[resultado - 1];
                    Respuesta4.Content = numbersInEnglish[resultado - 2];
                    break;
                case 2:
                    Respuesta2.Content = numbersInEnglish[resultado];
                    Respuesta1.Content = numbersInEnglish[resultado + 1];
                    Respuesta3.Content = numbersInEnglish[resultado - 1];
                    Respuesta4.Content = numbersInEnglish[resultado - 2];
                    break;
                case 3:
                    Respuesta3.Content = numbersInEnglish[resultado];
                    Respuesta1.Content = numbersInEnglish[resultado + 1];
                    Respuesta2.Content = numbersInEnglish[resultado - 1];
                    Respuesta4.Content = numbersInEnglish[resultado - 2];
                    break;
                case 4:
                    Respuesta4.Content = numbersInEnglish[resultado];
                    Respuesta1.Content = numbersInEnglish[resultado + 1];
                    Respuesta3.Content = numbersInEnglish[resultado - 1];
                    Respuesta2.Content = numbersInEnglish[resultado - 2];
                    break;
            }
        }

        private async void comprobar(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;

            if (rb.Content.Equals(numbersInEnglish[resultado]))
            {
                // Incrementa o cambia según la pregunta actual
                if (numeroPregunta < 4)
                {
                    numeroPregunta++;
                    nuevaPregunta();
                }
                else if (numeroPregunta == 4)
                {
                    TextoDemonio.Text = "Enhorabuena, has pasado la prueba correctamente";
                }

                // Actualiza los corazones y muestra mensajes según la pregunta
                if (numeroPregunta == 2)
                {
                    Corazon3.Visibility = Visibility.Hidden;
                    TextoDemonio.Text = "Lo has hecho bien, veamos como se te da ahora";
                }
                else if (numeroPregunta == 3)
                {
                    Corazon2.Visibility = Visibility.Hidden;
                    TextoDemonio.Text = "Maldición, muy bien, vamos con la pregunta final";
                }
                else if (numeroPregunta == 4)
                {
                    puntuacionNumeros++;
                    Corazon1.Visibility = Visibility.Hidden;
                    TextoDemonio.Text = "¡Mi más sincera enhorabuena!";
                    // Retrasar antes de navegar, asegurando que lo anterior ya se ejecutó
                    await WaitTwoSecondsAsync();

                    NavigationService.Navigate(new Numeros2(name, puntuacionColores, puntuacionNumeros));
                }
            }
            else
            {
                // Si la respuesta es incorrecta
                TextoDemonio.Text = "Jajaja, te has equivocado, pero como soy compasivo, tienes otra oportunidad";
            }
        }

        public async Task WaitTwoSecondsAsync()
        {
            await Task.Delay(2000); // Espera 2000 milisegundos (2 segundos)
            Console.WriteLine("Han pasado 2 segundos");
        }

        private void nuevaPregunta()
        {
            switch (numeroPregunta)
            {
                case 1:
                    num1 = rnd.Next(1, 33);
                    num2 = rnd.Next(1, 33);
                    num3 = rnd.Next(1, 33);
                    respuestaCorrecta = rnd.Next(1, 5);
                    resultado = num1 + num2 + num3;
                    TextoCuentas.Text = num1 + " + " + num2 + " + " + num3;
                    asignarDatos();
                    break;
                case 2:
                    num1 = rnd.Next(25, 50);
                    num2 = rnd.Next(25, 50);
                    num3 = rnd.Next(1, 50);
                    respuestaCorrecta = rnd.Next(1, 5);
                    resultado = num1 + num2 - num3;
                    TextoCuentas.Text = num1 + " + " + num2 + " - " + num3;
                    asignarDatos();
                    break;
                case 3:
                    num1 = rnd.Next(1, 25);
                    num2 = rnd.Next(5, 11);
                    num3 = rnd.Next(5, 11);
                    respuestaCorrecta = rnd.Next(1, 5);
                    resultado = num2 * num3 - num1;
                    TextoCuentas.Text = num2 + " x " + num3 + " - " + num1;
                    asignarDatos();
                    break;
            }
            Respuesta1.IsChecked = false;
            Respuesta2.IsChecked = false;
            Respuesta3.IsChecked = false;
            Respuesta4.IsChecked = false;
        }
    }
}
