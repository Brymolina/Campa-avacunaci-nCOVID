using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Creando conjunto total de 500 ciudadanos
        HashSet<string> ciudadanos = new HashSet<string>();

        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add("Ciudadano " + i);
        }

        // Creando conjunto de vacunados con Pfizer (75)
        HashSet<string> pfizer = new HashSet<string>();
        for (int i = 1; i <= 75; i++)
        {
            pfizer.Add("Ciudadano " + i);
        }

        // Creando conjunto de vacunados con AstraZeneca (75)
        HashSet<string> astraZeneca = new HashSet<string>();
        for (int i = 51; i <= 125; i++)
        {
            astraZeneca.Add("Ciudadano " + i);
        }

        // Ciudadanos con ambas dosis (intersección)
        var ambasDosis = pfizer.Intersect(astraZeneca);

        // Ciudadanos solo Pfizer
        var soloPfizer = pfizer.Except(astraZeneca);

        // Ciudadanos solo AstraZeneca
        var soloAstra = astraZeneca.Except(pfizer);

        // Ciudadanos vacunados (unión)
        var vacunados = pfizer.Union(astraZeneca);

        // Ciudadanos no vacunados
        var noVacunados = ciudadanos.Except(vacunados);

        // Mostrando los resultados
        Console.WriteLine("Total ciudadanos: " + ciudadanos.Count);
        Console.WriteLine("Vacunados con Pfizer: " + pfizer.Count);
        Console.WriteLine("Vacunados con AstraZeneca: " + astraZeneca.Count);
        Console.WriteLine("Con ambas dosis: " + ambasDosis.Count());
        Console.WriteLine("Solo Pfizer: " + soloPfizer.Count());
        Console.WriteLine("Solo AstraZeneca: " + soloAstra.Count());
        Console.WriteLine("No vacunados: " + noVacunados.Count());

        Console.ReadKey();
    }
}

