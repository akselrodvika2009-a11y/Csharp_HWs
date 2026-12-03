namespace HW11
{
    public class ParticleEffect : IPoolable
    {
        public bool IsActive { get; private set; }
        public string EffectName { get; set; } = "";
        public float Duration { get; set; }
        public float TimeAlive { get; set; }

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
            EffectName = "";
            Duration = 0;
            TimeAlive = 0;
        }

        public void Setup(string name, float duration)
        {
            EffectName = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Particle '{EffectName}' dur={Duration} alive={TimeAlive} [active={IsActive}]";
        }
    }
}
