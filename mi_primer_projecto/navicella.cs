using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace mi_primer_projecto
{
    internal class Navicella
    {
        // Quantità di vita della navicella (energia o salute)
        public float Vida { get; set; }

        // Posizione attuale della navicella nella console (coordinate X,Y)
        public Point Posicion { get; set; }

        // Colore con cui verrà disegnata la navicella
        public ConsoleColor Color { get; set; }

        // Riferimento alla finestra (area di gioco)
        public Ventana VentanaA { get; set; }

        // Lista di tutti i punti occupati dalla navicella (serve per cancellarla)
        public List<Point> PosicionesNave { get; set; }
        public List<Proiettile> Proiettili { get; set; }


        public Navicella(Point posicion, ConsoleColor color, Ventana ventana)
        {
            Posicion = posicion;
            Color = color;
            VentanaA = ventana;
            Vida = 100; // valore iniziale della vita
            PosicionesNave = new List<Point>();
            Proiettili = new List<Proiettile>();
        }

        public void Dibujar()
        {
            Console.ForegroundColor = Color;

            int x = Posicion.X;
            int y = Posicion.Y;

            // Disegno della navicella usando caratteri ASCII
            Console.SetCursorPosition(x + 3, y);
            Console.Write("A");

            Console.SetCursorPosition(x + 1, y + 1);
            Console.Write("<{x}>");

            Console.SetCursorPosition(x, y + 2);
            Console.Write("± W W ±");

            // Salva tutte le posizioni occupate dalla navicella
            PosicionesNave.Clear();

            PosicionesNave.Add(new Point(x + 3, y));

            PosicionesNave.Add(new Point(x + 1, y + 1));
            PosicionesNave.Add(new Point(x + 2, y + 1));
            PosicionesNave.Add(new Point(x + 3, y + 1));
            PosicionesNave.Add(new Point(x + 4, y + 1));
            PosicionesNave.Add(new Point(x + 5, y + 1));

            PosicionesNave.Add(new Point(x, y + 2));
            PosicionesNave.Add(new Point(x + 2, y + 2));
            PosicionesNave.Add(new Point(x + 4, y + 2));
            PosicionesNave.Add(new Point(x + 6, y + 2));
        }
        // Questa funzione disegna la navicella nella console
        // Usa caratteri ASCII per rappresentarla
        // Inoltre salva tutte le coordinate occupate per poterla cancellare dopo


        public void Borrar()
        {
            // Cancella ogni punto della navicella scrivendo uno spazio
            foreach (Point item in PosicionesNave)
            {
                Console.SetCursorPosition(item.X, item.Y);
                Console.Write(" ");
            }
        }
        // Questa funzione cancella la navicella dalla console
        // Serve per evitare che lasci "tracce" quando si muove


        public void Teclado(ref Point distancia, int velocidad)
        {
            ConsoleKeyInfo tecla = Console.ReadKey(true);

            // Controllo dei tasti WASD per il movimento
            if (tecla.Key == ConsoleKey.W)
                distancia = new Point(0, -1);

            if (tecla.Key == ConsoleKey.S)
                distancia = new Point(0, 1);

            if (tecla.Key == ConsoleKey.D)
                distancia = new Point(1, 0);

            if (tecla.Key == ConsoleKey.A)
                distancia = new Point(-1, 0);

            // Applica la velocità al movimento
            distancia.X *= velocidad;
            distancia.Y *= velocidad;

            // Aggiorna la posizione della navicella
            //Posicion = new Point(Posicion.X + distancia.X, Posicion.Y + distancia.Y);
            Point nuevaPosicion = new Point(Posicion.X + distancia.X,Posicion.Y + distancia.Y);

            // Limiti della finestra (con margine per la dimensione della nave)
            int minX = VentanaA.LimiteSuperior.X + 1;
            int maxX = VentanaA.LimiteInferior.X - 7; // larghezza navicella
            int minY = VentanaA.LimiteSuperior.Y + 1;
            int maxY = VentanaA.LimiteInferior.Y - 3; // altezza navicella

            // Controllo dei limiti
            if (nuevaPosicion.X >= minX && nuevaPosicion.X <= maxX &&
                nuevaPosicion.Y >= minY && nuevaPosicion.Y <= maxY)
            {
                Posicion = nuevaPosicion;
            }
            if (tecla.Key == ConsoleKey.Spacebar)
            {
                // posizione del proiettile (centro della nave)
                Point puntoDisparo = new Point(Posicion.X + 3, Posicion.Y - 1);

                Proiettili.Add(new Proiettile(puntoDisparo, VentanaA));
            }
        }
        // Questa funzione legge l'input da tastiera
        // Permette di muovere la navicella usando i tasti WASD
        // Aggiorna la posizione in base alla velocità


        public void Mover(int velocidad)
        {
            // Controlla se un tasto è stato premuto
            if (Console.KeyAvailable)
            {
                Borrar(); // cancella la posizione precedente

                Point distancia = new Point();

                Teclado(ref distancia, velocidad); // calcola il movimento

                Dibujar(); // ridisegna la navicella nella nuova posizione
            }
            // Muove tutti i proiettili
            for (int i = 0; i < Proiettili.Count; i++)
            {
                Proiettili[i].Muovere();
            }

            // Rimuove quelli non attivi
            Proiettili.RemoveAll(p => !p.Attivo);
        }
        // Questa funzione gestisce il movimento completo della navicella
        // Controlla input, cancella la posizione vecchia e disegna quella nuova
    }
}