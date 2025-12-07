using System;
using UnityEngine;

namespace Core
{
    [Serializable]
    public abstract class RewardBase : ScriptableObject, IReward
    {
        public abstract string Name { get; }

        public virtual bool CanApply(PlayerData playerData)
        {
            return true;
        }
        public abstract void Apply(PlayerData playerData);
    }
}