using Core;
using UnityEngine;

namespace Gold
{
    [CreateAssetMenu(fileName = "GoldReward", menuName = "Gold/Rewards/Gold reward")]
    public class GoldReward : RewardBase
    {
        [SerializeField] private GoldResource rewardResource;

        public override string Name => "Gold";

        public override void Apply(PlayerData playerData)
        {
            var goldData = playerData.Get<GoldResource>() ?? new GoldResource(0);
            goldData.Value += rewardResource.Value;
            playerData.Set(goldData);
        }
    }
}
