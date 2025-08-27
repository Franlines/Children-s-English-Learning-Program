using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace ProyectoEvaluación
{
    public static class MusicManager
    {
        private static MediaPlayer mediaPlayer;

        static MusicManager()
        {
            mediaPlayer = new MediaPlayer();
            mediaPlayer.Open(new Uri(@"E:\Proyectos\ProyectoEvaluación Diseño\ProyectoEvaluación\music\music.mp3")); //Cambiar la ruta absoluta por la que corresponda.
            mediaPlayer.MediaEnded += (sender, e) =>
            {
                mediaPlayer.Position = TimeSpan.Zero;  // Reiniciar música cuando termine
                mediaPlayer.Play();  // Reproducir la música en bucle
            };
        }

        // Método para iniciar la música
        public static void PlayMusic()
        {
            if (mediaPlayer != null)
            {
                mediaPlayer.Play();  // Reproducir música
            }
        }

        // Método para detener la música
        public static void StopMusic()
        {
            if (mediaPlayer != null)
            {
                mediaPlayer.Stop();  // Detener música
            }
        }

        // Método para pausar la música
        public static void PauseMusic()
        {
            if (mediaPlayer != null)
            {
                mediaPlayer.Pause();  // Pausar música
            }
        }

        // Método para reanudar la música
        public static void ResumeMusic()
        {
            if (mediaPlayer != null)
            {
                mediaPlayer.Play();  // Reanudar música
            }
        }

        // Método para ajustar el volumen (opcional)
        public static void SetVolume(double volume)
        {
            if (mediaPlayer != null)
            {
                mediaPlayer.Volume = volume;  // Volumen entre 0.0 (silencio) y 1.0 (máximo volumen)
            }
        }
    }
}