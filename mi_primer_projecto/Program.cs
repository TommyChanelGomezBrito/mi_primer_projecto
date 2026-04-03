using mi_primer_projecto;
using System.Drawing;

// Oggetto che rappresenta la finestra di gioco
Ventana ventana;

// Oggetto che rappresenta la navicella del giocatore
Navicella navicella;

// Variabile che controlla se il gioco è attivo
bool Jugar = true;

void Iniciar()
{
    // Crea la finestra con dimensioni, colore e limiti del bordo
    ventana = new Ventana(160, 45, ConsoleColor.Black, new Point(5, 3), new Point(155, 43));

    // Disegna il bordo della finestra
    ventana.DibujarMrco();

    // Crea la navicella al centro dello schermo
    navicella = new Navicella(new Point(80, 30), ConsoleColor.White, ventana);

    // Disegna la navicella iniziale
    navicella.Dibujar();
}
// Questa funzione inizializza il gioco
// Crea la finestra, disegna il bordo e posiziona la navicella


void Game()
{
    // Ciclo principale del gioco
    while (Jugar)
    {
        // Permette alla navicella di muoversi continuamente
        navicella.Mover(2);
        Thread.Sleep(20);
    }

}
// Questa funzione contiene il loop principale del gioco
// Continua a eseguire finché Jugar è true
// Gestisce il movimento della navicella


// Avvia il gioco
Iniciar();

// Entra nel ciclo di gioco
Game();

Thread.Sleep(20);

// Mantiene la console aperta alla fine
Console.ReadKey();