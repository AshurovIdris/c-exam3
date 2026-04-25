using System;
using System.Reflection.Metadata.Ecma335;
namespace Exam;
public class Student : Person
{
    private string _programm{get;set;} = "";
    private int _year{get;set;}
    private double _fee{get;set;}

    public  Student(string name, string _address,string programm,int year, double fee) :base(_address,name)
    {
        _programm=programm;
        _year=year;
        _fee=fee;
    }
    public string GetProgramm()
    {
        return _programm;
    }
    public void SetProgramm(string programm)
    {
        _programm=programm;
    }
    public int GetYear()
    {
      return _year;  
    }
    public void SetYear(int year)
    {
        _year =year;
    }
    public double GetFee()
    {
        return _fee;
    }
    public void SetFee(double fee)
    {
        _fee=fee;
    }
    public override string ToString()
    {
        return $"{GetName()} {GetAddress()} {GetProgramm()}  {GetYear()} {GetFee}"; 
    }

}