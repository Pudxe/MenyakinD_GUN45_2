using System;

struct Interval
{
    private float min;
    private float max;
    private static Random random = new Random();

    public float Min => min;
    public float Max => max;

    public Interval(int minValue, int maxValue)
    {
        if (minValue < 0 || maxValue < 0)
        {
            Console.WriteLine("Incorrect input: negative values changed to 0.");
            min = Math.Max(0, minValue);
            max = Math.Max(0, maxValue);
        }
        else
        {
            min = minValue;
            max = maxValue;
        }

        if (min > max)
        {
            Console.WriteLine("Incorrect input: minValue is greater than maxValue. Swapping values.");
            (min, max) = (max, min);
        }

        if (min == max)
        {
            Console.WriteLine("Incorrect input: values are equal. Increasing max by 10.");
            max += 10;
        }
    }

    public float Get()
    {
        return (float)(random.NextDouble() * (max - min) + min);
    }
}

class Unit
{
    public string Name { get; }
    public Interval Damage { get; }

    public Unit(string name, int minDamage, int maxDamage)
    {
        Name = name;
        Damage = new Interval(minDamage, maxDamage);
    }
}

class Weapon
{
    public string Name { get; }
    public Interval Damage { get; }

    public Weapon(string name, int minDamage, int maxDamage)
    {
        Name = name;
        Damage = new Interval(minDamage, maxDamage);
    }
}

class Room
{
    public Unit Unit { get; }
    public Weapon Weapon { get; }

    public Room(Unit unit, Weapon weapon)
    {
        Unit = unit;
        Weapon = weapon;
    }
}

class Dungeon
{
    private Room[] rooms;

    public Dungeon()
    {
        rooms = new Room[]
        {
            new Room(new Unit("Warrior", 10, 20), new Weapon("Sword", 5, 15)),
            new Room(new Unit("Mage", 8, 18), new Weapon("Staff", 4, 14)),
            new Room(new Unit("Rogue", 12, 22), new Weapon("Dagger", 6, 16))
        };
    }

    public void ShowRooms()
    {
        for (int i = 0; i < rooms.Length; i++)
        {
            var room = rooms[i];
            Console.WriteLine("Unit of room: " + room.Unit.Name);
            Console.WriteLine("Weapon of room: " + room.Weapon.Name);
            Console.WriteLine("---");
        }
    }
}

class Program
{
    static void Main()
    {
        Dungeon dungeon = new Dungeon();
        dungeon.ShowRooms();
    }
}