using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shop
{
    public class ShopPresenter : MonoBehaviour
    {
        [SerializeField] private List<Bundle> bundles;
        [SerializeField] private BundleView bundleViewPrefab;
        [SerializeField] private Transform bundlesContent;
        [SerializeField] private TopBarPresenter topBarPresenter;
        [SerializeField] private string bundleDetailSceneName = "BundleDetailScene";

        private Dictionary<Bundle, BundleView> bundlesDict = new();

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
        }

        private void OnResourceChanged(IResource resource)
        {
            foreach (var bundlePair in bundlesDict) {
                if (bundlePair.Value != null && bundlePair.Value.gameObject != null) {
                    bundlePair.Value.Refresh(BundlePurchaseHandler.CanPurchase(bundlePair.Key));
                }
            }
        }

        private void OnNewResourceRegistered()
        {
            topBarPresenter.Show();
        }

        private void Start()
        {
            topBarPresenter.Show();
            InitializeBundles();
        }

        private void InitializeBundles()
        {
            foreach (var bundle in bundles) {
                var bundleView = GameObject.Instantiate(bundleViewPrefab, bundlesContent);
                bundleView.Initialize(bundle);
                bundleView.EventPurchaseButtonClicked += OnPurchaseButtonClicked;
                bundleView.EventInfoButtonClicked += OnInfoButtonClicked;
                bundlesDict.Add(bundle, bundleView);
            }
            
            foreach (var bundlePair in bundlesDict) {
                bundlePair.Value.Refresh(BundlePurchaseHandler.CanPurchase(bundlePair.Key));
            }
        }

        private void OnInfoButtonClicked(BundleView bundleView)
        {
            var bundle = bundlesDict.FirstOrDefault(t => t.Value == bundleView).Key;
            BundleSceneData.SelectedBundle = bundle;
            SceneManager.LoadScene(bundleDetailSceneName);
        }

        private async void OnPurchaseButtonClicked(BundleView bundleView)
        {
            var bundle = bundlesDict.FirstOrDefault(t => t.Value == bundleView).Key;
            
            bundleView.SetProcessingState(true);

            await BundlePurchaseHandler.PurchaseAsync(bundle);
            
            bundleView.SetProcessingState(false);
            
            foreach (var bundlePair in bundlesDict) {
                bundlePair.Value.Refresh(BundlePurchaseHandler.CanPurchase(bundlePair.Key));
            }
        }
    }
}