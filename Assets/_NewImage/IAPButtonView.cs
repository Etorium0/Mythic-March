using TMPro;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;
using static D2D.Utilities.CommonGameplayFacade;

public class IAPButtonView : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI priceText;
    int coin = 50;
    [SerializeField] int inappIndex = 0;
    Button buyBtn;
    private string productId = "";

    private void Awake()
    {
        buyBtn = GetComponentInChildren<Button>();
        buyBtn.onClick.AddListener(OnBuyButtonClicked);
        productId = IAPManager.Instance.GetProductId(inappIndex);
#if !UNITY_EDITOR
        OnProductFetched(IAPManager.Instance.GetProductById(productId));
#endif
    }

    private void OnBuyButtonClicked()
    {
        IAPManager.Instance.BuyProduct(this.productId, (product) =>
        {
            OnPurchaseSuccess();
        });
    }

    public void OnProductFetched(Product product)
    {
        string tile = product.metadata.localizedTitle;
        coin = int.Parse(tile.Split(' ')[0]);
        coinText.text = tile.Split('(')[0];

        if (product.availableToPurchase)
        {
            priceText.text = product.metadata.localizedPriceString;
        }  
    }

    public void OnPurchaseSuccess()
    {
        _db.Money.Value += coin;
        MenuUI.CheckCoinsAction?.Invoke();
        ShopCoin.ShowCoinBunchAction?.Invoke(transform.position);
    }
}
