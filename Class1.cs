using System;

public class Unit
{
    // Открытое свойство для имени юнита  
    public string Name { get; }

    // Приватное поле для здоровья юнита  
    private float health;

    // Открытое свойство для здоровья юнита  
    public float Health => health;

    // Открытое свойство для урона  
    public int Damage { get; } = 5;

    // Открытое свойство для брони  
    public float Armor { get; } = 0.6f;

    // Конструктор без аргументов  
    public Unit() : this("Unknown Unit") { }

    // Конструктор с аргументом  
    public Unit(string name)
    {
        Name = name;
        health = 100f; // Задаем значение здоровья по умолчанию  
    }

    // Метод для получения фактического здоровья  
    public float GetRealHealth()
    {
        return Health * (1f + Armor);
    }

    // Метод для получения урона  
    public bool SetDamage(float value)
    {
        health -= value * Armor;
        return health <= 0f; // Возвращаем true, если юнит погиб  
    }
}
