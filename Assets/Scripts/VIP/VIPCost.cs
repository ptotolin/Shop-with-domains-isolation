using Core;
using UnityEngine;

namespace VIP
{
    [CreateAssetMenu(fileName = "VipCost", menuName = "VIP/Costs/Vip cost")]
    public class VIPCost : CostBase
    {
        [SerializeField] private VIPResource vipResource;

        public override string Name => "VIP";
        
        public override int GetRequiredAmount()
        {
            return vipResource.Value.VIPHours;
        }

        public override bool CanAfford(PlayerData playerData)
        {
            var playerVipData = playerData.Get<VIPResource>();
            if (playerVipData == null) {
                return false;
            }

            return playerVipData.Value.VIPHours >= vipResource.Value.VIPHours;
        }

        public override void Spend(PlayerData playerData)
        {
            var playerVipData = playerData.Get<VIPResource>();
            if (playerVipData == null) {
                Debug.LogError($"Can't find VIPResource in PlayerData");
                return;
            }
            
            playerVipData.Value = new VIPData(playerVipData.Value.VIPHours - vipResource.Value.VIPHours);
        }
    }
}