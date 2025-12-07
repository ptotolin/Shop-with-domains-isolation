using Core;
using UnityEngine;

namespace Health
{
    public class HealthResourceInitializer : MonoBehaviour
    {
        [SerializeField] private int initialHealth = 100;
        
        private void Awake()
        {
            var playerData = PlayerData.Instance;
            var goldResource = playerData.Get<HealthResource>();
            
            if (goldResource == null)
            {
                goldResource = new HealthResource() { Value = initialHealth};
                playerData.Set(goldResource);
            }
        }
    }
}