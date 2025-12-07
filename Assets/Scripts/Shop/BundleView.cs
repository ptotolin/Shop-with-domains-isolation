using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shop
{
    public class BundleView : MonoBehaviour
    {
        private const string OriginalPurchaseButtonText = "Buy";
        
        public event Action<BundleView> EventPurchaseButtonClicked;
        public event Action<BundleView> EventInfoButtonClicked;
        
        [SerializeField] private TextMeshProUGUI bundleDescription;
        [SerializeField] private Button infoButton;
        [SerializeField] private Button purchaseButton;
        [SerializeField] private TextMeshProUGUI purchaseButtonText;

        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        public void Initialize(Bundle bundle)
        {
            bundleDescription.text = GetBundleDescription(bundle);
            purchaseButtonText.text = OriginalPurchaseButtonText;
        }
        
        public void SetProcessingState(bool isProcessing)
        {
            purchaseButton.interactable = false;
            if (purchaseButtonText != null)
            {
                purchaseButtonText.text = isProcessing ? "Processing..." : OriginalPurchaseButtonText;
            }
        }
        
        public void Refresh(bool canPurchase)
        {
            purchaseButton.interactable = canPurchase;
        }

        public void HideInfoButton()
        {
            if (infoButton != null) {
                infoButton.gameObject.SetActive(false);
            }
        }

        private string GetBundleDescription(Bundle bundle)
        {
            StringBuilder sb = new();
            sb.Append("'");
            List<string> distinctNames = new();
            foreach (var bundleReward in bundle.Rewards) {
               distinctNames.Add(bundleReward.Name);
            }

            distinctNames = distinctNames.Distinct().ToList();

            foreach (var distinctName in distinctNames) {
                if (distinctName != distinctNames.Last()) {
                    sb.Append(distinctName + ", ");
                }
                else {
                    sb.Append(distinctName);
                }
            }

            sb.Append("' for ");
            
            distinctNames.Clear();
            foreach (var bundleCost in bundle.Costs) {
                distinctNames.Add(bundleCost.Name);
            }
            
            distinctNames = distinctNames.Distinct().ToList();
            
            foreach (var distinctName in distinctNames) {
                if (distinctName != distinctNames.Last()) {
                    sb.Append(distinctName + ", ");
                }
                else {
                    sb.Append(distinctName);
                }
            }

            return sb.ToString();
        }
        
        private void OnInfoButtonClick()
        {
            EventInfoButtonClicked?.Invoke(this);
        }

        private void OnPurchaseButtonClick()
        {
            EventPurchaseButtonClicked?.Invoke(this);
        }

        private void SubscribeEvents()
        {
            if (infoButton != null) {
                infoButton.onClick.AddListener(OnInfoButtonClick);
            }

            if (purchaseButton != null) {
                purchaseButton.onClick.AddListener(OnPurchaseButtonClick);
            }
        }

        private void UnsubscribeEvents()
        {
            if (infoButton != null) {
                infoButton.onClick.RemoveListener(OnInfoButtonClick);
            }

            if (purchaseButton != null) {
                purchaseButton.onClick.RemoveListener(OnPurchaseButtonClick);
            }
        }
    }
}