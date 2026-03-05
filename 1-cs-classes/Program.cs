// Toki & Paul

class Human
{
    protected int age = 30;
    
    public int GetAge()
    {
        return age;
    }

    public void SetAge(int newAge)
    {
        if (newAge < 0)
        {
            Console.WriteLine("Age cannot be negative. Age remains unchanged.");
            throw new ArgumentException("Age cannot be negative.");
        }
        Console.WriteLine("Setting age to: " + newAge);
        age = newAge;
    }

    public void birthday()
    {
        age++;
        Console.WriteLine("Happy birthday! Age is now: " + age);
    }
}

class Adult : Human {}
class Student : Human // Inherits from Human
{
    private int urlaubTage = 25;

    public int JahreBis18()
    {
        return 18 - age;
    }
    public void gehtInsUrlaub(int tage)
    {
        if (tage <= urlaubTage)
        {
            urlaubTage -= tage;
            Console.WriteLine("Going on vacation! Remaining vacation days: " + urlaubTage);
        }
        else
        {
            Console.WriteLine("No more vacation days left!");
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {   
        Console.WriteLine("Args: " + string.Join(", ", args));

        Student toki = new Student();
        toki.SetAge(18);

        Student paul = new Student();
        paul.SetAge(17);

        Human zoltan = new Human();
        zoltan.SetAge(45);


        Console.WriteLine("Toki's age:" + toki.GetAge());
        Console.WriteLine("Paul's age:" + paul.GetAge());
        Console.WriteLine("Zoltan's age:" + zoltan.GetAge());

        paul.birthday();

        Console.WriteLine("Paul's age after birthday:" + paul.GetAge());

        paul.gehtInsUrlaub(5);
        toki.gehtInsUrlaub(30);
        // zoltan.gehtInsUrlaub(10);

        Console.WriteLine("Toki's years until 18: " + toki.JahreBis18());
    }
}
