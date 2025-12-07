using Core;
using UnityEngine;

namespace Location
{
    public class LocationResourceInitializer : MonoBehaviour
    {
        [SerializeField] private LocationData initialLocationData;
        
        private void Awake()
        {
            var playerData = PlayerData.Instance;
            var locationResource = playerData.Get<LocationResource>();
            
            if (locationResource == null) {
                locationResource = new LocationResource(initialLocationData);
                playerData.Set(locationResource);
            }
        }
    }
}