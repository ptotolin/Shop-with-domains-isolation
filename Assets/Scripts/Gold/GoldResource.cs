using System;
using Core;

namespace Gold
{
    [Serializable]
    public class GoldResource : BaseResource<int>
    {
        public override string Name => "Gold";
        
        public GoldResource(int value)
        {
            Value = value;
        }

        public override void Add(int amount)
        {
            Value += amount;
        }
    }
}
