using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarkUI : MonoBehaviour
{
    [SerializeField] private Image markImg;
    [SerializeField] private TextMeshProUGUI stackCountText;

    private void Awake()
    {
        markImg = GetComponent<Image>();
        stackCountText = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void SetMarkInfo(Sprite icon, int stackCount)
    {
        markImg.sprite = icon;
        stackCountText.text = $"{stackCount}";
    }
}
