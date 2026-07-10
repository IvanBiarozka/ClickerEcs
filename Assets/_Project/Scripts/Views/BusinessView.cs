using ClickToEarn.Components;
using ClickToEarn.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    public class BusinessView : MonoBehaviour
    {

        [field: SerializeField] public Button smallImprovementButton { get; private set; }
        [field: SerializeField] public Button hugeImprovementButton { get; private set; }
        [field: SerializeField] public Button unlockButton { get; private set; }
        [field: SerializeField] public Button lvlUpButton { get; private set;}
        [SerializeField] private GameObject lockPanel;
        [SerializeField] private TextMeshProUGUI revenueText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI smallImproveText;
        [SerializeField] private TextMeshProUGUI hugeImproveText;
        [SerializeField] private TextMeshProUGUI unlockText;
        [SerializeField] private TextMeshProUGUI lvlUpText;
        
        public void SetPricesText(RevenueComponent revenue)
        {
            smallImproveText.text = $"Improve\n {revenue.businessDataContainer.SmallImprovementPrice}";
            hugeImproveText.text = $"Improve\n {revenue.businessDataContainer.HugeImprovementPrice}";
            unlockText.text = $"Unlock\n {revenue.businessDataContainer.PriceToOpen}";
            lvlUpText.text = $"Level up\n {revenue.LevelUpPrice}";
        }

        public void SetSmallImprovePrice(float price) => smallImproveText.text = $"Improve\n {price}$";
        
        public void SetHugeImprovePrice(float price) => hugeImproveText.text = $"Improve\n {price}$";
        
        public void SetUnlockPrice(float price) => unlockText.text = $"Unlock\n {price}$";

        public void SetLevelUpPrice(float price) => lvlUpText.text = $"Level up\n {price}$";

        public void SetLevelText(int level) => levelText.text = $"Level: {level}";
        
        public void SetRevenueText(float revenue) => revenueText.text = $"Revenue:\n {revenue:F1}$";
        
        public void BuySmallImprovement() => smallImprovementButton.interactable = false;
        
        public void BuyHugeImprovement() => hugeImprovementButton.interactable = false;

        public void UnlockBusiness()
        {
            lockPanel.SetActive(false);
            unlockButton.interactable = false;
        }
    }
}
