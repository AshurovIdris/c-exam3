using System;
namespace Exam;
public class Person
{
  private string Name{get;set;} =" ";
  private string _address{get;set;}
  public Person(string name, string address)
    {
        Name=name;
        _address=address;
    }
    public string GetName()
    {
        return Name;
    }
    public string GetAddress()
    {
        return _address;
    }
    public void SetAddress(string address)
    {
        _address=address;
    }
    public override string ToString()
    {
        return $"{GetName()} {GetAddress()}";
    }

}