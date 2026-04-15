using System;



namespace PracticaPOO
{


    public interface IConnectable
    { 
        string Protocol { get; }
        bool Connect();
    }

    public class Scanner : Tool , IConnectable
        {

            private bool _isConnected = false; // Estado interno privado

            public Scanner(string n, string t) : base(n, t)
            {
                
            }
            public string Protocol => "TCP";

            public bool Connect()
            {
                // Console.WriteLine($"[+] Conectando a {Target}...");
                Console.WriteLine($"[+] Trying handshake with {Target}...");

                if (Target.StartsWith("192.168"))
                {
                    Console.WriteLine($"[!] Warning: {Target} is a private IP address.");
                    return false;
                }

                _isConnected = true;
                Console.WriteLine($"[+] Connection established with {Target}");
                return _isConnected;

            }

            public override void Execute()
            {
                // Console.WriteLine($"The tool {Name} is now scanning ...");
                if (!_isConnected)
                {
                    Console.WriteLine($"[!] Error: Not connected to {Target}. Please connect first.");
                    return;
                }
                // Console.WriteLine("The tool is now scanning ...");   
                Console.WriteLine($"[+] Iniciando {Name}");
                Console.WriteLine($"[+] Objetivo: {Target}");
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("Escaneando puertos abiertos...");
            }
        }


    public class Exploit : Tool
    {
        public Exploit(string n, string t) : base(n, t)
        {}

        
        public override void Execute()
        {
            Console.WriteLine($"[+] Iniciando {Name}");
            Console.WriteLine($"[+] Objetivo: {Target}");
            Console.WriteLine("-----------------------------------");
        
            Console.WriteLine("Ejecutando exploit...");
            
        }   
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("\n================================================================");
            Console.WriteLine("\n       Welcome to the Penetration Testing Framework!");
            Console.WriteLine("\n================================================================\n");


            AuditEngine sentinel = new AuditEngine();

            Scanner nmap = new Scanner("Nmap", "192.168.1.100");

            Exploit eternalblue = new Exploit("EternalBlue", "51.89.246.150");


            sentinel.AddTool(nmap);
            sentinel.AddTool(eternalblue);

            sentinel.Run();

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();

            
            



        }
    }



}
