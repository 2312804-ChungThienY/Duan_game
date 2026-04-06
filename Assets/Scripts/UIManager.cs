using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening; // Yêu cầu DOTween đã cài đặt trong dự án

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Banner Elements")]
    public RectTransform bannerGroup; // Object 'Banner' chứa sách, kiếm, lông vũ
    public TMP_Text titleTop;         // BannerText (The Fallen)
    public TMP_Text titleBottom;      // BannerText (1) (Kingdom)

    [Header("Menu Buttons")]
    public Button[] menuButtons;      // Danh sách các nút: Start, Level, HowToPlay...

    private void Awake()
    {
        // Khởi tạo Singleton để gọi từ mọi nơi: UIManager.Instance.Hàm()
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SetupInitialUI();
        AnimateIntro();
    }

    // Thiết lập trạng thái ban đầu (ẩn đi để tạo hiệu ứng hiện dần)
    void SetupInitialUI()
    {
        bannerGroup.localScale = Vector3.zero;
        foreach (var btn in menuButtons)
        {
            // Sử dụng CanvasGroup nếu muốn hiệu ứng Fade Alpha
            if (btn.TryGetComponent(out CanvasGroup cg)) cg.alpha = 0;
            btn.transform.localScale = Vector3.zero;
        }
    }

    // Hiệu ứng xuất hiện tổng thể khi mở Game
    public void AnimateIntro()
    {
        Sequence introSeq = DOTween.Sequence();

        // 1. Hiện Banner trước
        introSeq.Append(bannerGroup.DOScale(1f, 1f).SetEase(Ease.OutBack));

        // 2. Hiện lần lượt các nút với độ trễ (Stagger effect)
        for (int i = 0; i < menuButtons.Length; i++)
        {
            introSeq.Join(menuButtons[i].transform.DOScale(1f, 0.5f)
                .SetEase(Ease.OutBack)
                .SetDelay(0.1f * i));

            if (menuButtons[i].TryGetComponent(out CanvasGroup cg))
                introSeq.Join(cg.DOFade(1f, 0.5f));
        }
    }

    // Hàm quản lý khi nhấn nút (Có thể gọi từ sự kiện OnClick)
    public void OnButtonClick(string buttonName)
    {
        Debug.Log("Đã nhấn nút: " + buttonName);
        // Thêm logic chuyển cảnh tại đây dựa trên đề cương (ví dụ: sang LevelSelect)
    }
}