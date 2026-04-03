using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace mi_primer_projecto
    {
        internal class Proiettile
        {
            // Posizione attuale del proiettile
            public Point Posizione { get; set; }

            // Indica se il proiettile è ancora attivo
            public bool Attivo { get; set; }
            public Ventana VentanaA { get; set; }

         
            public Proiettile(Point posizione, Ventana ventana)
            {
            Posizione = posizione;
            VentanaA = ventana;
            Attivo = true;
            }
        public void Disegnare()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(Posizione.X, Posizione.Y);
            Console.Write("|");
        }

        public void Cancellare()
            {
                Console.SetCursorPosition(Posizione.X, Posizione.Y);
                Console.Write(" ");
            }

            public void Muovere()
            {
                Cancellare();

                // Movimento verso l'alto
                Posizione = new Point(Posizione.X, Posizione.Y - 1);

                Disegnare();

            // Se esce dallo schermo → disattiva
            //if (Posizione.Y <= 0)
            //    Attivo = false;
            if (Posizione.Y <= VentanaA.LimiteSuperior.Y + 1)
            {
                Attivo = false;
                return;
            }
        }
        }
    }

