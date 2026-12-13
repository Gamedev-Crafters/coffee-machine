namespace CoffeeMachine.Tests;

public class CoffeeMachine
{
    private readonly IDrinkMaker _drinkMaker;
    private bool isCoffee;
    private bool isTea;

    public CoffeeMachine(IDrinkMaker drinkMaker)
    {
        _drinkMaker = drinkMaker;
    }

    public void SelectCoffee()
    {
        isCoffee = true;
    }
    
    public void SelectTea()
    {
        isTea = true;
    }

    public void MakeDrink()
    {
        if(isCoffee) _drinkMaker.Execute("C::");
        if(isTea) _drinkMaker.Execute("T::");
    }
}