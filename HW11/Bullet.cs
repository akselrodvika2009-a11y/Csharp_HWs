namespace HW11
{
    public class Bullet : IPoolable
    {
        public bool IsActive { get; private set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Damage { get; set; }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Reset()
        {
            X = 0;
            Y = 0;
            Damage = 0;
        }

        public void Setup(float x, float y, float damage)
        {
            X = x;
            Y = y;
            Damage = damage;
        }

        public override string ToString()
        {
            return $"Bullet({X}, {Y}) dmg={Damage} [active={IsActive}]";
        }
    }
}
