namespace OOPTest;

using OOP.FoodBowl;
using OOP.AB_Animal;
using OOP.Dog;
using OOP.Cat;
using OOP.Bird;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        FoodBowl dogBowl = new FoodBowl("Dog Food");
        FoodBowl catBowl = new FoodBowl("Cat Food");
        FoodBowl birdBowl = new FoodBowl("Seeds");

        AB_Animal myDog = new Dog("Buddy", dogBowl);
        AB_Animal myCat = new Cat("Kitty", catBowl);
        AB_Animal myBird = new Bird("Tweety", birdBowl);

        // 多型
        AB_Animal[] zoo = { myDog, myCat, myBird };
        foreach (AB_Animal animal in zoo)
        {
            animal.MakeSound();
            if (animal is Dog dog) dog.foodBowl.ShowFood();
            if (animal is Cat cat) cat.foodBowl.ShowFood();
            if (animal is Bird bird)
            {
                bird.foodBowl.ShowFood();
                bird.Fly(); // Bird 特有功能
            }
            Console.WriteLine();
        }
    }
}
