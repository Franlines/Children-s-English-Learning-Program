using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Lógica de interacción para Numeros2.xaml
    /// </summary>
    public partial class Numeros2 : Page
    {
        // Diccionario de números y sus traducciones
        private readonly Dictionary<int, string> numberTranslations = new Dictionary<int, string>
        {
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

        private int targetNumber;
        private int targetRow;
        private int targetColumn;
        private int puntuacionColores;
        private int puntuacionNumeros;
        Random random = new Random();
        string name;


        public Numeros2(string name, int puntuacionColores, int puntuacionNumeros)
        {
            this.name = name;
            this.puntuacionNumeros = puntuacionNumeros;
            this.puntuacionColores = puntuacionColores;
            InitializeComponent();
            FillMatrix();

            targetNumber = random.Next(1, 101);
            targetRow = random.Next(0, 5);
            targetColumn = random.Next(0, 5);

            string nombreBoton = "Button" + targetRow + targetColumn;
            Button button = (Button)FindName(nombreBoton);
            button.Content = targetNumber;

            translationTextBlock.Text = numberTranslations[targetNumber];
            this.name = name;
            this.puntuacionColores = puntuacionColores;
            this.puntuacionNumeros = puntuacionNumeros;
        }

        private void FillMatrix()
        {
            int number = 1; // Contador para los números de los botones
            foreach (UIElement element in matrixGrid.Children)
            {
                if (element is Button button)
                {
                    number = random.Next(1, 101);
                    while (number == targetNumber)
                    {
                        number = random.Next(1, 101);
                    }

                    button.Content = number.ToString();
   
                }
            }
        }

        private void comprobar(object sender, RoutedEventArgs e)
        {
            // Obtener valores de los sliders
            int selectedRow = (int)rowSlider.Value;
            int selectedColumn = (int)columnSlider.Value;

            // Comprobar si coinciden con la fila y columna objetivo
            if (selectedRow == targetRow && selectedColumn == targetColumn)
            {
                MessageBox.Show($"Correcto! El número es {targetNumber}", "Congratulations", MessageBoxButton.OK, MessageBoxImage.Information);
                puntuacionNumeros++;
                NavigationService.Navigate(new Numeros3(name, puntuacionColores, puntuacionNumeros));
            }
            else
            {
                MessageBox.Show($"Incorrecto! el Número era {targetNumber}", "Incorrect", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService.Navigate(new Numeros3(name, puntuacionColores, puntuacionNumeros));
            }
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
            NavigationService.Navigate(new Numeros2(name, puntuacionColores, puntuacionNumeros));
        }
    }
}