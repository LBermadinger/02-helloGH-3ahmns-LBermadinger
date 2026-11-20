using UnityEngine;

public class Randomizer : MonoBehaviour
{
    // 1. Orte
    string[] locations =
    {
        "Serverstadt",
        "digitales Archiv",
        "Pixelwald",
        "Computersystem eines Raumschiffes",
        "verlassenes Spiel",
        "unterirdisches Datennetz"
    };

    // 2. Ursachen
    string[] causes =
    {
        "ein fehlerhaftes Update",
        "ein Computervirus",
        "ein abgestürztes Programm",
        "gestohlene Bytes",
        "eine beschädigte Datei",
        "eine unterbrochene Verbindung"
    };

    // 3. Wiederherstellung
    string[] restores =
    {
        "Farben",
        "Erinnerungen",
        "Daten",
        "Energie",
        "Verbindungen",
        "Spielfelder"
    };

    void Start()
    {
        // Zufällige Auswahl aus jeder Kategorie
        string location = locations[Random.Range(0, locations.Length)];
        string cause = causes[Random.Range(0, causes.Length)];
        string restore = restores[Random.Range(0, restores.Length)];

        // Ausgabe in der Unity-Konsole
        Debug.Log("Wo: " + location);
        Debug.Log("Ursache: " + cause);
        Debug.Log("Wiederherstellung: " + restore);
    }
    
}
