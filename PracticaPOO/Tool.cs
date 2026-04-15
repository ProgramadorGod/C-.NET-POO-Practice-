public abstract class Tool
{
    public String Name { get; protected set; }
    public String Target { get; protected set; }
    public String Status { get; protected set; }


    public Tool(string name, string target)
    {
        Name = name;
        Target = target;
        Status  = "Pending";
    }





    public virtual void ShowHeader()
    {
        Console.WriteLine($"\n>>> LOADING MODULE: {Name} <<<<");
        Console.WriteLine($">>> Target: {Target} <<<");
        

    }


    public abstract void Execute();



    
}