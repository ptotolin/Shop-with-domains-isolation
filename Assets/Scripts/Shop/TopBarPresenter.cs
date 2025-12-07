using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Shop
{
    public class TopBarPresenter : MonoBehaviour
    {
        [SerializeField] private ResourceView resourceViewPrefab;
        [SerializeField] private RectTransform content;

        private Dictionary<ResourceView, IResource> resourcesDict = new();

        private void OnResourceChanged(IResource resource)
        {
            var resourceViewPair = resourcesDict.FirstOrDefault(t => t.Value == resource);
            if (resourceViewPair.Key != null) {
                resourceViewPair.Key.Initialize(resource.Name, resource.DisplayValue);
            }
        }

        public void Show()
        {
            Unsubscribe();
            Clear();
            Subscribe();
            
            var allResources = PlayerData.Instance.GetAllResources();
            foreach (var resource in allResources) {
                var resourceView = Instantiate(resourceViewPrefab, content);
                resourceView.Initialize(resource.Name, resource.DisplayValue);
                resourcesDict.Add(resourceView, resource);
                resourceView.EventAddButtonClicked += OnAddButtonClicked;
                
                if (!resource.CanAdd()) {
                    resourceView.HideAddButton();
                }
            }
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        }

        private void Clear()
        {
            foreach (var resourcePair in resourcesDict) {
                resourcePair.Key.EventAddButtonClicked -= OnAddButtonClicked;
                Destroy(resourcePair.Key.gameObject); 
            }
            
            resourcesDict.Clear();
        }

        private void OnAddButtonClicked(ResourceView resourceView)
        {
            var resource = resourcesDict[resourceView];
            resource.Add(1);
        }

        private void Subscribe()
        {
            var allResources = PlayerData.Instance.GetAllResources();
            foreach (var resource in allResources) {
                resource.EventValueChanged += OnResourceChanged;
            }
        }

        private void Unsubscribe()
        {
            var allResources = PlayerData.Instance.GetAllResources();
            foreach (var resource in allResources) {
                resource.EventValueChanged -= OnResourceChanged;
            }
        }
    }
}