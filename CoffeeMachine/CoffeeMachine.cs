namespace CoffeeMachine.Tests;

public class CoffeeMachine
{
    private readonly IDrinkMaker _drinkMaker;
    private bool isCoffee;

    public CoffeeMachine(IDrinkMaker drinkMaker)
    {
        _drinkMaker = drinkMaker;
    }

    public void SelectCoffee()
    {
        isCoffee = true;
    }

    public void MakeDrink()
    {
        if(isCoffee) _drinkMaker.Execute("C::");
    }
}