using System;
class Animal
{
    public string Name;
    public int Age;

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Speak()
    {
        Console.WriteLine($"This is {Name}, and it is {Age} years old.");
    }
}

class Dog : Animal
{
    public string Breed;

    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
    }

    public override void Speak()
    {
        Console.WriteLine($"Woof! I’m {Name}, a {Breed}, and I’m {Age} years old.");
    }
}

class Cat : Animal
{
    public Cat(string name, int age) : base(name, age) { }

    public override void Speak()
    {
        Console.WriteLine($"I’m {Name}, a cat, and I’m {Age} years old.");
    }

    public void Meow()
    {
        Console.WriteLine("Meow!");
    }
}

class Program
{
    static void Main()
    {
        Dog dog = new Dog("Buddy", 3, "Golden Retriever");
        Cat cat = new Cat("Whiskers", 2);

        dog.Speak();  
        cat.Speak();  
        cat.Meow();   
    }
}
