using Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Shop
{
    public class BundleDetailPresenter : MonoBehaviour
    {
        [SerializeField] private BundleView bundleView;
        [SerializeField] private Button backButton;
        
        private Bundle currentBundle;

        private void Start()
        {
            currentBundle = BundleSceneData.SelectedBundle;
            
            if (currentBundle == null)
            {
                Debug.LogError("No bundle selected! Returning to shop scene.");
                ReturnToShop();
                return;
            }
            
            bundleView.Initialize(currentBundle);
            bundleView.HideInfoButton();
            bundleView.EventPurchaseButtonClicked += OnPurchaseButtonClicked;
            
            if (backButton != null)
            {
                backButton.onClick.AddListener(ReturnToShop);
            }
            
            RefreshPurchaseButton();
        }
        
        private void OnEnable()
        {
            PlayerData.Instance.EventNewResourceRegistered += OnNewResourceRegistered;
            var allResources = PlayerData.Instance.GetAllResources();
            foreach (var resource in allResources) {
                resource.EventValueChanged += OnResourceChanged;
            }
        }

        private void OnDisable()
        {
            var allResources = PlayerData.Instance.GetAllResources();
            foreach (var resource in allResources) {
                resource.EventValueChanged -= OnResourceChanged;
            }
            
            PlayerData.Instance.EventNewResourceRegistered -= OnNewResourceRegistered;
            
            if (bundleView != null)
            {
                bundleView.EventPurchaseButtonClicked -= OnPurchaseButtonClicked;
            }
        }
        
        private void OnResourceChanged(IResource resource)
        {
            RefreshPurchaseButton();
        }
        
        private void OnNewResourceRegistered()
        {
            RefreshPurchaseButton();
        }
        
        private void RefreshPurchaseButton()
        {
            bool canPurchase = BundlePurchaseHandler.CanPurchase(currentBundle);
            bundleView.Refresh(canPurchase);
        }
        
        private async void OnPurchaseButtonClicked(BundleView bundleView)
        {
            bundleView.SetProcessingState(true);
            
            await BundlePurchaseHandler.PurchaseAsync(currentBundle);
            
            bundleView.SetProcessingState(false);
            RefreshPurchaseButton();
        }
        
        private void ReturnToShop()
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}