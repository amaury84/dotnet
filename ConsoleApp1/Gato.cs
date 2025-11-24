using System;


public class Gato : Felino
{
    public override void Comer()
    {
        Console.WriteLine("El gato está comiendo.");
    }

    public override void Dormir()
    {
        Console.WriteLine("El gato está durmiendo.");
    }

    public void HacerSonido()
    {
        Console.WriteLine("El gato está maullando.");
    }
    
}