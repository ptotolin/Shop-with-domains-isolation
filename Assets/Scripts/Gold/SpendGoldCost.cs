using Core;
using UnityEngine;

namespace Gold
{
    [CreateAssetMenu(fileName = "GoldCost", menuName = "Gold/Costs/Gold cost")]
    public class SpendGoldCost : CostBase
    {
        [SerializeField] private int amount;
        
        public override string Name => "Gold";
        
        public override int GetRequiredAmount()
        {
            return amount;
        }
        
        public override bool CanAfford(PlayerData playerData)
        {
            var goldResource = playerData.Get<GoldResource>();
            if (goldResource == null) {
                return false;
            }

            return goldResource.Value >= amount;
        }

        public override void Spend(PlayerData playerData)
        {
            var goldResource = playerData.Get<GoldResource>();
            if (goldResource == null) {
                Debug.Log($"goldResource is not found in PlayerData");
                return;
            }
            
            goldResource.Value -= amount;
        }
    }
}