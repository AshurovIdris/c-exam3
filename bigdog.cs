using System;
namespace Exam;
public class BigDog : Dog
{
    public BigDog(string name) : base(name)
    {
    }

    public override void Greets()
    {
        Console.WriteLine("Wooow");
    }

    public override void Greets(Dog dog)
    {
        Console.WriteLine("Wooooow");
    }

    public void Greets(BigDog dog1)
    {
        Console.WriteLine("Wooooooooow");
    }
}