using Raylib_cs;
using System;

class Program
{
    static void Main()
    {
        // INIZIALIZZAZIONE FINESTRA DI GIOCO********************************
        const int larghezzaSchermo = 800;
        const int altezzaSchermo = 480;
        Raylib.InitWindow(larghezzaSchermo, altezzaSchermo, "Audi R8 - Telemetria S-Tronic");
        Raylib.SetTargetFPS(60);

        //INIZIALIZZAZIONE SISTEMA AUDIO*************************************
        Raylib.InitAudioDevice();
        Sound romboMotore = Raylib.LoadSound("motore.wav");
        Raylib.PlaySound(romboMotore);

        //PARAMETRI DINAMICI REALI AUDI PERFORMANCE**************************
        float giriMotore = 800f;       // Regime minimo al minimo
        float limitatore = 7000f;      // Taglio iniezione Audi V10
        float velocita = 0f;
        int marcia = 1;                // 0 = Retro (R), 1-7 = Marce avanti

        // RAPPORTI REALI S-TRONIC 7 MARCE
        float[] rapportiCambio = { 0f, 0.0114f, 0.0171f, 0.0236f, 0.0307f, 0.0378f, 0.0443f, 0.0473f }; //1ª Marcia (Max ~80 km/h): rapcambio= 80/7000 [lim_max_marcia/giri_limitat_max] = 0.0114float

        // VARIABILI CENTRALINA ED ELETTRONICA*******************************
        bool taglioIniezione = false; 
        //Indica se il motore è entrato in modalità limitatore.
        //Di base è false (il motore accelera normalmente). Non appena i giri toccano i 7000 RPM, la centralina lo sposta su true e toglie istantaneamente benzina,
        //bloccando l'accelerazione per non spaccare il motore.
        float timerTaglio = 0f;
        //Quando scatta il limitatore, questo timer inizia a contare il tempo che passa.
        //Serve alla centralina per capire per quanti millisecondi deve tenere spento il motore prima di ridarti il controllo del gas.
        float durataTaglio = 0.07f;
        //Dice al timer: "Tieni l'iniezione tagliata per soli 0.07 secondi, poi riaccendila"
        bool volanteConnesso = false;
        float intensitaPedale = 0.0f; 

        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();
            volanteConnesso = Raylib.IsGamepadAvailable(0);

            // --- 1. ACQUISIZIONE INPUT (Variabili riassegnate senza ridefinirle) ---
            float valorePedale = 0f;
            bool staAccelerando = false;

            if (volanteConnesso)
            {
                float asseQuattro = Raylib.GetGamepadAxisMovement(0, (GamepadAxis)4);
                valorePedale = (asseQuattro + 1.0f) / 2.0f;
                if (valorePedale > 0.1f) staAccelerando = true;
                else valorePedale = 0f;
            }

            if (Raylib.IsKeyDown(KeyboardKey.Up))
            {
                staAccelerando = true;
                if (valorePedale == 0f) valorePedale = 1.0f; // Gas al 100% da tastiera
            }

            // --- 2. GESTIONE AUDIO DINAMICA (Ora legge correttamente 'staAccelerando') ---
            if (!Raylib.IsSoundPlaying(romboMotore))
            {
                Raylib.PlaySound(romboMotore);
            }

            // Il pitch cambia in base ai giri: più sale, più urla
            float pitchDinamico = 0.6f + (giriMotore / limitatore) * 2.0f;
            Raylib.SetSoundPitch(romboMotore, pitchDinamico);

            // Controllo del volume sul rilascio del gas
            if (staAccelerando)
            {
                Raylib.SetSoundVolume(romboMotore, 1.0f);
            }
            else
            {
                Raylib.SetSoundVolume(romboMotore, 0.15f);
            }

            // --- 3. LOGICA CENTRALINA MOTORE ED INIEZIONE ---
            if (taglioIniezione)
            {
                giriMotore -= 2200f * dt; // Crollo dei giri dovuto al taglio totale di carburante
                timerTaglio += dt;
                if (timerTaglio >= durataTaglio)
                {
                    taglioIniezione = false;
                    timerTaglio = 0f;
                }
                intensitaPedale = 0.0f;
            }
            else if (staAccelerando)
            {
                intensitaPedale = valorePedale;
                giriMotore += (2900f * intensitaPedale) * dt;

                if (giriMotore >= limitatore)
                {
                    giriMotore = limitatore;
                    taglioIniezione = true; // Attivazione Hard Cut Limiter
                }
            }
            else
            {
                giriMotore -= 1400f * dt; // Effetto freno motore
                if (giriMotore < 800f) giriMotore = 800f;
                intensitaPedale = 0.0f;
            }

            // --- 4. CALCOLO VELOCITÀ REALE (CON RETROMARCIA) ---
            if (marcia == 0)
            {
                velocita = giriMotore * -0.0110f; // Rapporto per la retro (velocità negativa)
            }
            else
            {
                velocita = giriMotore * rapportiCambio[marcia];
            }

            // --- 5. CAMBIO SEQUENZIALE S-TRONIC (CON GESTIONE RETROMARCIA) ---
            bool premeMarciaSu = Raylib.IsKeyPressed(KeyboardKey.A)
                                 || (volanteConnesso && Raylib.IsGamepadButtonPressed(0, (GamepadButton)1))
                                 || (volanteConnesso && Raylib.IsGamepadButtonPressed(0, (GamepadButton)5));

            bool premeMarciaGiu = Raylib.IsKeyPressed(KeyboardKey.Z)
                                  || (volanteConnesso && Raylib.IsGamepadButtonPressed(0, (GamepadButton)0))
                                  || (volanteConnesso && Raylib.IsGamepadButtonPressed(0, (GamepadButton)4));

            if (premeMarciaSu && marcia < 7)
            {
                float rapportoVecchio = marcia == 0 ? -0.0110f : rapportiCambio[marcia];
                marcia++;
                float rapportoNuovo = rapportiCambio[marcia];

                if (marcia == 1 && rapportoVecchio < 0) giriMotore = 800f;
                else giriMotore = (giriMotore * rapportoVecchio) / rapportoNuovo;

                if (giriMotore < 800f) giriMotore = 800f;
                taglioIniezione = false;
            }

            if (premeMarciaGiu && marcia > 0)
            {
                float rapportoVecchio = rapportiCambio[marcia];
                marcia--;

                if (marcia == 0)
                {
                    giriMotore = 800f; // Reset per inserimento retro ferma
                }
                else
                {
                    float rapportoNuovo = rapportiCambio[marcia];
                    giriMotore = (giriMotore * rapportoVecchio) / rapportoNuovo;
                }

                if (giriMotore > limitatore) giriMotore = limitatore;
            }

            // --- 6. INTERFACCIA GRAFICA TELEMETRIA ORA BLUE ---
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);


