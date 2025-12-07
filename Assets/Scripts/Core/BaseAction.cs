using UnityEngine;

namespace Core
{
    public abstract class BaseAction : ScriptableObject
    {
        public abstract bool CanExecute(PlayerData playerData);
        public abstract void Execute(PlayerData playerData);
    }
}