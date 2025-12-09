    public class Program
    {
        static void Main(string[] args)
        {
        GumballMachine gumballMachine = new GumballMachine(20);
        Console.WriteLine(gumballMachine);

        gumballMachine.InsertQuarter();
        gumballMachine.TurnCrank();

        Console.WriteLine(gumballMachine);

        gumballMachine.InsertQuarter();
        gumballMachine.TurnCrank();
        gumballMachine.InsertQuarter();
        Console.WriteLine(gumballMachine);
        gumballMachine.TurnCrank();


        Console.WriteLine(gumballMachine);
        }
    }