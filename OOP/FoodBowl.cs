namespace OOP.FoodBowl;

class FoodBowl
{
    public string FoodType { get; set; }

    public FoodBowl(string foodType)
    {
        FoodType = foodType;
    }

    public void ShowFood()
    {
        Console.WriteLine($"This bowl contains {FoodType}.");
    }
}