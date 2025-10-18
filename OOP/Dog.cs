namespace OOP.Dog;

using OOP.AB_Animal;
using OOP.FoodBowl;

class Dog : AB_Animal
{
    public FoodBowl foodBowl { get; set; }  // 組合：狗有一個飼料碗

    public Dog(string Name, FoodBowl foodBowl) : base(Name)
    {
        this.foodBowl = foodBowl;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Woof!");
    }
}