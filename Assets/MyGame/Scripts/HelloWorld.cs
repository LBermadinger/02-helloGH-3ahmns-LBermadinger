using UnityEngine;

public class HelloWorld : MonoBehaviour
{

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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hello World");
        Debug.Log("Hallo Zufall, gib mir eine Zahl zwischen 1 und 2 aus");
        Debug.Log(Random.Range(1,3));


        string location = locations[Random.Range(0, locations.Length)];
        string cause = causes[Random.Range(0, causes.Length)];
        string restore = restores[Random.Range(0, restores.Length)];

        Debug.Log("Wo: " + location);
        Debug.Log("Ursache: " + cause);
        Debug.Log("Wiederherstellung: " + restore);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
