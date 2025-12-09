public class HasQuarterState : IState
{
    private GumballMachine gumballMachine;
    public HasQuarterState(GumballMachine gumballMachine)
    {
        this.gumballMachine = gumballMachine;
    }

    public void Dispense()
    {
        Console.WriteLine("No gumball dispensed");
    }

    public void EjectQuarter()
    {
        Console.WriteLine("Quarter returned");
        gumballMachine.SetState(gumballMachine.NoQuarterState);
    }

    public void InsertQuarter()
    {
        Console.WriteLine("You can't insert another quarter");
    }

    public void TurnCrank()
    {
        Console.WriteLine("You turned...");
        gumballMachine.SetState(gumballMachine.SoldState);
    }
}