            // Scrittura Titolo
            Raylib.DrawText("AUDI R8", 400 - 110, 20, 38, Color.Blue);
            Raylib.DrawText("PERFORMANCE V10 S-TRONIC", 400 - 110, 62, 14, Color.Green);

            // Indicatori di Marcia (Mostra R se siamo in retro)
            Raylib.DrawText("MARCIA", 70, 110, 14, Color.Gray);
            if (marcia == 0)
            {
                Raylib.DrawText("R", 70, 130, 64, Color.Red);
            }
            else
            {
                Raylib.DrawText(marcia.ToString(), 70, 130, 64, Color.White);
            }

            // Chilometri orari
            Raylib.DrawText("VELOCITÀ", 260, 110, 14, Color.Gray);
            Raylib.DrawText((int)velocita + " km/h", 260, 135, 54, marcia == 0 ? Color.Orange : Color.Green);

            // Giri al Minuto (RPM)
            Raylib.DrawText("RPM: " + (int)giriMotore, 70, 230, 20, Color.LightGray);

            // Barra Grafica del Contagiri (Modificata in Blu)
            int larghezzaBarraGiri = (int)((giriMotore / limitatore) * 660);
            Color coloreContagiri = giriMotore > 6000f ? Color.Red : Color.Blue;

            Raylib.DrawRectangle(70, 265, larghezzaBarraGiri, 35, coloreContagiri);
            Raylib.DrawRectangleLines(70, 265, 660, 35, Color.White);

            // Separatore Estetico Orizzontale
            Raylib.DrawLine(70, 340, 730, 340, Color.DarkGray);

            // Monitor Diagnostica di Controllo Hardware
            Raylib.DrawText("SISTEMA HARDWARE DI INPUT:", 70, 365, 15, Color.Gray);
            if (volanteConnesso)
            {
                Raylib.DrawText("THRUSTMASTER T80 CALIBRATO", 320, 365, 15, Color.SkyBlue);
                Raylib.DrawText("Pressione Pedale Gas: " + (intensitaPedale * 100).ToString("F0") + "%", 70, 395, 15, Color.LightGray);
            }
            else
            {
                Raylib.DrawText("TASTIERA PC ATTIVA (Freccia Su = Gas / A-Z = MARCIA)", 310, 365, 15, Color.Blue);
                Raylib.DrawText("Pressione Pedale Gas (Virtuale): " + (intensitaPedale * 100).ToString("F0") + "%", 70, 395, 15, Color.LightGray);
            }

            Raylib.EndDrawing();
        }

        //chiusura risorse
        Raylib.UnloadSound(romboMotore);
        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();
    }
}