using Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace VIP
{
    [CreateAssetMenu(fileName = "VIPReward", menuName = "VIP/Rewards/VIP reward")]
    public class VIPReward : RewardBase
    {
        [SerializeField] private VIPResource resource;

        public override string Name => "VIP Time";

        public override void Apply(PlayerData playerData)
        {
            var currentData = playerData.Get<VIPResource>() ?? new VIPResource();
            currentData.Value = new VIPData(currentData.Value.VIPHours + resource.Value.VIPHours);
            playerData.Set(currentData);
        }
    }
}