using System;
using Core;

namespace Health
{
    [Serializable]
    public class HealthResource : BaseResource<int>
    {
        public override string Name => "Health";

        public HealthResource(int health = 0)
        {
            Value = health;
        }

        public override void Add(int amount)
        {
            Value += amount;
        }
    }
}
