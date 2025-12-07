using System;
using Core;

namespace VIP
{
    [Serializable]
    public class VIPResource : BaseResource<VIPData>
    {
        public override string Name => "VIP";

        public override string DisplayValue => Value.VIPHours.ToString();

        public override void Add(int amount)
        {
            // To trigger event
            Value = new VIPData(Value.VIPHours + amount);
        }
    }
}
