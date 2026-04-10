namespace Class_0410_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Demonstrate Person, Student (hiding with new), and StudentOverride (overriding)
            Console.WriteLine("== Person ==");
            Person p = new Person();
            Console.WriteLine($"p.name: {p.name}");
            Console.WriteLine($"p.Info(): {p.Info()}");

            Console.WriteLine("\n== Student (使用 new 隱藏) ==");
            Student s = new Student();
            Console.WriteLine($"s.name: {s.name}");
            Console.WriteLine($"s.Info(): {s.Info()}");
            Person ps = s;
            Console.WriteLine($"(Person)ps.Info(): {ps.Info()}  // 呼叫時會使用 Person.Info，因為 Student 使用 new 隱藏");

            Console.WriteLine("\n== StudentOverride (使用 override 覆寫) ==");
            StudentOverride so = new StudentOverride();
            Console.WriteLine($"so.name: {so.name}");
            Console.WriteLine($"so.Info(): {so.Info()}");
            Person pos = so;
            Console.WriteLine($"(Person)pos.Info(): {pos.Info()}  // 由於 override，會呼叫派生類別的方法");

            Console.WriteLine("\n說明: `new` 是方法隱藏，呼叫會依據變數的編譯時型別決定；`override` 是覆寫，會依據執行時物件的實際型別決定（多型）。");
        }
    }
}