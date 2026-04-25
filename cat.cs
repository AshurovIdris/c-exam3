using System;
namespace Exam;
public class Cat : Animal
{
 public Cat(string name) : base(name){}
 public override void Greets()
    {
        Console.WriteLine("Meow");
    }
}

