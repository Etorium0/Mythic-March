using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuUIButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI levelText;

    public Button Button => button;
    public TextMeshProUGUI PriceText => priceText;
    public TextMeshProUGUI LevelText => levelText;

    Sequence _sequence;

    void Start()
    {
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOPunchScale(Vector3.one * .2f, .4f, 1, 1).SetRelative())
                 .SetLoops(1, LoopType.Yoyo)
                 .SetAutoKill(false)
                 .Pause();
    }


    private void OnEnable()
    {
        Button.onClick.AddListener(() => _sequence.Restart());
    }
}