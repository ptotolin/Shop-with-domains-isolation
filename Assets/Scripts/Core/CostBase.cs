using UnityEngine;

namespace Core
{
    public abstract class CostBase : ScriptableObject, ICost
    {
        // TODO: Not sure if this is needed here
        public abstract string Name { get; }
        public abstract int GetRequiredAmount();
        public abstract bool CanAfford(PlayerData playerData);
        public abstract void Spend(PlayerData playerData);
    }
}