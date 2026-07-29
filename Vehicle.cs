using System;

interface IVehicle
{
    void Drive();
    bool Refuel(int perem);
}

class Car : IVehicle
{
    private int gasoline;

    public Car(int startingGasoline)
    {
        gasoline = startingGasoline;
    }

    public void Drive()
    {
        if (gasoline > 0)
        {
            Console.WriteLine("Driving");
        }
    }

    public bool Refuel(int perem)
    {
        gasoline += perem;
        return true;
    }
}

