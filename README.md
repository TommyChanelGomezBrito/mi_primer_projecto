# mi_primer_projecto
Questo è il mio primo progetto in C#, ispirato ai video tutorial che ho seguito su YouTube per capire come funzionano i giochi testuali in console. L’idea era creare qualcosa di simile a Space Invaders, partendo dalle basi: una finestra di gioco, una navicella controllabile e dei proiettili.
FINESTRA DI GIOVO
La finestra di gioco è l’area in cui tutto avviene. Ho impostato larghezza, altezza, colore di sfondo e bordi e caratteri ASCII per delimitare lo spazio di gioco. Questo mi permette di capire come gestire visivamente l’ambiente e di avere un riferimento chiaro per i movimenti della navicella e dei proiettili.
NAVICELLA
La navicella è il personaggio principale controllato dal giocatore. Ho disegnato la forma usando caratteri ASCII e le ho dato la possibilità di muoversi all’interno della finestra con i tasti WASD. Per evitare che lasciasse tracce sullo schermo, ho gestito la cancellazione della posizione precedente prima di ridisegnarla. Ho anche aggiunto una proprietà per la vita, così posso pensare a un sistema di danni in futuro.
PROIETTILI
I proiettili vengono creati quando premo la barra spaziatrice. Partono dalla posizione centrale della navicella e si muovono verso l’alto. Ho gestito il fatto che scompaiano quando escono dai bordi della finestra, così posso avere più proiettili contemporaneamente senza problemi grafici. Questo è il primo passo per implementare il sistema di sparo tipico dei giochi arcade.

Con questo progetto sto imparando a gestire input da tastiera, disegno in console e logica di movimento. Anche se è semplice, mi permette di capire le basi di un gioco, e mi dà la possibilità di aggiungere in futuro nemici, collisioni e punteggi, avvicinandomi sempre di più a un vero gioco tipo Space Invaders.

In sintesi, questo progetto è il mio primo approccio pratico alla creazione di videogiochi in C#, e mi sta aiutando a imparare come unire grafica testuale, logica e interazione in un piccolo gioco funzionante.
"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""IN FASE DI SVILUPPO!"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
