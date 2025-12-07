using UnityEngine;
using Core;

namespace Health
{
    [CreateAssetMenu(fileName = "HealthReward", menuName = "Health/Rewards/Health reward")]
    public class HealthReward : RewardBase
    {
        [SerializeField] private HealthResource resource;

        public override string Name => "Health";

        public override void Apply(PlayerData playerData)
        {
            var healthData = playerData.Get<HealthResource>();
            if (healthData != null) {
                healthData.Value += resource.Value;
                playerData.Set(healthData);
            }
            else {
                Debug.LogError($"Can't apply reward '{Name}' to PlayerData because it seems like there is not HealthResource in it");
            }
        }
    }
}