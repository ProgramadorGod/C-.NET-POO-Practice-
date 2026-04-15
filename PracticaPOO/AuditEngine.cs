using System;
using System.Collections.Generic;


namespace PracticaPOO
{
    public class AuditEngine
    {
        private readonly List<Tool> _tools = new List<Tool>();

        public void RunAudit(Tool tool)
        {
            
        }

        public void AddTool(Tool tool)
        {
            _tools.Add(tool);
            Console.WriteLine($"[+] Tool {tool.Name} added to the audit engine.");
        }

        public void Run()
        {
            foreach (var tool in _tools){
                Console.WriteLine($"---- Ejecutando: {tool.Name}");
                if (tool is IConnectable conn){
                    Console.WriteLine($"[+] Attempting to connect using {conn.Protocol} protocol...");
                    // Console.WriteLine($"[+] Connection result: {(conn.Connect() ? $"[+] Success! \nStarting Protocol: {conn.Protocol}" : $"[-] Failure \nAborting Protocol: {conn.Protocol]")}");
                    if (conn.Connect())
                    {
                        Console.WriteLine($"[+] Success! \nStarting Protocol: {conn.Protocol}");
                        tool.Execute();
                    }
                    else
                    {
                        Console.WriteLine($"[-] Failure \nAborting Protocol: {conn.Protocol}");
                    }

                } else {
                    tool.Execute();     
                    
            }
            }

        }
    }
}