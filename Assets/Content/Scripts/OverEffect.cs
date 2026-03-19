using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class OverEffect : MonoBehaviour
{
    private Button _btn;
    private Vector3 _originalScale;

    void Start()
    {
        _btn = GetComponent<Button>();
        _originalScale = transform.localScale;
        
        transform.localScale = Vector3.zero;
        transform.DOScale(_originalScale, 0.4f)
            .SetEase(Ease.OutBack);
        
        _btn.onClick.AddListener(OnClick);
    }

    public void OverEnter()
    {
        transform.DOScale(_originalScale * 1.08f, 0.15f)
            .SetEase(Ease.OutQuad);
    }

    public void OverExit()
    {
        transform.DOScale(_originalScale, 0.15f)
            .SetEase(Ease.OutQuad);
    }

    void OnClick()
    {
        transform.DOPunchScale(
            Vector3.one * 0.12f, 0.3f, 5, 0.5f
        );
    }
}