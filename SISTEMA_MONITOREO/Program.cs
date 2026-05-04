using System;

class Programa
{
    static int LIMITE_TEMPERATURA = 50;

    static double IngresarTemperatura()
    {
        Console.Write("Ingrese temperatura: ");
        return double.Parse(Console.ReadLine());
    }

    static bool ValidarTemperatura(double temp)
    {
        if (temp < 0)
        {
            Console.WriteLine("Error");
            return false;
        }
        return true;
    }

    // 🔴 Método refactorizado
    static string EvaluarTemperatura(double temp, int limite)
    {
        if (temp > limite)
            return "ALERTA";

        return "NORMAL";
    }

    static void MostrarResultado(string estado)
    {
        Console.WriteLine("Estado: " + estado);
    }

    static void Main()
    {
        double temperatura;
        string estado;

        temperatura = IngresarTemperatura();

        if (ValidarTemperatura(temperatura))
        {
            // 🔴 Ahora pasamos el límite como argumento
            estado = EvaluarTemperatura(temperatura, LIMITE_TEMPERATURA);

            MostrarResultado(estado);
        }
    }
}