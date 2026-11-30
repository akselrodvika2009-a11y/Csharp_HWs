using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Задача 1
        Player player = new Player();
        player.Name = "Hero";

        AchievementSystem achievements = new AchievementSystem();
        player.StatChanged += achievements.Check;

        player.AddKill();

        for (int i = 0; i < 9; i++)
        {
            player.AddKill();
        }

        player.AddGold(150);

        Console.WriteLine("Открытые достижения:");
        foreach (string item in achievements.Unlocked)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();

        // Задача 2
        DamageProcessor processor = new DamageProcessor();
        processor.AddModifier(dmg => dmg * 2.0f);
        processor.AddModifier(dmg => dmg - 10.0f);
        processor.AddModifier(dmg => Math.Max(1.0f, dmg * 0.5f));

        float damage1 = processor.Process(30.0f);
        Console.WriteLine("Урон со всеми модификаторами: " + damage1);

        processor.RemoveLastModifier();

        float damage2 = processor.Process(30.0f);
        Console.WriteLine("Урон без защиты от огня: " + damage2);

        Console.WriteLine();

        // Задача 3
        EventBus bus = new EventBus();

        bus.Subscribe("EnemyKilled", LogSystem);
        bus.Subscribe("EnemyKilled", UISystem);
        bus.Subscribe("ItemPicked", LogSystem);
        bus.Subscribe("ItemPicked", SoundSystem);

        bus.Publish("EnemyKilled", "Гоблин повержен");
        bus.Publish("ItemPicked", "Поднят зелье здоровья");

        bus.Unsubscribe("EnemyKilled", LogSystem);

        bus.Publish("EnemyKilled", "Скелет повержен");
    }

    static void LogSystem(string msg)
    {
        Console.WriteLine($"[Лог] {msg}");
    }

    static void UISystem(string msg)
    {
        Console.WriteLine($"[Интерфейс] {msg}");
    }

    static void SoundSystem(string msg)
    {
        Console.WriteLine($"[Звук] {msg}");
    }
}

class Player
{
    public string Name = "";
    public int Kills;
    public int Gold;

    public event Action<string, int>? StatChanged;

    public void AddKill()
    {
        Kills++;
        StatChanged?.Invoke("Kills", Kills);
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        StatChanged?.Invoke("Gold", Gold);
    }
}

class AchievementSystem
{
    public List<string> Unlocked = new List<string>();

    public void Check(string stat, int value)
    {
        if (stat == "Kills" && value >= 1 && !Unlocked.Contains("Первая кровь"))
        {
            Unlocked.Add("Первая кровь");
            Console.WriteLine("Достижение разблокировано: Первая кровь");
        }

        if (stat == "Kills" && value >= 10 && !Unlocked.Contains("Охотник"))
        {
            Unlocked.Add("Охотник");
            Console.WriteLine("Достижение разблокировано: Охотник");
        }

        if (stat == "Gold" && value >= 100 && !Unlocked.Contains("Богач"))
        {
            Unlocked.Add("Богач");
            Console.WriteLine("Достижение разблокировано: Богач");
        }
    }
}

class DamageProcessor
{
    private List<Func<float, float>> modifiers = new List<Func<float, float>>();

    public void AddModifier(Func<float, float> modifier)
    {
        modifiers.Add(modifier);
    }

    public void RemoveLastModifier()
    {
        if (modifiers.Count > 0)
        {
            modifiers.RemoveAt(modifiers.Count - 1);
        }
    }

    public float Process(float baseDamage)
    {
        float result = baseDamage;
        foreach (Func<float, float> modifier in modifiers)
        {
            result = modifier(result);
        }
        return result;
    }
}

class EventBus
{
    private Dictionary<string, Action<string>?> events = new Dictionary<string, Action<string>?>();

    public void Subscribe(string eventName, Action<string> handler)
    {
        if (!events.ContainsKey(eventName))
        {
            events[eventName] = null;
        }
        events[eventName] += handler;
    }

    public void Unsubscribe(string eventName, Action<string> handler)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName] -= handler;
        }
    }

    public void Publish(string eventName, string data)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName]?.Invoke(data);
        }
    }
}