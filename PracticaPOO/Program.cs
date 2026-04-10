using System;



namespace PracticaPOO
{
    public abstract class Tool
    {
        public String Name { get; set; }
        public String Target { get; set; }


        public Tool(string name, string target)
        {
            Name = name;
            Target = target;
        }

        public abstract void Execute();

      
    }


    public class Scanner : Tool , IConnectable
        {


            public Scanner(string n, string t) : base(n, t)
            {
                
            }


            public void Connect()
            {
                Console.WriteLine($"[+] Conectando a {Target}...");
                Console.WriteLine($"[+] Conexión establecida con {Target}");
            }

            public override void Execute()
            {
                // Console.WriteLine($"The tool {Name} is now scanning ...");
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
            Scanner scanner = new Scanner("Nmap 7.92", "51.89.246.150");
            scanner.Connect();
            scanner.Execute();


            Console.WriteLine("\n");
            Exploit exploit = new Exploit("Rootkit", "192.168.1.100");
            exploit.Execute();



        }
    }



}
