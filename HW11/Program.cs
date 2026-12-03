using System;

namespace HW11
{
    class Program
    {
        static void PrintList<T>(MyList<T> list)
        {
            Console.Write("[");
            for (int i = 0; i < list.Size; i++)
            {
                Console.Write(list[i]);
                if (i < list.Size - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine($"], Size={list.Size}, Capacity={list.Capacity}");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Task 1: MyList<T> ===");

            MyList<int> health = new MyList<int>(5, 100);
            PrintList(health);

            health[2] = 75;
            PrintList(health);

            health.Add(50);
            PrintList(health);

            health.Insert(0, 200);
            PrintList(health);

            health.Erase(3);
            PrintList(health);

            Console.WriteLine(health.Contains(100));
            Console.WriteLine(health.IndexOf(50));
            Console.WriteLine(health.IndexOf(999));

            MyList<int> wounded = health.Filter(hp => hp < 100);
            PrintList(wounded);

            health.Reverse();
            PrintList(health);

            health.Clear();
            PrintList(health);

            Console.WriteLine();
            Console.WriteLine("=== Task 2: ObjectPool<T> ===");

            ObjectPool<Bullet> bulletPool = new ObjectPool<Bullet>(3);
            Console.WriteLine(bulletPool.AvailableCount);
            Console.WriteLine(bulletPool.ActiveCount);

            Bullet? b1 = bulletPool.Get();
            b1?.Setup(10, 20, 25);
            Console.WriteLine(b1);
            Console.WriteLine(bulletPool.AvailableCount);

            Bullet? b2 = bulletPool.Get();
            b2?.Setup(30, 40, 15);
            Bullet? b3 = bulletPool.Get();
            b3?.Setup(50, 60, 30);
            Console.WriteLine(bulletPool.AvailableCount);

            Bullet? b4 = bulletPool.Get();
            Console.WriteLine(b4 == null);

            bulletPool.Return(b1!);
            Console.WriteLine(bulletPool.AvailableCount);
            Console.WriteLine(b1!.IsActive);

            Bullet? reused = bulletPool.Get();
            Console.WriteLine(reused?.Damage);
            reused?.Setup(70, 80, 50);
            Console.WriteLine(reused);

            bulletPool.ReturnAll();
            Console.WriteLine(bulletPool.AvailableCount);

            ObjectPool<ParticleEffect> particles = new ObjectPool<ParticleEffect>(5);
            ParticleEffect? p = particles.Get();
            p?.Setup("Explosion", 2.5f);
            Console.WriteLine(p);
        }
    }
}
