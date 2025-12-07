using Core;
using UnityEngine;

namespace VIP
{
    public class VIPResourceInitializer : MonoBehaviour
    {
        [SerializeField] private int initialVIPHours = 0;
        
        private void Awake()
        {
            var playerData = PlayerData.Instance;
            var goldResource = playerData.Get<VIPResource>();
            
            if (goldResource == null) {
                goldResource = new VIPResource()
                {
                    Value = new VIPData(initialVIPHours)
                };
                playerData.Set(goldResource);
            }
        }
    }
}