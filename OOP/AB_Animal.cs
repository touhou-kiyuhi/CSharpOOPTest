namespace OOP.AB_Animal;

abstract class AB_Animal
{
    public string Name { get; set; }

    public AB_Animal(string Name)
    {
        this.Name = Name;
    }

    // 抽象方法，每個子類別必須實作
    public abstract void MakeSound();
}