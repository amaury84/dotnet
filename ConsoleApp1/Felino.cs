using System;

public abstract class Felino : IAnimal
{
    public virtual void Comer()
    {
        Console.WriteLine("El felino está comiendo");
    }

    public virtual void Dormir()
    {
        Console.WriteLine("El felino está durmiendo");
    }

    public virtual void Ronronear()
    {
        Console.WriteLine("El felino está ronroneando");
    }
}
