using NSubstitute;
using NUnit.Framework;

namespace CoffeeMachine.Tests
{
    public class CoffeeMachineTest
    {
        [Test]
        public void CoffeeNoSugar()
        {
            // Arrange
            var drinkMaker = Substitute.For<IDrinkMaker>();
            var coffeeMachine = new CoffeeMachine(drinkMaker);
            coffeeMachine.SelectCoffee();
            
            // Act
            coffeeMachine.MakeDrink();
            
            // Assert
            drinkMaker.Received(1).Execute("C::");
        }
    }

    public interface IDrinkMaker
    {
        void Execute(string command);
    }

    public class CoffeeMachine
    {
        private readonly IDrinkMaker _drinkMaker;

        public CoffeeMachine(IDrinkMaker drinkMaker)
        {
            _drinkMaker = drinkMaker;
        }

        public void SelectCoffee()
        {
            
        }

        public void MakeDrink()
        {
            _drinkMaker.Execute("C::");
        }
    }
}