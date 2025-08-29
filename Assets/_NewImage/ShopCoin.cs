using System;
using System.Collections;
using System.Collections.Generic;
using D2D;
using UnityEngine;
using UnityEngine.Purchasing;

public class ShopCoin : Popup
{
    public GameObject shopBtn;
    public static Action<Vector3> ShowCoinBunchAction;
    [SerializeField] FlyingUISpawner _flyingUISpawner;


    void OnEnable()
    {
        ShowCoinBunchAction += ShowCoinBunch;
    }

    void OnDisable()
    {
        ShowCoinBunchAction -= ShowCoinBunch;
    }
    
    void ShowCoinBunch(Vector3 screenPoint)
    {
        _flyingUISpawner.SpawnBunch(screenPoint, null);
    }
    public void Show()
    {
        base.Show();
    }

    public void ShowShopBtn(Product product)
    {
        if (product.availableToPurchase)
        {
            shopBtn.SetActive(true);
        }
    }
}
