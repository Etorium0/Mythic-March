using TMPro;
using UnityEngine;
using UnityEngine.Purchasing;
using static D2D.Utilities.CommonGameplayFacade;

public class IAPButtonView : MonoBehaviour
{
    public int coin;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI priceText;

    void Start()
    {
        titleText.text = $"{coin} coins";
    }

    public void OnProductFetched(Product product)
    {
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
