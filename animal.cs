using System;
namespace Exam;
public abstract class Animal
{
    protected string name;
    public Animal(string name)
    {
        this.name = name;
    }
    public abstract void Greets();
}