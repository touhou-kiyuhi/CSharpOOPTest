namespace OOP.Bird;

using OOP.AB_Animal;
using OOP.IF_Flyable;
using OOP.FoodBowl;

class Bird : AB_Animal, IF_Flyable
{
    public FoodBowl foodBowl { get; set; }  // 組合：鳥有一個飼料碗

    public Bird(string Name, FoodBowl foodBowl) : base(Name)
    {
        this.foodBowl = foodBowl;
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Tweet!");
    }

    public void Fly()
    {
        Console.WriteLine($"{Name} is flying high in the sky!");
    }
}