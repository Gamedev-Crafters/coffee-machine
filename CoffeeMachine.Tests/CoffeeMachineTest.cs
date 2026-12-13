using NSubstitute;
using NUnit.Framework;

namespace CoffeeMachine.Tests
{
    public class CoffeeMachineTest
    {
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
        public void TeaNoSugar()
        {
            // Arrange
            var drinkMaker = Substitute.For<IDrinkMaker>();
            var coffeeMachine = new CoffeeMachine(drinkMaker);
            coffeeMachine.SelectTea();
            
            // Act
            coffeeMachine.MakeDrink();
            
            // Assert
            drinkMaker.Received(1).Execute("T::");
        }
        
        [Test]
        public void ChocolateNoSugar()
        {
            // Arrange
            var drinkMaker = Substitute.For<IDrinkMaker>();
            var coffeeMachine = new CoffeeMachine(drinkMaker);
            coffeeMachine.SelectChocolate();
            
            // Act
            coffeeMachine.MakeDrink();
            
            // Assert
            drinkMaker.Received(1).Execute("H::");
        }
        
        [Test]
        public void TeaForCoffeeNoSugar()
        {
            // Arrange
            var drinkMaker = Substitute.For<IDrinkMaker>();
            var coffeeMachine = new CoffeeMachine(drinkMaker);
            coffeeMachine.SelectTea();
            coffeeMachine.SelectCoffee();
            
            // Act
            coffeeMachine.MakeDrink();
            
            // Assert
            drinkMaker.DidNotReceive().Execute("T::");
            drinkMaker.Received(1).Execute("C::");
        }
    }
}