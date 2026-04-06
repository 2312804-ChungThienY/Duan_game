using UnityEngine;
using TMPro;
using DG.Tweening;

public class LogoAnimation : MonoBehaviour
{
    [Header("Settings")]
    public RectTransform logoContainer;
    public TMP_Text goldText;
    public float floatStrength = 15f;
    public float glowPulse = 1.3f;

    private Material _textMat;

    void Start()
    {
        // Khởi tạo Material riêng để không ảnh hưởng đến các Text khác
        _textMat = goldText.fontMaterial;

        // Thiết lập trạng thái ban đầu
        goldText.alpha = 0;
        logoContainer.localScale = Vector3.one * 0.7f;
        Vector2 startPos = logoContainer.anchoredPosition;

        // Hiệu ứng xuất hiện
        Sequence introSeq = DOTween.Sequence();

        introSeq.Append(goldText.DOFade(1, 1.5f).SetEase(Ease.InCubic));
        introSeq.Join(logoContainer.DOScale(1f, 1.5f).SetEase(Ease.OutBack));

        // Khi hiện xong thì chuyển sang trạng thái lơ lửng
        introSeq.OnComplete(() => {
            StartIdleAnimations(startPos);
        });
    }

    void StartIdleAnimations(Vector2 startPos)
    {
        // Hiệu ứng bay lên xuống (Floating)
        logoContainer.DOAnchorPos(new Vector2(startPos.x, startPos.y + floatStrength), 2f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        // Hiệu ứng mạch đập Glow
        if (_textMat.HasProperty(ShaderUtilities.ID_GlowPower))
        {
            float baseGlow = _textMat.GetFloat(ShaderUtilities.ID_GlowPower);
            _textMat.DOFloat(baseGlow * glowPulse, ShaderUtilities.ID_GlowPower, 1.5f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
    }

    void OnDestroy()
    {
        // Xóa material instance để tránh rò rỉ bộ nhớ
        if (_textMat != null) Destroy(_textMat);
    }
}