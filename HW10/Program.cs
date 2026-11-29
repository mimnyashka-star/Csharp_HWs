//ЗАДАЧА1
//a) Метод должен принимать int и возвращать void

//public void OnScoreChangedHandler(int oldScore, int newScore)
//{
//    Console.WriteLine($"Счёт изменился: {oldScore} -> {newScore}");
//}

//b) Потому что ScoreChanged может быть null, и ?. защищает от NullReferenceException.

//При попытке вызвать ScoreChanged(old, score) без ?. возникнет исключение NullReferenceException, тут вызов просто пропускается

//c) Проблема в том, что внешний код может тупо перезаписать делегат и стереть подписчиков предыдущих. Еще делегат может извне вызываться, вопреки тому, что это должно внутри класса происходить. 
//  Решает проблему event: он ограничивает доступ извне, разрешены только операции += и -=. Вызывать событие и присваивать его напрямую может только сам класс. Это инкапсулирует механизм оповещения.

//ЗАДАЧА2
//Action<string> notifyPlayer; Подходит, т.к. делегат принимает строку и возвращает void.
//Func<int, float, int> calculateDamage; Подходит для CalculateDamage, т.к. он принимает int и float и возвращает int. 
//Predicate<Enemy> isEnemyAlive; Подходит для IsEnemyAlive, потому что он проверяет условие для одного объекта Enemy и возвращает bool.

//ЗАДАЧА3
//а) Лог: подобран Меч
//Звук: подобрание Меч
//b) После удаления обоих методов onItemPicked станет равна null. Когда из делегата удаляется последний метод, список вызовов становится пустым.

//c)  Можно, потому что если сохранить лямбду в переменной и использовать её при подписке и отписке. Тогда -= найдёт в списке тот же делегат и удалит его.

//ЗАДАЧА 4
//public class GameTimer
//{
//    private int seconds;
//    public event Action? TimeUp;
//    public GameTimer(int seconds)
//    {
//        this.seconds = seconds;
//    }

//    public void Tick()
//    {
//        if (seconds > 0)
//        {
//            seconds--;
//            if (seconds == 0)
//            {
//                TimeUp?.Invoke();
//            }
//        }
//    }
//}
//internal class Program
//{
//    static void Main(string[] args)
//    {
//        GameTimer timer = new GameTimer(3);
//        timer.TimeUp += () => Console.WriteLine("Время вышло!");

//        timer.Tick();
//        timer.Tick();
//        timer.Tick();
//    }
//}

//ЗАДАЧА 5
//public class Weapon
//{
//    public Func<int, int>? DamageModifier;

//    public int Attack(int baseDamage)
//    {
//        if (DamageModifier != null)
//        {
//            return DamageModifier(baseDamage);
//        }

//        return baseDamage;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Weapon weapon = new Weapon();

//        weapon.DamageModifier = dmg => dmg * 2;
//        Console.WriteLine(weapon.Attack(10));

//        weapon.DamageModifier = dmg => dmg;
//        Console.WriteLine(weapon.Attack(10));
//    }
//}

//ЗАДАЧА 6
//public class Monster
//{
//    public string Name;
//    public int HP;

//    public event Action<string>? Died;

//    public Monster(string name, int hp)
//    {
//        Name = name;
//        HP = hp;
//    }

//    public void TakeDamage(int damage)
//    {
//        if (HP > 0)
//        {
//            HP -= damage;

//            if (HP <= 0)
//            {
//                HP = 0;
//                Died?.Invoke(Name);
//            }
//        }
//    }
//}

//class Program
//{
//    static void LogDeath(string name)
//    {
//        Console.WriteLine($"[Лог] Монстр {name} убит");
//    }

//    static void GiveExperience(string name)
//    {
//        Console.WriteLine($"[Опыт] +50 за {name}");
//    }

//    static void Main()
//    {
//        Monster monster = new Monster("Гоблин", 30);

//        monster.Died += LogDeath;
//        monster.Died += GiveExperience;

//        monster.TakeDamage(15);
//        monster.TakeDamage(20);
//    }
//}