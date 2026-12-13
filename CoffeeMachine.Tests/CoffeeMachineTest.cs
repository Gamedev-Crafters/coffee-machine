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
        
        [Test]
        public void NoDrink()
        {
            // Arrange
            var drinkMaker = Substitute.For<IDrinkMaker>();
            var coffeeMachine = new CoffeeMachine(drinkMaker);
            
            // Act
            coffeeMachine.MakeDrink();
            
            // Assert
            drinkMaker.DidNotReceiveWithAnyArgs().Execute(Arg.Any<string>());
        }
    }

    public interface IDrinkMaker
    {
        void Execute(string command);
    }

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
}