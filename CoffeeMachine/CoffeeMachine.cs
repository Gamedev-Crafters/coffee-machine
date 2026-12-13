namespace CoffeeMachine.Tests;

public class CoffeeMachine
{
    private const char NoDrink = '\0';
    
    private readonly IDrinkMaker _drinkMaker;
    private char _drink = NoDrink;

    public CoffeeMachine(IDrinkMaker drinkMaker)
    {
        _drinkMaker = drinkMaker;
    }

    public void SelectCoffee()
    {
        _drink = 'C';
    }
    
    public void SelectTea()
    {
        _drink = 'T';
    }
    
    public void SelectChocolate()
    {
        _drink = 'H';
    }

    public void MakeDrink()
    {
        if (_drink == NoDrink) return;
        _drinkMaker.Execute(_drink + "::");
    }
}