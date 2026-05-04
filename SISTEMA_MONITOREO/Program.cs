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

    static string EvaluarTemperatura(double temp)
    {
        if (temp > LIMITE_TEMPERATURA)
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

        // 1. Ingresar
        temperatura = IngresarTemperatura();

        // 2. Validar
        if (ValidarTemperatura(temperatura))
        {
            // 3. Evaluar
            estado = EvaluarTemperatura(temperatura);

            // 4. Mostrar
            MostrarResultado(estado);
        }
    }
}