using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shop
{
    public class ResourceView : MonoBehaviour
    {
        public event Action<ResourceView> EventAddButtonClicked;
        
        [SerializeField] private TextMeshProUGUI resourceNameText;
        [SerializeField] private TextMeshProUGUI resourceValueText;
        [SerializeField] private Button addButton;

        private void OnEnable()
        {
            addButton.onClick.AddListener(OnAddButtonClick);
        }

        private void OnDisable()
        {
            addButton.onClick.RemoveListener(OnAddButtonClick);
        }

        public void Initialize(string resourceName, string resourceValue)
        {
            resourceNameText.text = resourceName;
            resourceValueText.text = resourceValue;
        }

        public void HideAddButton()
        {
            addButton.gameObject.SetActive(false);
        }
        
        private void OnAddButtonClick()
        {
            EventAddButtonClicked?.Invoke(this);
        }
    }
}