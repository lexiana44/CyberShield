using System;
using System.Collections.Generic;

namespace CyberShield
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Alerta> alertas = new List<Alerta>();

            alertas.Add(new IntrusionRed(
                "NET-001",
                "192.168.1.15"));

            alertas.Add(new MalwareDetectado(
                "MAL-007",
                @"C:\Descargas\archivo_sospechoso.exe"));

            Console.WriteLine("Centro de Alertas CyberShield");

            foreach (Alerta alerta in alertas)
            {
                Console.WriteLine(alerta.DispararProtocolo());
            }

            Console.WriteLine("Fin del monitoreo");

            Console.ReadKey();
        }
    }
}