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
        Console.WriteLine("Scanning...");
    }