using Core;
using UnityEngine;

namespace Gold
{
    public class GoldResourceInitializer : MonoBehaviour
    {
        [SerializeField] private int initialGold = 100;
        
        private void Awake()
        {
            var playerData = PlayerData.Instance;
            var goldResource = playerData.Get<GoldResource>();
            
            if (goldResource == null)
            {
                goldResource = new GoldResource(initialGold);
                playerData.Set(goldResource);
            }
        }
    }
}