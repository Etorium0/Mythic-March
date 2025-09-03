using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    private StoreController store; // v5 controller
    private readonly Dictionary<string, Action<Product>> purchaseCallbacks = new();

    public static Action<Product> OnProductFetched;
    public bool canShowShop = false;

    // Giữ list productIds và GetProductId y như cũ
    private List<string> productIds = new List<string>
    {
        "mythic_inapp_1", "mythic_inapp_2", "mythic_inapp_3", "mythic_inapp_4", "mythic_inapp_5",
        "mythic_inapp_6", "mythic_inapp_7", "mythic_inapp_8", "mythic_inapp_9", "mythic_inapp_10",
        "mythic_inapp_11", "mythic_inapp_12", "mythic_inapp_13"
    };

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        _ = InitIAP(); // fire-and-forget async
    }

    private async Task InitIAP()
    {
#if UNITY_EDITOR
        // Tùy chọn: ép FakeStore trong Editor để test
        var module = StandardPurchasingModule.Instance();
        module.useFakeStoreAlways = true;
        module.useFakeStoreUIMode = FakeStoreUIMode.StandardUser;
#endif

        store = UnityIAPServices.StoreController();

        // Đăng ký events trước khi Connect/Fetch
        store.OnProductsFetched += OnProductsFetched;
        store.OnProductsFetchFailed += fail => Debug.LogError($"[IAP] FetchProducts failed: {fail}");
        store.OnPurchasePending += OnPurchasePending;
        store.OnPurchaseFailed += fail => Debug.LogError($"[IAP] Purchase failed: {fail}");
        store.OnPurchaseConfirmed += order => Debug.Log("[IAP] Purchase confirmed");
        store.OnPurchasesFetchFailed += fail => Debug.LogError($"[IAP] FetchPurchases failed: {fail}");
        store.OnStoreDisconnected += desc => Debug.LogError($"[IAP] Store disconnected: {desc}");

        // v5: kết nối store
        await store.Connect(); // Khi xong là đã connected.  :contentReference[oaicite:1]{index=1}

        // v5: fetch products bằng danh sách ProductDefinition
        var defs = new List<ProductDefinition>();
        foreach (var id in productIds) defs.Add(new ProductDefinition(id, ProductType.Consumable));
        store.FetchProducts(defs); // Sau đó OnProductsFetched sẽ được gọi. :contentReference[oaicite:2]{index=2}
    }

    // Giữ nguyên chữ ký & hành vi
    public string GetProductId(int index)
    {
        if (index < 0 || index >= productIds.Count)
        {
            Debug.LogError($"[IAP] Invalid product index: {index}");
            return null;
        }
        return productIds[index];
    }

    // Giữ nguyên chữ ký; dùng API v5
    public Product GetProductById(string productId)
    {
        if (store == null)
        {
            Debug.LogWarning("[IAP] Not initialized.");
            return null;
        }

        // v5 có sẵn GetProductById(); fallback qua LINQ nếu cần
        var p = store.GetProductById(productId);
        if (p == null) p = store.GetProducts().FirstOrDefault(x => x.definition.id == productId);

        if (p == null) Debug.LogWarning($"[IAP] Product not found: {productId}");
        return p;
    }

    // Giữ nguyên chữ ký; gọi v5 PurchaseProduct
    public void BuyProduct(string productId, Action<Product> onSuccess = null)
    {
        if (store == null)
        {
            Debug.LogWarning("[IAP] Not initialized.");
            return;
        }

        var product = GetProductById(productId);
        if (product != null && product.availableToPurchase)
        {
            if (onSuccess != null) purchaseCallbacks[productId] = onSuccess;
            Debug.Log($"[IAP] Purchasing product: {productId}");
            store.PurchaseProduct(productId); // v5 API. :contentReference[oaicite:3]{index=3}
        }
        else
        {
            Debug.LogWarning($"[IAP] Product not found or not available: {productId}");
        }
    }

    // v5: nhận PendingOrder, cấp quyền lợi → ConfirmPurchase
   private void OnPurchasePending(PendingOrder order)
{
    // Lấy item đầu tiên trong cart (v5: Items() là method)
    var items = order?.CartOrdered?.Items(); // IReadOnlyList<CartItem>
    var productId = items != null ? items.FirstOrDefault()?.Product?.definition?.id : null;

    Product prod = null;
    if (!string.IsNullOrEmpty(productId))
        prod = GetProductById(productId);

    if (!string.IsNullOrEmpty(productId) && purchaseCallbacks.TryGetValue(productId, out var cb))
    {
        cb?.Invoke(prod);
        purchaseCallbacks.Remove(productId);
    }

    // Xác nhận đơn để hoàn tất
    store.ConfirmPurchase(order);
}

    // v5: Restore iOS/macOS – callback (bool success, string? message)
    public void RestorePurchases()
    {
        if (store == null)
        {
            Debug.LogWarning("[IAP] Not initialized for restore.");
            return;
        }

        store.RestoreTransactions((success, message) =>
            Debug.Log($"[IAP] Restore result: {success} - {message}")); // :contentReference[oaicite:5]{index=5}
    }

    // Khi fetch xong sản phẩm
    private void OnProductsFetched(List<Product> products)
    {
        canShowShop = products.Any(p => p.availableToPurchase);

        var first = GetProductById(productIds[0]);
        if (first != null) OnProductFetched?.Invoke(first);

        // v5: có thể fetch purchases sau khi có product list
        store.FetchPurchases(); // sẽ kích hoạt OnPurchasesFetched/Failed tương ứng. :contentReference[oaicite:6]{index=6}
    }
}
