using Core;
using UnityEngine;

namespace Location
{
    [CreateAssetMenu(fileName = "LocationReward", menuName = "Location/Rewards/Location reward")]
    public class LocationReward : RewardBase
    {
        [SerializeField] private LocationResource resource;

        public override string Name => "Location";

        public override bool CanApply(PlayerData playerData)
        {
            var playerDataResource = playerData.Get<LocationResource>();
            return playerDataResource.Value.Location != resource.Value.Location;
        }

        public override void Apply(PlayerData playerData)
        {
            var locationData = playerData.Get<LocationResource>() ?? new LocationResource(ScriptableObject.CreateInstance<LocationData>());
            locationData.Value = resource.Value;
            playerData.Set(locationData);
        }
    }
}