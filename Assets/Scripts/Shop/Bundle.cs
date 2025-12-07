using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Shop
{
    [CreateAssetMenu(fileName = "Shop bundle", menuName = "Shop bundle")]
    public class Bundle : ScriptableObject
    {
        public List<CostBase> Costs = new();
        public List<RewardBase> Rewards = new();
    }
}
