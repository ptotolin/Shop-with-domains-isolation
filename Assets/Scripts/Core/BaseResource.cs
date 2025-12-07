using System;
using UnityEngine;

namespace Core
{
    [Serializable]
    public abstract class BaseResource<T> : IResource<T>
    {
        public event Action<IResource> EventValueChanged;

        public abstract string Name { get; }
    
        [SerializeField] private T value;
        public T Value 
        { 
            get => value;
            set 
            {
                if (!Equals(this.value, value))
                {
                    this.value = value;
                    EventValueChanged?.Invoke(this);
                }
            }
        }
        
        object IResource.Value => Value;
        
        public virtual string DisplayValue => Value?.ToString() ?? "0";
        
        public virtual bool CanAdd() => true;
        
        public virtual void Add(int amount)
        {
            
        }
    }
}