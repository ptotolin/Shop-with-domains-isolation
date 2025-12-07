using System;

namespace Core
{
    public interface IResource
    {
        public event Action<IResource> EventValueChanged;
        
        string Name { get; }
        
        object Value { get; }
        
        string DisplayValue { get; }

        bool CanAdd();

        void Add(int amount);
    }

    public interface IResource<T> : IResource
    {
        new T Value { get; set; }
    }
}