namespace CoffeeMachine.Tests;

public class CoffeeMachine
{
    private readonly IDrinkMaker _drinkMaker;
    private char Drink = '\0';

    public CoffeeMachine(IDrinkMaker drinkMaker)
    {
        _drinkMaker = drinkMaker;
    }

    public void SelectCoffee()
    {
        Drink = 'C';
    }
    
    public void SelectTea()
    {
        Drink = 'T';
    }

    public void MakeDrink()
    {
        if(Drink != '\0') _drinkMaker.Execute(Drink + "::");
    }
}