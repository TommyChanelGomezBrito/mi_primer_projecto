using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace mi_primer_projecto
{
    internal class Ventana
    {
        // Larghezza della finestra della console
        public int Ancho { get; set; }

        // Altezza della finestra della console
        public int Altura { get; set; }

        // Colore di sfondo della console
        public ConsoleColor Color { get; set; }

        // Punto che rappresenta l'angolo in alto a sinistra del bordo
        public Point LimiteSuperior { get; set; }

        // Punto che rappresenta l'angolo in basso a destra del bordo
        public Point LimiteInferior { get; set; }

        public Ventana(int ancho, int altura, ConsoleColor color, Point limiteSuperior,
            Point limiteInferior)
        {
            Ancho = ancho;
            Altura = altura;
            Color = color;
            LimiteSuperior = limiteSuperior;
            LimiteInferior = limiteInferior;
            Init();
        }

        private void Init()
        {
            Console.SetWindowSize(Ancho, Altura); // Imposta dimensioni finestra
            Console.Title = "tommy";             // Imposta titolo finestra
            Console.BackgroundColor = Color;     // Imposta colore sfondo
            Console.CursorVisible = false;       // Nasconde il cursore
            Console.Clear();                     // Pulisce la console applicando il colore

        }
        // Questa funzione inizializza la finestra della console
        // Imposta dimensioni, titolo, colore di sfondo e nasconde il cursore


        public void DibujarMrco()
        {
            Console.ForegroundColor = ConsoleColor.Red; // Imposta colore del bordo

            // Disegna le linee orizzontali (sopra e sotto)
            for (int i = LimiteSuperior.X; i <= LimiteInferior.X; i++)
            {
                Console.SetCursorPosition(i, LimiteSuperior.Y);
                Console.Write("═");

                Console.SetCursorPosition(i, LimiteInferior.Y);
                Console.Write("═");
            }

            // Disegna le linee verticali (sinistra e destra)
            for (int i = LimiteSuperior.Y; i <= LimiteInferior.Y; i++)
            {
                Console.SetCursorPosition(LimiteSuperior.X, i);
                Console.Write("║");

                Console.SetCursorPosition(LimiteInferior.X, i);
                Console.Write("║");
            }

            // Disegna gli angoli del bordo
            Console.SetCursorPosition(LimiteSuperior.X, LimiteSuperior.Y);
            Console.Write("╔");

            Console.SetCursorPosition(LimiteSuperior.X, LimiteInferior.Y);
            Console.Write("╚");

            Console.SetCursorPosition(LimiteInferior.X, LimiteSuperior.Y);
            Console.Write("╗");

            Console.SetCursorPosition(LimiteInferior.X, LimiteInferior.Y);
            Console.Write("╝");
        }
        // Questa funzione disegna un bordo (frame) nella console
        // Usa caratteri speciali per creare linee e angoli
        // Il bordo è definito dai punti LimiteSuperior e LimiteInferior
    }
}