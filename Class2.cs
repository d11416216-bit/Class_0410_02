
using System;

// Derived class that hides the base virtual method using `new`
public class Student : Person
{
    public Student() : base("Student (new) 的名字")
    {
    }

    public Student(string name) : base(name)
    {
    }

    // This hides Person.Info() rather than overriding it
    public new string Info()
    {
        return "Student (使用 new 隱藏) 的 Info";
    }
}

// Derived class that overrides the base virtual method using `override`
public class StudentOverride : Person
{
    public StudentOverride() : base("Student (override) 的名字")
    {
    }

    public StudentOverride(string name) : base(name)
    {
    }

    // This overrides Person.Info()
    public override string Info()
    {
        return "Student (使用 override 覆寫) 的 Info";
    }
}

