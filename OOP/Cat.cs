namespace OOP.Cat;

using OOP.AB_Animal;
using OOP.FoodBowl;

class Cat : AB_Animal
{
    public FoodBowl foodBowl { get; set; }  // 組合：貓有一個飼料碗

    public Cat(string Name, FoodBowl foodBowl) : base(Name)
    {
        this.foodBowl = foodBowl;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Meow!");
    }
}