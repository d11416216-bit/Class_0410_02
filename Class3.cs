
using System;

public class Person
{
    public string name;

    public Person()
    {
        name = "person的名字";
    }

    public Person(string name)
    {
        this.name = name;
    }

    // Make Info virtual so derived classes can override it
    public virtual string Info()
    {
        return "Person 的 Info";
    }
}

