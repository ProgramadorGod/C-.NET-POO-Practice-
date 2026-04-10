Console.WriteLine("Hello, World!");



using System;

namespace PracticaPOO
{
    public abstract class Tool
    {
        public String Name { get; set; }
        public abstract void Execute();

    }
}



public class Scanner:Tool

    public override void Execute()
    {
        Console.WriteLine($"The tool {Name}" is now scanning ...");

    }




class Program
{
    static void Main(string[] args)
    {
        Scanner scanner1 = new Scanner();
        scanner1.Name = "Nmap 7.92";
        scanner1.Execute();
    }
}