using Core;
using UnityEngine;

namespace Health
{
    [CreateAssetMenu(menuName = "Health/Costs/Spend Health")]
    public class SpendHealthCost : CostBase
    {
        [SerializeField] int amount;

        public override string Name => "Health";

        public override int GetRequiredAmount()
        {
            return amount;
        }

        public override bool CanAfford(PlayerData playerData)
        {
            var healthData = playerData.Get<HealthResource>();
            if (healthData == null) {
                return false;
            }

            return healthData.Value >= amount;
        }
    
        public override void Spend(PlayerData playerData)
        {
            var healthData = playerData.Get<HealthResource>();
            if (healthData == null) {
                Debug.LogError($"Health resource no found in PlayerData");
                return;
            }
            
            healthData.Value -= amount;
        }
    }
}