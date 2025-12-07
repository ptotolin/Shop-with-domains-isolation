using System;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class PlayerData : Singleton<PlayerData>
    {
        public event Action EventNewResourceRegistered;
        
        private Dictionary<Type, IResource> data = new();

        public T Get<T>() where T : IResource
        {
            if (data.TryGetValue(typeof(T), out var result)) {
                return (T)result;
            }

            return default(T);
        }

        public void Set<T>(T value) where T : IResource
        {
            bool fireEvent = !data.ContainsKey(typeof(T));
            
            data[typeof(T)] = value;

            if (fireEvent) {
                EventNewResourceRegistered?.Invoke();
            }
        }

        public List<IResource> GetAllResources()
        {
            return data.Select(t => t.Value).ToList();
        }
    }
}