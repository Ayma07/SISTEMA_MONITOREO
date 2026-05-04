using System;

class Programa
{
    static int LIMITE_TEMPERATURA = 50;

    static bool ValidarTemperatura(double temp)
{
    if (temp < 0)
    {
        Console.WriteLine("Error: temperatura inválida");
        return false;
    }
    return true;
}
    static void MostrarEstado(double temp)
    {
        if (temp > LIMITE_TEMPERATURA)
            Console.WriteLine("ALERTA: Temperatura alta");
        else
            Console.WriteLine("Estado normal");
    }

    static void Main()
    {
        Console.Write("Ingrese temperatura: ");
        double temperatura = double.Parse(Console.ReadLine());

        MostrarEstado(temperatura);
    }
}
