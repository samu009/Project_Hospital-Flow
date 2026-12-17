using System;
using HospitalFlow.Domain;

    var hospitalflow = new HospitalFlow();
    bool termina = false;

    while (!termina)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("=== HOSPITAL FLOW ===");
        Console.WriteLine("1. Avvia simulazione");
        Console.WriteLine("0. Esci");
        Console.Write("Scelta: ");

        switch (Console.ReadLine())
        {
            case "1":
                hospitalflow.Run();
                break;

            case "0":
                termina = true;
                break;

            default:
                Console.WriteLine("Scelta non valida.");
                break;
        }
    }

    Console.WriteLine(" terminato.");
