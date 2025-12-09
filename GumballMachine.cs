public class GumballMachine
{
    public IState SoldOutState;
    public IState SoldState;
    public IState NoQuarterState;
    public IState HasQuarterState;

    IState state;
    public int Count = 0;

    public GumballMachine(int numberOfGumballs)
    {
        SoldOutState = new SoldState(this);
        SoldState = new SoldState(this);
        NoQuarterState = new NoQuarterState(this);
        HasQuarterState = new HasQuarterState(this);

        this.Count = numberOfGumballs;
        state = SoldOutState;
        if(numberOfGumballs > 0)
        {
            state = NoQuarterState;
        }
    }

    public void InsertQuarter()
    {
        state.InsertQuarter();
    }

    public void EjectQuarter()
    {
        state.EjectQuarter();
    }

    public void TurnCrank()
    {
        state.TurnCrank();
        state.Dispense();
    }

    public void SetState(IState state)
    {
        this.state = state;
    }

    public void ReleaseBall()
    {
        Console.WriteLine("a gumball comes rolling out the slot...");
        if (Count >= 1)
        {
            Count--;
        }
    }

    public override string ToString()
    {
        return $"{state.ToString()} , number of gumballs: {Count}";
    }
}