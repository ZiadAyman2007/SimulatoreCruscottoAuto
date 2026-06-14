# 🏎️ Supercar Telemetry & Dashboard Simulator

Un simulatore di telemetria avanzato e cruscotto digitale per supercar sviluppato in **C#**. Il sistema elabora e renderizza in tempo reale i flussi di dati dinamici provenienti dai sensori di bordo del veicolo, simulando il comportamento di una vettura da pista ad alte prestazioni.

## 🛠️ Caratteristiche Principali
- **Elaborazione Dati Dinamica:** Gestione dei flussi di telemetria in tempo reale (Giri motore RPM, Velocità, Marcia inserita).
- **Interfaccia Grafica ad Alto Aggiornamento:** Rendering della dashboard digitale ottimizzato a 60 FPS, con indicatori visivi per il limitatore di giri (Redline) e tempi sul giro.
- **Logica di Simulazione Fisica:** Calcolo vettoriale e scalare per simulare l'accelerazione, la decelerazione e il comportamento del motore in base agli input dell'utente.
- **Audio Design Immersivo:** Integrazione del sistema audio di Raylib per riprodurre fedelmente il sound dinamico di un motore V10 in base all'erogazione dei giri.
- **Interattività Completa:** Input via tastiera mappati per simulare i comandi fisici dell'abitacolo (acceleratore, freno, cambio marcia sequenziale).

## 📊 Parametri Monitorati
- **Giri Motore (RPM):** Con indicatore visivo di cambiata ottimale (Shift Light).
- **Tachimetro:** Calcolo della velocità in Km/h proporzionale al rapporto di trasmissione.
- **Cambio Sequenziale:** Gestione della frizione e dei rapporti di marcia.

## 🚧 Funzionalità Sperimentali & Sviluppi Futuri (WIP)
- **Integrazione Hardware (Thrustmaster T80 Ferrari Edition):** È stato avviato lo sviluppo di un modulo per interfacciare il simulatore direttamente con un volante fisico. Al momento, l'unione dei segmenti di codice per il mapping degli assi e delle librerie di input dedicate è catalogata come *Work in Progress*, rappresentando la prossima milestone di ricerca e debugging del progetto.

## 🚀 Tecnologie Utilizzate
- **Linguaggio:** C# (.NET 8.0)
- **Libreria Grafica & Audio:** Raylib-cs
- **Architettura:** Game Loop Pattern con calcolo del tempo cinematico (Delta Time).
